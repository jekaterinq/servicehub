using System.Linq;
using System.Threading.Tasks;
using App.DAL.EF;
using App.Domain;
using App.Domain.Enums;
using App.Domain.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp.ViewModels;

namespace WebApp.Controllers;

[Authorize]
[Route("MyOffice")]
public class MyOfficeController : Controller
{
    private readonly AppDbContext _context;
    private readonly UserManager<AppUser> _userManager;

    public MyOfficeController(AppDbContext context, UserManager<AppUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // GET: /MyOffice or /MyOffice/Index - My Office main page
    [Route("Index")]
    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToAction("Index", "Home");
        }

        var profile = await _context.Profiles
            .Include(p => p.Services)
            .FirstOrDefaultAsync(p => p.AppUserId == user.Id);

        // Create profile if it doesn't exist
        if (profile == null)
        {
            /// todo redirect to edit profile page
            profile = new Profile
            {
                AppUserId = user.Id,
                FirstName = string.Empty,
                LastName = string.Empty
            };
            _context.Profiles.Add(profile);
            await _context.SaveChangesAsync();
        }

        // Count services for the user
        var servicesCount = await _context.Services
            .CountAsync(s => s.ProviderId == user.Id);

        ViewData["ServicesCount"] = servicesCount;
        
        return View();
    }

    // GET: /MyOffice/Schedule - View schedule and bookings
    [Route("Schedule")]
    public async Task<IActionResult> Schedule()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToAction("Index", "Home");
        }

        // Get user's services
        var services = await _context.Services
            .Where(s => s.ProviderId == user.Id && s.IsActive)
            .ToListAsync();

        // Get upcoming bookings for user's services
        var now = DateTime.UtcNow;
        
        // Auto-complete bookings that have passed their end time and are paid
        var paidBookingsToComplete = await _context.Bookings
            .Include(b => b.Service)
            .Where(b => b.ProviderId == user.Id 
                && b.Status == BookingStatus.Paid 
                && b.ScheduledAt.AddMinutes(b.Service!.DurationMinutes) < now)
            .ToListAsync();

        foreach (var booking in paidBookingsToComplete)
        {
            booking.Status = BookingStatus.Completed;
            booking.CompletedAt = now;
        }

        if (paidBookingsToComplete.Any())
        {
            await _context.SaveChangesAsync();
        }

        var upcomingBookings = await _context.Bookings
            .Include(b => b.Service)
            .Include(b => b.Client)
            .Where(b => b.ProviderId == user.Id && b.ScheduledAt >= now)
            .Where(b => b.Status != BookingStatus.CancelledByClient && b.Status != BookingStatus.CancelledByProvider && b.Status != BookingStatus.Completed)
            .OrderBy(b => b.ScheduledAt)
            .ToListAsync();

        // Get past bookings (last 6 months)
        var sixMonthsAgo = now.AddMonths(-6);
        var pastBookings = await _context.Bookings
            .Include(b => b.Service)
            .Include(b => b.Client)
            .Where(b => b.ProviderId == user.Id && b.ScheduledAt >= sixMonthsAgo)
            .Where(b => b.Status == BookingStatus.Completed || b.Status == BookingStatus.CancelledByClient || b.Status == BookingStatus.CancelledByProvider)
            .OrderByDescending(b => b.ScheduledAt)
            .Take(50)
            .ToListAsync();

        // Get availability slots for the next 30 days
        var startDate = DateTime.UtcNow.Date;
        var endDate = startDate.AddDays(30);

        var availabilitySlots = await _context.AvailabilitySlots
            .Include(s => s.Service)
            .Include(s => s.Bookings)
            .Where(s => s.ProviderId == user.Id && s.StartTime >= startDate && s.StartTime <= endDate)
            .OrderBy(s => s.StartTime)
            .ToListAsync();

        // Update IsAvailable based on bookings
        foreach (var slot in availabilitySlots)
        {
            slot.IsAvailable = !slot.Bookings.Any(b => b.Status != BookingStatus.CancelledByClient && b.Status != BookingStatus.CancelledByProvider);
        }

        ViewData["Services"] = services;
        ViewData["UpcomingBookings"] = upcomingBookings;
        ViewData["PastBookings"] = pastBookings;
        ViewData["AvailabilitySlots"] = availabilitySlots;

        return View();
    }

    // POST: /MyOffice/CreateAvailabilitySlot
    [HttpPost]
    [Route("CreateAvailabilitySlot")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateAvailabilitySlot(Guid serviceId, DateTime startTime, string notes)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToAction("Index", "Home");
        }

        // Verify the service belongs to the user
        var service = await _context.Services
            .FirstOrDefaultAsync(s => s.Id == serviceId && s.ProviderId == user.Id);

        if (service == null)
        {
            TempData["ErrorMessage"] = "Service not found.";
            return RedirectToAction(nameof(Schedule));
        }

        // Calculate end time based on service duration
        var endTime = startTime.AddMinutes(service.DurationMinutes);

        var slot = new AvailabilitySlot
        {
            ServiceId = serviceId,
            ProviderId = user.Id,
            StartTime = startTime,
            EndTime = endTime,
            Notes = notes ?? string.Empty,
            IsAvailable = true
        };

        _context.AvailabilitySlots.Add(slot);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = $"Created time slot: {startTime.ToString("HH:mm")} - {endTime.ToString("HH:mm")} for {service.Title}.";

        return RedirectToAction(nameof(Schedule));
    }

    // POST: /MyOffice/DeleteAvailabilitySlot
    [HttpPost]
    [Route("DeleteAvailabilitySlot")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAvailabilitySlot(Guid slotId)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToAction("Index", "Home");
        }

        var slot = await _context.AvailabilitySlots
            .FirstOrDefaultAsync(s => s.Id == slotId && s.ProviderId == user.Id);

        if (slot == null)
        {
            TempData["ErrorMessage"] = "Slot not found.";
            return RedirectToAction(nameof(Schedule));
        }

        _context.AvailabilitySlots.Remove(slot);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Availability slot deleted.";

        return RedirectToAction(nameof(Schedule));
    }
}
