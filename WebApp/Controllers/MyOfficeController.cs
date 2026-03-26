using System.Linq;
using System.Threading.Tasks;
using App.BLL.Services;
using App.Domain.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApp.ViewModels;

namespace WebApp.Controllers;

[Authorize]
public class MyOfficeController : Controller
{
    private readonly ProfileService _profileService;
    private readonly BookingService _bookingService;
    private readonly UserManager<AppUser> _userManager;

    public MyOfficeController(ProfileService profileService, BookingService bookingService, UserManager<AppUser> userManager)
    {
        _profileService = profileService;
        _bookingService = bookingService;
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
    public async Task<IActionResult> Schedule()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToAction("Index", "Home");
        }

        // Get user's services
        var services = await _bookingService.GetProviderServicesAsync(user.Id);

        // Get bookings and slots
        var (upcomingBookings, pastBookings, availabilitySlots) = await _bookingService.GetProviderScheduleAsync(user.Id);

        ViewData["Services"] = services;
        ViewData["UpcomingBookings"] = upcomingBookings;
        ViewData["PastBookings"] = pastBookings;
        ViewData["AvailabilitySlots"] = availabilitySlots;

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
            var slot = await _bookingService.CreateAvailabilitySlotAsync(serviceId, user.Id, startTime, notes);
            var service = (await _bookingService.GetProviderServicesAsync(user.Id)).FirstOrDefault(s => s.Id == serviceId);
            var endTime = startTime.AddMinutes(service?.DurationMinutes ?? 60);
            TempData["SuccessMessage"] = $"Created time slot: {startTime.ToString("HH:mm")} - {endTime.ToString("HH:mm")} for {service?.Title}.";
        }
        catch
        {
            TempData["ErrorMessage"] = "Service not found.";
        }

        return RedirectToAction(nameof(Schedule));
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

        return RedirectToAction(nameof(Schedule));
    }
}
