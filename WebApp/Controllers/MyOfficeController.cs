using System.Linq;
using System.Threading.Tasks;
using App.Application.Services;
using App.Domain;
using App.Domain.Entities;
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
            return RedirectToAction("Index", "Home");

        await _profileService.GetOrCreateProfileAsync(user.Id);

        var servicesCount = await _profileService.GetUserServicesCountAsync(user.Id);

        var vm = new MyOfficeViewModel
        {
            ServicesCount = servicesCount
        };

        return View(vm);
    }

    // GET: /MyOffice/Schedule - View schedule and bookings
    public async Task<IActionResult> Schedule(DateTime? startDate, DateTime? endDate)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToAction("Index", "Home");
        }

        var (providerUpcoming, providerPast) =
            await _bookingService.GetProviderBookingsAsync(user.Id, startDate, endDate);

        var allUpcoming = providerUpcoming
            .OrderBy(b => b.ScheduledAt)
            .ToList();

        var allPast = providerPast
            .OrderByDescending(b => b.ScheduledAt)
            .ToList();

        var vm = new ScheduleViewModel
        {
            StartDate = startDate,
            EndDate = endDate,

            Upcoming = allUpcoming.Select(b => new BookingScheduleItemViewModel
            {
                Id = b.Id,
                ScheduledAt = b.ScheduledAt,
                DurationMinutes = b.Service?.DurationMinutes ?? 60,
                ServiceTitle = b.Service!.Title,
                ClientName = b.Client?.Profile != null
                    ? $"{b.Client.Profile.FirstName} {b.Client.Profile.LastName}"
                    : b.Client?.UserName,
                Price = b.TotalPrice,
                Status = b.Status
            }).ToList(),

            Past = allPast.Select(b => new BookingScheduleItemViewModel
            {
                Id = b.Id,
                ScheduledAt = b.ScheduledAt,
                DurationMinutes = b.Service?.DurationMinutes ?? 60,
                ServiceTitle = b.Service!.Title,
                ClientName = b.Client?.Profile != null
                    ? $"{b.Client.Profile.FirstName} {b.Client.Profile.LastName}"
                    : b.Client?.UserName,
                Price = b.TotalPrice,
                Status = b.Status
            }).ToList()
        };

        return View(vm);
    }

    // POST: /MyOffice/CreateAvailabilitySlot
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateAvailabilitySlot(AvailabilityViewModel vm)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToAction("Index", "Home");
        }

        if (vm.SelectedServiceId == null || vm.StartTime == null)
        {
            TempData["ErrorMessage"] = "Invalid data";
            return RedirectToAction(nameof(Availability));
        }

        await _myServicesService.CreateAvailabilitySlotAsync(
            vm.SelectedServiceId.Value,
            user.Id,
            new AvailabilitySlot
            {
                StartTime = vm.StartTime.Value,
                Notes = vm.Notes
            });

        TempData["SuccessMessage"] = App.Resources.Views.MyOffice.Availibility.SuccessCreate;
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
            TempData["SuccessMessage"] = App.Resources.Views.MyOffice.Availibility.SuccessDelete;
        }
        else
        {
            TempData["ErrorMessage"] = App.Resources.Views.MyOffice.Availibility.ErrorDelete;
        }

        return RedirectToAction(nameof(Availability));
    }

    // GET: /MyOffice/Availability - Manage availability slots
    public async Task<IActionResult> Availability()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return RedirectToAction("Index", "Home");

        var services = await _myServicesService.GetUserServicesAsync(user.Id);
        var slots = await _bookingService.GetProviderSlotsAsync(user.Id);

        var vm = new AvailabilityViewModel
        {
            Services = services.Select(s => new ServiceItemViewModel
            {
                Id = s.Id,
                Title = s.Title ?? "",
                DurationMinutes = s.DurationMinutes
            }).ToList(),

            Slots = slots.Select(s => new AvailabilitySlotViewModel
            {
                Id = s.Id,
                StartTime = s.StartTime,
                EndTime = s.EndTime,
                IsAvailable = s.IsAvailable
            }).ToList()
        };

        return View(vm);
    }
}
