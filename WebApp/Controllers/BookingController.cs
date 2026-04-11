using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using App.BLL.Services;
using App.Domain;
using App.Domain.Enums;
using Contracts.DAL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace WebApp.Controllers;

[ApiExplorerSettings(IgnoreApi = true)]
[Authorize]
public class BookingController : Controller
{
    private readonly BookingService _bookingService;
    private readonly UserManager<App.Domain.Identity.AppUser> _userManager;
    private readonly IUnitOfWork _uow;

    public BookingController(BookingService bookingService, UserManager<App.Domain.Identity.AppUser> userManager, IUnitOfWork uow)
    {
        _bookingService = bookingService;
        _userManager = userManager;
        _uow = uow;
    }

    // GET: /Booking/Create/{serviceId}
    [HttpGet]
    public async Task<IActionResult> Create(Guid serviceId)
    {
        var service = await _bookingService.GetServiceWithSlotsAsync(serviceId);
    
        if (service == null)
        {
            return NotFound();
        }
    
        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser == null)
        {
            return Challenge();
        }
    
        var availableSlots = service.AvailabilitySlots!.Where(s => s.IsAvailable).ToList();
        var slotsByDate = availableSlots.GroupBy(s => s.StartTime.Date).ToDictionary(g => g.Key, g => g.ToList());
    
        ViewData["SlotsByDate"] = slotsByDate;
        ViewData["AvailableDates"] = slotsByDate.Keys.OrderBy(d => d).ToList();
    
        return View(service);
    }

    // POST: /Booking/Create/{serviceId}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Guid serviceId, Guid? slotId, DateTime? selectedDateTime, string? note)
    {
        var service = await _bookingService.GetServiceWithSlotsAsync(serviceId);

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
            selectedSlot = await _bookingService.GetSlotAsync(slotId.Value, serviceId);
            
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
            service = await _bookingService.GetServiceWithSlotsAsync(serviceId);

            if (service != null)
            {
                var availableSlots = service.AvailabilitySlots!.Where(s => s.IsAvailable).ToList();
                var slotsByDate = availableSlots.GroupBy(s => s.StartTime.Date).ToDictionary(g => g.Key, g => g.ToList());

                ViewData["SlotsByDate"] = slotsByDate;
                ViewData["AvailableDates"] = slotsByDate.Keys.OrderBy(d => d).ToList();
            }
            
            return View(service);
        }

        // Check if slot is still available
        if (!selectedSlot.IsAvailable)
        {
            ModelState.AddModelError("", "This time slot is no longer available.");
            
            // Reload service data
            service = await _bookingService.GetServiceWithSlotsAsync(serviceId);

            if (service != null)
            {
                var reloadedSlots = service.AvailabilitySlots!.Where(s => s.IsAvailable).ToList();
                var reloadedSlotsByDate = reloadedSlots.GroupBy(s => s.StartTime.Date).ToDictionary(g => g.Key, g => g.ToList());

                ViewData["SlotsByDate"] = reloadedSlotsByDate;
                ViewData["AvailableDates"] = reloadedSlotsByDate.Keys.OrderBy(d => d).ToList();
            }
            
            return View(service);
        }

        // Create the booking
        await _bookingService.CreateBookingAsync(
            serviceId, 
            service.ProviderId, 
            currentUser.Id, 
            selectedSlot.Id, 
            service.Price,
            note);

        TempData["SuccessMessage"] = App.Resources.Views.Booking.MyBookings.BookingCreatedSuccess;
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

        // Load bookings with all required related entities
        var bookings = await _uow.Bookings.GetAllAsync(
            b => b.ClientId == currentUser.Id,
            b => b.Service!,
            b => b.Service!.Category!,
            b => b.Provider!,
            b => b.Provider!.Profile!,
            b => b.AvailabilitySlot!
        );

        var now = DateTime.UtcNow;

        var upcoming = bookings
            .Where(b => b.ScheduledAt > now &&
                        b.Status != BookingStatus.CancelledByClient &&
                        b.Status != BookingStatus.CancelledByProvider &&
                        b.Status != BookingStatus.Completed)
            .OrderBy(b => b.ScheduledAt)
            .AsEnumerable();

        var past = bookings
            .Where(b => b.ScheduledAt <= now ||
                        b.Status == BookingStatus.CancelledByClient ||
                        b.Status == BookingStatus.CancelledByProvider ||
                        b.Status == BookingStatus.Completed)
            .OrderByDescending(b => b.ScheduledAt)
            .AsEnumerable();

        var viewModel = (Upcoming: upcoming, Past: past);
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

        var booking = await _bookingService.GetBookingDetailsAsync(id, currentUser.Id);

        if (booking == null)
        {
            return NotFound();
        }

        return View(booking);
    }

    // POST: /Booking/Cancel/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ClientCancel(Guid id)
    {
        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser == null)
        {
            return Challenge();
        }

        var success = await _bookingService.CancelBookingAsync(id, currentUser.Id, isProvider: false);
        
        if (success)
        {
            TempData["SuccessMessage"] = App.Resources.Views.Booking.MyBookings.BookingCancelledSuccess;
        }
        else
        {
            TempData["ErrorMessage"] = App.Resources.Views.Booking.MyBookings.BookingCancelError;
        }

        return RedirectToAction(nameof(MyBookings));
    }

    // POST: just for simulation (NO NEED NOW)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Pay(Guid id)
    {
        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser == null)
        {
            return Challenge();
        }

        var success = await _bookingService.MarkAsPaidAsync(id, currentUser.Id);

        if (success)
        {
            TempData["SuccessMessage"] = App.Resources.Views.Booking.MyBookings.PaymentSuccess;
        }
        else
        {
            TempData["ErrorMessage"] = App.Resources.Views.Booking.MyBookings.PaymentError;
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

        var success = await _bookingService.CancelBookingAsync(id, currentUser.Id, isProvider: true);

        if (success)
        {
            TempData["SuccessMessage"] = App.Resources.Views.Booking.MyBookings.BookingCancelledSuccess;
        }
        else
        {
            TempData["ErrorMessage"] = App.Resources.Views.Booking.MyBookings.BookingCancelError;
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

        var success = await _bookingService.ConfirmBookingAsync(id, currentUser.Id);

        if (success)
        {
            TempData["SuccessMessage"] = App.Resources.Views.Booking.MyBookings.BookingConfirmedSuccess;
        }
        else
        {
            TempData["ErrorMessage"] = App.Resources.Views.Booking.MyBookings.BookingConfirmError;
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

        var success = await _bookingService.CompleteAsync(id, currentUser.Id);

        if (success)
        {
            TempData["SuccessMessage"] = App.Resources.Views.Booking.MyBookings.BookingCompletedSuccess;
        }
        else
        {
            TempData["ErrorMessage"] = App.Resources.Views.Booking.MyBookings.BookingCompletedError;
        }

        return RedirectToAction("Schedule", "MyOffice");
    }
}
