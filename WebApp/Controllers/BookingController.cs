using App.BLL.Services;
using App.Domain;
using App.Domain.Enums;
using App.Domain.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApp.ViewModels;

namespace WebApp.Controllers;

[ApiExplorerSettings(IgnoreApi = true)]
[Authorize]
public class BookingController : Controller
{
    private readonly BookingService _bookingService;
    private readonly UserManager<AppUser> _userManager;

    public BookingController(BookingService bookingService, UserManager<AppUser> userManager)
    {
        _bookingService = bookingService;
        _userManager = userManager;
    }

    // =========================
    // CREATE (GET)
    // =========================
    [HttpGet]
    public async Task<IActionResult> Create(Guid serviceId)
    {
        return await BuildCreateView(serviceId);
    }

    // =========================
    // CREATE (POST)
    // =========================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BookingCreateViewModel vm)
    {
        var service = await _bookingService.GetServiceWithSlotsAsync(vm.ServiceId);

        if (service == null)
            return NotFound();

        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Challenge();

        // validate slot selected
        if (vm.SelectedSlotId == Guid.Empty)
        {
            ModelState.AddModelError("", "Please select a time slot.");
            return await BuildCreateView(vm.ServiceId);
        }

        var slot = await _bookingService.GetSlotAsync(vm.SelectedSlotId, vm.ServiceId);

        // validate slot
        if (slot == null || !slot.IsAvailable ||
            (slot.Bookings != null && slot.Bookings.Any(b =>
                b.Status != BookingStatus.CancelledByClient &&
                b.Status != BookingStatus.CancelledByProvider)))
        {
            ModelState.AddModelError("", "Invalid or already booked slot.");
            return await BuildCreateView(vm.ServiceId);
        }

        await _bookingService.CreateBookingAsync(
            vm.ServiceId,
            service.ProviderId,
            user.Id,
            slot.Id,
            service.Price,
            vm.Note
        );

        TempData["SuccessMessage"] = "Booking created successfully";

        return RedirectToAction(nameof(MyBookings));
    }

    // =========================
    // MY BOOKINGS
    // =========================
    [Route("MyBookings")]
    public async Task<IActionResult> MyBookings()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Challenge();

        var (upcoming, past) = await _bookingService.GetClientBookingsAsync(user.Id);

        var vm = new BookingListViewModel
        {
            Upcoming = upcoming.Select(b => new BookingListItemViewModel
            {
                Id = b.Id,
                ServiceTitle = b.Service!.Title,
                Category = b.Service.Category?.Name,
                ScheduledAt = b.ScheduledAt,
                Price = b.TotalPrice,
                Status = b.Status.ToString(),
                ProviderName = b.Provider?.Profile != null
                    ? $"{b.Provider.Profile.FirstName} {b.Provider.Profile.LastName}"
                    : null
            }).ToList(),

            Past = past.Select(b => new BookingListItemViewModel
            {
                Id = b.Id,
                ServiceTitle = b.Service!.Title,
                Category = b.Service.Category?.Name,
                ScheduledAt = b.ScheduledAt,
                Price = b.TotalPrice,
                Status = b.Status.ToString(),
                ProviderName = b.Provider?.Profile != null
                    ? $"{b.Provider.Profile.FirstName} {b.Provider.Profile.LastName}"
                    : null
            }).ToList()
        };

        return View(vm);
    }

    // =========================
    // DETAILS
    // =========================
    [Route("Details/{id}")]
    public async Task<IActionResult> Details(Guid id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Challenge();

        var booking = await _bookingService.GetBookingDetailsAsync(id, user.Id);

        if (booking == null)
            return NotFound();

        var vm = new BookingDetailsViewModel
        {
            Id = booking.Id,
            ServiceTitle = booking.Service!.Title,
            Category = booking.Service.Category?.Name,
            Price = booking.TotalPrice,
            StartTime = booking.ScheduledAt,
            EndTime = booking.ScheduledAt.AddMinutes(booking.Service.DurationMinutes),
            Status = booking.Status.ToString(),
            ProviderName = booking.Provider?.Profile != null
                ? $"{booking.Provider.Profile.FirstName} {booking.Provider.Profile.LastName}"
                : null,
            Note = booking.Note,
            ProviderNote = booking.AvailabilitySlot?.Notes
        };

        return View(vm);
    }

    // =========================
    // ACTIONS
    // =========================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ClientCancel(Guid id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Challenge();

        await _bookingService.CancelBookingAsync(id, user.Id, false);

        return RedirectToAction(nameof(MyBookings));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Pay(Guid id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Challenge();

        await _bookingService.MarkAsPaidAsync(id, user.Id);

        return RedirectToAction(nameof(MyBookings));
    }
    
    
    // =========================
    // PROVIDER ACTIONS
    // =========================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ProviderConfirm(Guid id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Challenge();

        await _bookingService.ConfirmBookingAsync(id, user.Id);

        return RedirectToAction("Schedule", "MyOffice");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ProviderCancel(Guid id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Challenge();

        await _bookingService.CancelBookingAsync(id, user.Id, true);

        return RedirectToAction("Schedule", "MyOffice");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ProviderComplete(Guid id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Challenge();

        await _bookingService.CompleteAsync(id, user.Id);

        return RedirectToAction("Schedule", "MyOffice");
    }

    // =========================
    // HELPER
    // =========================
    private async Task<IActionResult> BuildCreateView(Guid serviceId)
    {
        var service = await _bookingService.GetServiceWithSlotsAsync(serviceId);

        if (service == null)
            return NotFound();

        var now = DateTime.UtcNow;

        var slots = service.AvailabilitySlots?
            .Where(s => s.IsAvailable && s.StartTime > now)
            .ToList() ?? new List<AvailabilitySlot>();

        var grouped = slots
            .GroupBy(s => s.StartTime.Date)
            .ToDictionary(g => g.Key, g => g.ToList());

        var vm = new BookingCreateViewModel
        {
            ServiceId = service.Id,
            ServiceTitle = service.Title,
            Price = service.Price,
            DurationMinutes = service.DurationMinutes,
            Category = service.Category?.Name,
            ProviderName = service.Provider?.Profile != null
                ? $"{service.Provider.Profile.FirstName} {service.Provider.Profile.LastName}"
                : null,
            AvailableDates = grouped.Keys.OrderBy(x => x).ToList(),
            SlotsByDate = grouped.ToDictionary(
                g => g.Key,
                g => g.Value.Select(s => new BookingSlotViewModel
                {
                    Id = s.Id,
                    StartTime = s.StartTime,
                    EndTime = s.EndTime,
                    Notes = s.Notes
                }).ToList()
            )
        };

        return View("Create", vm);
    }
    
}