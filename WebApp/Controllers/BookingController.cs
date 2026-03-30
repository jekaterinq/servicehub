using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using App.BLL.Services;
using App.Domain;
using App.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;

namespace WebApp.Controllers;

[Authorize]
public class BookingController : Controller
{
    private readonly BookingService _bookingService;
    private readonly UserManager<App.Domain.Identity.AppUser> _userManager;

    public BookingController(BookingService bookingService, UserManager<App.Domain.Identity.AppUser> userManager)
    {
        _bookingService = bookingService;
        _userManager = userManager;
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
    
        var availableSlots = BookingService.GetAvailableSlots(service);
        var slotsByDate = BookingService.GetSlotsByDate(availableSlots);
    
        ViewData["SlotsByDate"] = slotsByDate;
        ViewData["AvailableDates"] = slotsByDate.Keys.OrderBy(d => d).ToList();
    
        return View(service);
    }

    // POST: /Booking/Create/{serviceId}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Guid serviceId, Guid? slotId, DateTime? selectedDateTime, string? note)
    {
        var service = await _bookingService.GetServiceForCreateAsync(serviceId);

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
            selectedSlot = await _bookingService.GetSlotWithBookingsAsync(slotId.Value, serviceId);
            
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

            var availableSlots = BookingService.GetAvailableSlots(service!);
            var slotsByDate = BookingService.GetSlotsByDate(availableSlots);

            ViewData["SlotsByDate"] = slotsByDate;
            ViewData["AvailableDates"] = slotsByDate.Keys.OrderBy(d => d).ToList();
            
            return View(service);
        }

        // Check if slot is still available
        if (!selectedSlot.IsAvailable)
        {
            ModelState.AddModelError("", "This time slot is no longer available.");
            
            // Reload service data
            service = await _bookingService.GetServiceWithSlotsAsync(serviceId);

            var reloadedSlots = BookingService.GetAvailableSlots(service!);
            var reloadedSlotsByDate = BookingService.GetSlotsByDate(reloadedSlots);

            ViewData["SlotsByDate"] = reloadedSlotsByDate;
            ViewData["AvailableDates"] = reloadedSlotsByDate.Keys.OrderBy(d => d).ToList();
            
            return View(service);
        }

        // Create the booking
        await _bookingService.CreateBookingAsync(
            serviceId, 
            service.ProviderId, 
            currentUser.Id, 
            selectedSlot, 
            service.Price,
            note);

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

        var (upcoming, past) = await _bookingService.GetClientBookingsAsync(currentUser.Id);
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

        var success = await _bookingService.ClientCancelAsync(id, currentUser.Id);
        
        if (success)
        {
            TempData["SuccessMessage"] = "Booking cancelled successfully.";
        }
        else
        {
            TempData["ErrorMessage"] = "Booking not found or cannot be cancelled.";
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

        var success = await _bookingService.PayAsync(id, currentUser.Id);

        if (success)
        {
            TempData["SuccessMessage"] = "Payment successful! Your booking is confirmed.";
        }
        else
        {
            TempData["ErrorMessage"] = "Payment failed. The booking may not be confirmed yet.";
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

        var success = await _bookingService.ProviderCancelAsync(id, currentUser.Id);

        if (success)
        {
            TempData["SuccessMessage"] = "Booking cancelled successfully.";
        }
        else
        {
            TempData["ErrorMessage"] = "Booking not found or cannot be cancelled.";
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

        var success = await _bookingService.ProviderConfirmAsync(id, currentUser.Id);

        if (success)
        {
            TempData["SuccessMessage"] = "Booking confirmed successfully.";
        }
        else
        {
            TempData["ErrorMessage"] = "Booking not found or cannot be confirmed.";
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

        var success = await _bookingService.ProviderCompleteAsync(id, currentUser.Id);

        if (success)
        {
            TempData["SuccessMessage"] = "Booking marked as completed.";
        }
        else
        {
            TempData["ErrorMessage"] = "Booking not found or cannot be completed.";
        }

        return RedirectToAction("Schedule", "MyOffice");
    }
}
