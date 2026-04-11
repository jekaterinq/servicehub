using System.Linq;
using System.Threading.Tasks;
using App.BLL.Services;
using App.Domain;
using App.Domain.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApp.ViewModels;

namespace WebApp.Controllers;

[ApiExplorerSettings(IgnoreApi = true)]
[Authorize]
public class MyOfficeController : Controller
{
    private readonly ProfileService _profileService;
    private readonly BookingService _bookingService;
    private readonly MyServicesService _myServicesService;
    private readonly UserManager<AppUser> _userManager;

    public MyOfficeController(ProfileService profileService, BookingService bookingService, MyServicesService myServicesService, UserManager<AppUser> userManager)
    {
        _profileService = profileService;
        _bookingService = bookingService;
        _myServicesService = myServicesService;
        _userManager = userManager;
    }

    // GET: /MyOffice or /MyOffice/Index - My Office main page
    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToAction("Index", "Home");
        }

        await _profileService.GetOrCreateProfileAsync(user.Id);

        var servicesCount = await _profileService.GetUserServicesCountAsync(user.Id);

        ViewData["ServicesCount"] = servicesCount;
        
        return View();
    }

    // GET: /MyOffice/Schedule - View schedule and bookings
    public async Task<IActionResult> Schedule(DateTime? startDate, DateTime? endDate)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToAction("Index", "Home");
        }

        // Get bookings where user is provider (with date filter)
        var (providerUpcoming, providerPast) = await _bookingService.GetProviderBookingsAsync(user.Id, startDate, endDate);
        
        // Schedule page should ONLY show provider bookings (not client bookings)
        var allUpcoming = providerUpcoming.OrderBy(b => b.ScheduledAt).ToList();
        var allPast = providerPast.OrderByDescending(b => b.ScheduledAt).ToList();

        // Get all upcoming availability slots (including bookings)
        var slots = await _bookingService.GetProviderSlotsAsync(user.Id);
        var upcomingSlots = slots.Where(s => s.StartTime > DateTime.UtcNow).OrderBy(s => s.StartTime).ToList();

        ViewData["UpcomingBookings"] = allUpcoming;
        ViewData["PastBookings"] = allPast;
        ViewData["UpcomingSlots"] = upcomingSlots;
        ViewData["StartDate"] = startDate?.ToString("yyyy-MM-dd");
        ViewData["EndDate"] = endDate?.ToString("yyyy-MM-dd");

        return View();
    }

    // POST: /MyOffice/CreateAvailabilitySlot
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateAvailabilitySlot(Guid serviceId, DateTime startTime, string notes)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToAction("Index", "Home");
        }

        try
        {
            var slot = await _myServicesService.CreateAvailabilitySlotAsync(serviceId, user.Id, new AvailabilitySlot { StartTime = startTime, Notes = notes });
            var service = (await _myServicesService.GetUserServicesAsync(user.Id)).FirstOrDefault(s => s.Id == serviceId);
            var endTime = startTime.AddMinutes(service?.DurationMinutes ?? 60);
            TempData["SuccessMessage"] = $"Created time slot: {startTime.ToString("HH:mm")} - {endTime.ToString("HH:mm")} for {service?.Title}.";
        }
        catch (Exception ex)
        {
            var innerMsg = ex.InnerException?.Message ?? "No inner exception";
            TempData["ErrorMessage"] = "Service not found. Error: " + ex.Message + " | Inner: " + innerMsg;
        }

        return RedirectToAction(nameof(Availability));
    }

    // POST: /MyOffice/DeleteAvailabilitySlot
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAvailabilitySlot(Guid slotId)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToAction("Index", "Home");
        }

        var success = await _bookingService.DeleteAvailabilitySlotAsync(slotId, user.Id);

        if (success)
        {
            TempData["SuccessMessage"] = "Availability slot deleted.";
        }
        else
        {
            TempData["ErrorMessage"] = "Slot not found.";
        }

        return RedirectToAction(nameof(Availability));
    }

    // GET: /MyOffice/ScheduleDetails/{id}
    public async Task<IActionResult> ScheduleDetails(Guid id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToAction("Index", "Home");
        }

        // Get the booking details - only allow providers to view their own bookings
        var (upcomingBookings, pastBookings) = await _bookingService.GetClientBookingsAsync(user.Id);
        var allBookings = upcomingBookings.Concat(pastBookings);
        var booking = allBookings.FirstOrDefault(b => b.Id == id);

        if (booking == null)
        {
            return NotFound("Booking not found or you don't have access to it.");
        }

        return View(booking);
    }

    // GET: /MyOffice/Availability - Manage availability slots
    public async Task<IActionResult> Availability()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToAction("Index", "Home");
        }

        // Get user's services
        var services = await _myServicesService.GetUserServicesAsync(user.Id);

        // Get availability slots
        var availabilitySlots = await _bookingService.GetProviderSlotsAsync(user.Id);

        ViewData["Services"] = services.ToList();
        ViewData["AvailabilitySlots"] = availabilitySlots.ToList();

        return View();
    }
}
