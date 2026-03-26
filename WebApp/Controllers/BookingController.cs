using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using App.DAL.EF;
using App.Domain;
using App.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace WebApp.Controllers;

[Authorize]
public class BookingController : Controller
{
    private readonly AppDbContext _context;
    private readonly UserManager<App.Domain.Identity.AppUser> _userManager;

    public BookingController(AppDbContext context, UserManager<App.Domain.Identity.AppUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // GET: /Booking/Create/{serviceId}
    [HttpGet]
    public async Task<IActionResult> Create(Guid serviceId)
    {
        var service = await _context.Services
            .Include(s => s.Category)
            .Include(s => s.Provider!)
            .ThenInclude(u => u.Profile)
            .Include(s => s.AvailabilitySlots).ThenInclude(availabilitySlot => availabilitySlot.Bookings!)
            .FirstOrDefaultAsync(s => s.Id == serviceId);
    
        if (service == null)
        {
            return NotFound();
        }
    
        // Get current user
        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser == null)
        {
            return Challenge();
        }
    
        // Get available slots (future slots that are available and not already booked)
        var availableSlots = service.AvailabilitySlots
            .Where(s => s.IsAvailable && s.StartTime > DateTime.Now)
            .Where(s => !s.Bookings!.Any(b => b.Status != BookingStatus.CancelledByClient && b.Status != BookingStatus.CancelledByProvider))
            .OrderBy(s => s.StartTime)
            .ToList();
    
        // Group slots by date
        var slotsByDate = availableSlots
            .GroupBy(s => s.StartTime.Date)
            .OrderBy(g => g.Key)
            .ToDictionary(g => g.Key, g => g.ToList());
    
        ViewData["SlotsByDate"] = slotsByDate;
        ViewData["AvailableDates"] = slotsByDate.Keys.OrderBy(d => d).ToList();
    
        return View(service);
    }

    // POST: /Booking/Create/{serviceId}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Guid serviceId, Guid? slotId, DateTime? selectedDateTime)
    {
        var service = await _context.Services
            .Include(s => s.Provider)
            .FirstOrDefaultAsync(s => s.Id == serviceId);

        if (service == null)
        {
            return NotFound();
        }

        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser == null)
        {
            return Challenge();
        }

        // Validate slot selection
        AvailabilitySlot? selectedSlot = null;
        
        if (slotId.HasValue)
        {
            selectedSlot = await _context.AvailabilitySlots
                .Include(s => s.Bookings)
                .FirstOrDefaultAsync(s => s.Id == slotId && s.ServiceId == serviceId);
            
            // Check if slot has a non-cancelled booking
            if (selectedSlot != null && selectedSlot.Bookings != null && 
                selectedSlot.Bookings.Any(b => b.Status != App.Domain.Enums.BookingStatus.CancelledByClient && b.Status != App.Domain.Enums.BookingStatus.CancelledByProvider))
            {
                selectedSlot = null;
            }
        }

        if (selectedSlot == null)
        {
            ModelState.AddModelError("", "Please select a valid time slot.");
            
            // Reload service data for the view
            service = await _context.Services
                .Include(s => s.Category)
                .Include(s => s.Provider!)
                .ThenInclude(u => u.Profile)
                .Include(s => s.AvailabilitySlots).ThenInclude(availabilitySlot => availabilitySlot.Bookings!)
                .FirstOrDefaultAsync(s => s.Id == serviceId);

            var availableSlots = service!.AvailabilitySlots
                .Where(s => s.IsAvailable && s.StartTime > DateTime.Now)
                .Where(s => !s.Bookings!.Any(b => b.Status != BookingStatus.CancelledByClient && b.Status != BookingStatus.CancelledByProvider))
                .OrderBy(s => s.StartTime)
                .ToList();

            var slotsByDate = availableSlots
                .GroupBy(s => s.StartTime.Date)
                .OrderBy(g => g.Key)
                .ToDictionary(g => g.Key, g => g.ToList());

            ViewData["SlotsByDate"] = slotsByDate;
            ViewData["AvailableDates"] = slotsByDate.Keys.OrderBy(d => d).ToList();
            
            return View(service);
        }

        // Check if slot is still available
        if (!selectedSlot.IsAvailable)
        {
            ModelState.AddModelError("", "This time slot is no longer available.");
            
            // Reload service data
            service = await _context.Services
                .Include(s => s.Category)
                .Include(s => s.Provider!)
                .ThenInclude(u => u.Profile)
                .Include(s => s.AvailabilitySlots).ThenInclude(availabilitySlot => availabilitySlot.Bookings!)
                .FirstOrDefaultAsync(s => s.Id == serviceId);

            var reloadedSlots = service!.AvailabilitySlots
                .Where(s => s.IsAvailable && s.StartTime > DateTime.Now)
                .Where(s => !s.Bookings!.Any(b => b.Status != BookingStatus.CancelledByClient && b.Status != BookingStatus.CancelledByProvider))
                .OrderBy(s => s.StartTime)
                .ToList();

            var reloadedSlotsByDate = reloadedSlots
                .GroupBy(s => s.StartTime.Date)
                .OrderBy(g => g.Key)
                .ToDictionary(g => g.Key, g => g.ToList());

            ViewData["SlotsByDate"] = reloadedSlotsByDate;
            ViewData["AvailableDates"] = reloadedSlotsByDate.Keys.OrderBy(d => d).ToList();
            
            return View(service);
        }

        // Create the booking
        var booking = new Booking
        {
            Id = Guid.NewGuid(),
            ServiceId = serviceId,
            ProviderId = service.ProviderId,
            ClientId = currentUser.Id,
            AvailabilitySlotId = selectedSlot.Id,
            ScheduledAt = selectedSlot.StartTime,
            TotalPrice = service.Price,
            Status = BookingStatus.Pending
        };

        // Mark slot as unavailable
        selectedSlot.IsAvailable = false;

        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Booking created successfully! The provider will confirm your appointment.";
        return RedirectToAction(nameof(MyBookings));
    }

    // GET: /Booking/MyBookings - List of customer's bookings
    [Route("MyBookings")]
    public async Task<IActionResult> MyBookings()
    {
        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser == null)
        {
            return Challenge();
        }

        // Auto-complete bookings that have passed their end time and are paid
        var now = DateTime.UtcNow;
        var paidBookingsToComplete = await _context.Bookings
            .Where(b => b.ClientId == currentUser.Id 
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

        // Get all bookings from last 6 months
        var sixMonthsAgo = now.AddMonths(-6);
        var allBookings = await _context.Bookings
            .Include(b => b.Service)
                .ThenInclude(s => s!.Category)
            .Include(b => b.Provider)
                .ThenInclude(u => u!.Profile)
            .Where(b => b.ClientId == currentUser.Id && b.ScheduledAt >= sixMonthsAgo)
            .OrderByDescending(b => b.ScheduledAt)
            .ToListAsync();

        // Split into upcoming and past (last 6 months)
        var upcomingBookings = allBookings
            .Where(b => b.ScheduledAt >= now)
            .OrderBy(b => b.ScheduledAt)
            .AsEnumerable();

        var pastBookings = allBookings
            .Where(b => b.ScheduledAt < now)
            .OrderByDescending(b => b.ScheduledAt)
            .AsEnumerable();

        // Create a tuple to pass both lists
        var viewModel = (Upcoming: upcomingBookings, Past: pastBookings);
        return View(viewModel);
    }

    // GET: /Booking/Details/{id}
    [Route("Details/{id}")]
    public async Task<IActionResult> Details(Guid id)
    {
        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser == null)
        {
            return Challenge();
        }

        var booking = await _context.Bookings
            .Include(b => b.Service)
                .ThenInclude(s => s!.Category)
            .Include(b => b.Service)
                .ThenInclude(s => s!.Reviews)
                    .ThenInclude(r => r.Client)
            .Include(b => b.Provider)
                .ThenInclude(u => u!.Profile)
            .Include(b => b.AvailabilitySlot)
            .FirstOrDefaultAsync(b => b.Id == id && (b.ClientId == currentUser.Id || b.ProviderId == currentUser.Id));

        if (booking == null)
        {
            return NotFound();
        }

        return View(booking);
    }

    // POST: /Booking/Cancel/{id}
    [HttpPost]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ClientCancel(Guid id)
    {
        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser == null)
        {
            return Challenge();
        }

        try
        {
            var booking = await _context.Bookings
                .FirstOrDefaultAsync(b => b.Id == id && b.ClientId == currentUser.Id);

            if (booking == null)
            {
                TempData["ErrorMessage"] = "Booking not found.";
                return RedirectToAction(nameof(MyBookings));
            }

            // Only allow cancellation of pending or confirmedbyprovider bookings (before payment)
            if (booking.Status != BookingStatus.Pending)
            {
                TempData["ErrorMessage"] = $"This booking cannot be cancelled. Current status: {booking.Status}";
                return RedirectToAction(nameof(MyBookings));
            }

            // Re-release the availability slot
            if (booking.AvailabilitySlotId != null)
            {
                await _context.Database.ExecuteSqlRawAsync(
                    "UPDATE \"AvailabilitySlots\" SET \"IsAvailable\" = {0} WHERE \"Id\" = {1}",
                    true,
                    booking.AvailabilitySlotId!);
            }

            // Use direct SQL update
            var rowsAffected = await _context.Database
                .ExecuteSqlRawAsync(
                    "UPDATE \"Bookings\" SET \"Status\" = {0}, \"CancelledAt\" = {1} WHERE \"Id\" = {2}",
                    (int)BookingStatus.CancelledByClient,
                    DateTime.UtcNow,
                    id);

            if (rowsAffected > 0)
            {
                TempData["SuccessMessage"] = "Booking cancelled successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to cancel booking.";
            }
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error cancelling booking: {ex.Message}";
        }

        return RedirectToAction(nameof(MyBookings));
    }

    // POST: just for simulation (NO NEED NOW)
    [HttpPost]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Pay(Guid id)
    {
        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser == null)
        {
            return Challenge();
        }

        var booking = await _context.Bookings
            .FirstOrDefaultAsync(b => b.Id == id && b.ClientId == currentUser.Id);

        if (booking == null)
        {
            return NotFound();
        }

        // Only allow payment for confirmedbyprovider bookings
        if (booking.Status != BookingStatus.ConfirmedByProvider)
        {
            TempData["ErrorMessage"] = "This booking cannot be paid for. It must be confirmed by the provider first.";
            return RedirectToAction(nameof(MyBookings));
        }

        // Process payment (simulated) - use direct SQL update
        var rowsAffected = await _context.Database
            .ExecuteSqlRawAsync(
                "UPDATE \"Bookings\" SET \"Status\" = {0}, \"PaidAt\" = {1} WHERE \"Id\" = {2}",
                (int)BookingStatus.Paid,
                DateTime.UtcNow,
                id);

        if (rowsAffected > 0)
        {
            TempData["SuccessMessage"] = "Payment successful! Your booking is confirmed.";
        }
        else
        {
            TempData["ErrorMessage"] = "Payment failed.";
        }

        return RedirectToAction(nameof(MyBookings));
    }

    // POST: /Booking/ProviderCancel - Provider cancels booking
    [HttpPost]
    [Route("ProviderCancel")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ProviderCancel(Guid id)
    {
        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser == null)
        {
            return Challenge();
        }

        var booking = await _context.Bookings
            .Include(b => b.AvailabilitySlot)
            .FirstOrDefaultAsync(b => b.Id == id && b.ProviderId == currentUser.Id);

        if (booking == null)
        {
            return NotFound();
        }

        // Provider can only cancel pending or confirmedbyprovider bookings (before payment)
        if (booking.Status != BookingStatus.Pending && booking.Status != BookingStatus.ConfirmedByProvider)
        {
            TempData["ErrorMessage"] = "This booking cannot be cancelled. It may already be paid.";
            return RedirectToAction("Schedule", "MyOffice");
        }

        // Re-release the availability slot
        if (booking.AvailabilitySlotId != null)
        {
            await _context.Database.ExecuteSqlRawAsync(
                "UPDATE \"AvailabilitySlots\" SET \"IsAvailable\" = {0} WHERE \"Id\" = {1}",
                true,
                booking.AvailabilitySlotId!);
        }

        // Use direct SQL update
        var rowsAffected = await _context.Database
            .ExecuteSqlRawAsync(
                "UPDATE \"Bookings\" SET \"Status\" = {0}, \"CancelledAt\" = {1} WHERE \"Id\" = {2}",
                (int)BookingStatus.CancelledByProvider,
                DateTime.UtcNow,
                id);

        if (rowsAffected > 0)
        {
            TempData["SuccessMessage"] = "Booking cancelled successfully.";
        }
        else
        {
            TempData["ErrorMessage"] = "Failed to cancel booking.";
        }

        return RedirectToAction("Schedule", "MyOffice");
    }

    // POST: /Booking/ProviderConfirm - Provider confirms booking
    [HttpPost]
    [Route("ProviderConfirm")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ProviderConfirm(Guid id)
    {
        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser == null)
        {
            return Challenge();
        }

        // Check current status first
        var booking = await _context.Bookings
            .FirstOrDefaultAsync(b => b.Id == id && b.ProviderId == currentUser.Id);

        if (booking == null)
        {
            TempData["ErrorMessage"] = "Booking not found.";
            return RedirectToAction("Schedule", "MyOffice");
        }

        // Only allow confirmation of pending bookings
        if (booking.Status != BookingStatus.Pending)
        {
            TempData["ErrorMessage"] = $"This booking cannot be confirmed. Current status: {booking.Status}";
            return RedirectToAction("Schedule", "MyOffice");
        }

        // Use direct SQL update
        var rowsAffected = await _context.Database
            .ExecuteSqlRawAsync(
                "UPDATE \"Bookings\" SET \"Status\" = {0} WHERE \"Id\" = {1}",
                (int)BookingStatus.ConfirmedByProvider,
                id);

        if (rowsAffected > 0)
        {
            TempData["SuccessMessage"] = "Booking confirmed successfully.";
        }
        else
        {
            TempData["ErrorMessage"] = "Failed to confirm booking.";
        }

        return RedirectToAction("Schedule", "MyOffice");
    }

    // POST: /Booking/ProviderComplete - Provider marks booking as completed (for paid bookings)
    [HttpPost]
    [Route("ProviderComplete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ProviderComplete(Guid id)
    {
        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser == null)
        {
            return Challenge();
        }

        // Use direct SQL to check and update
        var booking = await _context.Bookings
            .FirstOrDefaultAsync(b => b.Id == id && b.ProviderId == currentUser.Id);

        if (booking == null)
        {
            TempData["ErrorMessage"] = "Booking not found.";
            return RedirectToAction("Schedule", "MyOffice");
        }

        // Only allow completion for paid bookings
        if (booking.Status != BookingStatus.Paid)
        {
            TempData["ErrorMessage"] = "Only paid bookings can be marked as completed.";
            return RedirectToAction("Schedule", "MyOffice");
        }

        var rowsAffected = await _context.Database
            .ExecuteSqlRawAsync(
                "UPDATE \"Bookings\" SET \"Status\" = {0}, \"CompletedAt\" = {1} WHERE \"Id\" = {2}",
                (int)BookingStatus.Completed,
                DateTime.UtcNow,
                id);

        if (rowsAffected > 0)
        {
            TempData["SuccessMessage"] = "Booking marked as completed.";
        }
        else
        {
            TempData["ErrorMessage"] = "Failed to complete booking.";
        }

        return RedirectToAction("Schedule", "MyOffice");
    }
}
