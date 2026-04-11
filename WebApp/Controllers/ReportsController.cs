using System;
using System.Linq;
using System.Threading.Tasks;
using App.BLL.Services;
using App.Domain;
using App.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;

namespace WebApp.Controllers;

[ApiExplorerSettings(IgnoreApi = true)]
[Authorize]
public class ReportsController : Controller
{
    private readonly ReportService _reportService;
    private readonly BookingService _bookingService;
    private readonly UserManager<App.Domain.Identity.AppUser> _userManager;

    public ReportsController(
        ReportService reportService,
        BookingService bookingService,
        UserManager<App.Domain.Identity.AppUser> userManager)
    {
        _reportService = reportService;
        _bookingService = bookingService;
        _userManager = userManager;
    }

    // GET: /Reports
    public async Task<IActionResult> Index()
    {
        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser == null)
        {
            return Challenge();
        }

        var reports = await _reportService.GetReportsByUserAsync(currentUser.Id);
        return View(reports);
    }

    // GET: /Reports/Create/{bookingId}
    [HttpGet]
    public async Task<IActionResult> Create(Guid bookingId)
    {
        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser == null)
        {
            return Challenge();
        }

        // Get the booking details (supports both client and provider)
        var booking = await _bookingService.GetBookingDetailsForUserAsync(bookingId, currentUser.Id);
        if (booking == null)
        {
            return NotFound("Booking not found or you don't have permission to report this booking.");
        }

        // Check if user already reported this booking
        var alreadyReported = await _reportService.HasUserReportedTargetAsync(ReportTargetType.Booking, bookingId, currentUser.Id);
        if (alreadyReported)
        {
            TempData["Error"] = "You have already reported this booking.";
            return RedirectToAction("Index", "Reports");
        }

        // Get available reasons
        var reasons = await _reportService.GetActiveReasonsAsync();

        ViewData["Booking"] = booking;
        ViewData["Reasons"] = reasons.ToList();

        return View();
    }

    // POST: /Reports/Create/{bookingId}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Guid bookingId, Guid? ReportReasonId, string Title, string Description)
    {
        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser == null)
        {
            return Challenge();
        }

        // Validate booking exists and user is part of it (supports both client and provider)
        var booking = await _bookingService.GetBookingDetailsForUserAsync(bookingId, currentUser.Id);
        if (booking == null)
        {
            return NotFound("Booking not found or you don't have permission to report this booking.");
        }

        // Check if user already reported this booking
        var alreadyReported = await _reportService.HasUserReportedTargetAsync(ReportTargetType.Booking, bookingId, currentUser.Id);
        if (alreadyReported)
        {
            TempData["Error"] = "You have already reported this booking.";
            return RedirectToAction("Index", "Reports");
        }

        if (string.IsNullOrWhiteSpace(Title))
        {
            ModelState.AddModelError("Title", "Title is required.");
        }

        if (string.IsNullOrWhiteSpace(Description))
        {
            ModelState.AddModelError("Description", "Description is required.");
        }

        if (!ModelState.IsValid)
        {
            var reasons = await _reportService.GetActiveReasonsAsync();
            ViewData["Booking"] = booking;
            ViewData["Reasons"] = reasons.ToList();
            return View();
        }

        await _reportService.CreateReportAsync(
            ReportTargetType.Booking,
            bookingId,
            ReportReasonId,
            Title.Trim(),
            Description.Trim(),
            currentUser.Id);

        TempData["Success"] = "Report submitted successfully.";
        return RedirectToAction("Index");
    }

    // GET: /Reports/Details/{id}
    [HttpGet]
    public async Task<IActionResult> Details(Guid id)
    {
        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser == null)
        {
            return Challenge();
        }

        var report = await _reportService.GetReportByIdAsync(id);
        if (report == null)
        {
            return NotFound();
        }

        // Only allow the reporter to see their own reports
        if (report.ReporterId != currentUser.Id)
        {
            return Forbid();
        }

        return View(report);
    }

    // GET: /Reports/CreateService/{serviceId}
    [HttpGet]
    public async Task<IActionResult> CreateService(Guid serviceId)
    {
        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser == null)
        {
            return Challenge();
        }

        // Get the service details
        var service = await _reportService.GetServiceByIdAsync(serviceId);
        if (service == null)
        {
            return NotFound("Service not found.");
        }

        // Check if user already reported this service
        var alreadyReported = await _reportService.HasUserReportedTargetAsync(ReportTargetType.Service, serviceId, currentUser.Id);
        if (alreadyReported)
        {
            TempData["Error"] = "You have already reported this service.";
            return RedirectToAction("Index", "Reports");
        }

        // Get available reasons
        var reasons = await _reportService.GetActiveReasonsAsync();

        ViewData["Service"] = service;
        ViewData["Reasons"] = reasons.ToList();

        return View("Create");
    }

    // POST: /Reports/CreateService/{serviceId}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateService(Guid serviceId, Guid? ReportReasonId, string Title, string Description)
    {
        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser == null)
        {
            return Challenge();
        }

        // Validate service exists
        var service = await _reportService.GetServiceByIdAsync(serviceId);
        if (service == null)
        {
            return NotFound("Service not found.");
        }

        // Check if user already reported this service
        var alreadyReported = await _reportService.HasUserReportedTargetAsync(ReportTargetType.Service, serviceId, currentUser.Id);
        if (alreadyReported)
        {
            TempData["Error"] = "You have already reported this service.";
            return RedirectToAction("Index", "Reports");
        }

        if (string.IsNullOrWhiteSpace(Title))
        {
            ModelState.AddModelError("Title", "Title is required.");
        }

        if (string.IsNullOrWhiteSpace(Description))
        {
            ModelState.AddModelError("Description", "Description is required.");
        }

        if (!ModelState.IsValid)
        {
            var reasons = await _reportService.GetActiveReasonsAsync();
            ViewData["Service"] = service;
            ViewData["Reasons"] = reasons.ToList();
            return View("Create");
        }

        await _reportService.CreateReportAsync(
            ReportTargetType.Service,
            serviceId,
            ReportReasonId,
            Title.Trim(),
            Description.Trim(),
            currentUser.Id);

        TempData["Success"] = "Report submitted successfully.";
        return RedirectToAction("Index");
    }
}
