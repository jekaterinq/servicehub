using App.BLL.Services;
using App.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApp.ViewModels;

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

    // ---------- INDEX ----------
    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        var reports = await _reportService.GetReportsByUserAsync(user.Id);

        var vm = new ReportsIndexViewModel
        {
            Reports = reports.Select(r => new ReportItemViewModel
            {
                Id = r.Id,
                Title = r.Title,
                Category = r.ReportReason?.Name?.Translate(),
                Status = r.Status,
                CreatedAt = r.CreatedAt
            }).ToList()
        };

        return View(vm);
    }

    // ---------- CREATE GET ----------
    [HttpGet]
    public async Task<IActionResult> Create(Guid bookingId)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        var booking = await _bookingService.GetBookingDetailsForUserAsync(bookingId, user.Id);
        if (booking == null) return NotFound();

        if (await _reportService.HasUserReportedTargetAsync(
            ReportTargetType.Booking, bookingId, user.Id))
        {
            TempData["Error"] = @App.Resources.Views.Reports.Index.AlreadyReported;
            return RedirectToAction("Index");
        }

        var reasons = await _reportService.GetActiveReasonsAsync();

        var vm = new ReportCreateViewModel
        {
            TargetId = bookingId,
            TargetTitle = booking.Service?.Title ?? "Unknown",
            ProviderName = booking.Provider?.Profile != null
                ? $"{booking.Provider.Profile.FirstName} {booking.Provider.Profile.LastName}"
                : null,
            ScheduledAt = booking.ScheduledAt,
            Reasons = reasons.Select(r => new ReportReasonItemViewModel
            {
                Id = r.Id,
                Name = r.Name?.Translate() ?? "",
                Description = r.Description?.Translate()
            }).ToList()
        };

        return View(vm);
    }

    // ---------- CREATE POST ----------
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Guid bookingId, ReportCreateViewModel vm)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        var booking = await _bookingService.GetBookingDetailsForUserAsync(bookingId, user.Id);
        if (booking == null) return NotFound();

        if (string.IsNullOrWhiteSpace(vm.CreateTitle))
            ModelState.AddModelError(nameof(vm.CreateTitle), "Required");

        if (string.IsNullOrWhiteSpace(vm.CreateDescription))
            ModelState.AddModelError(nameof(vm.CreateDescription), "Required");

        if (!ModelState.IsValid)
        {
            var reasons = await _reportService.GetActiveReasonsAsync();

            vm.TargetTitle = booking.Service?.Title ?? "";
            vm.ProviderName = booking.Provider?.Profile != null
                ? $"{booking.Provider.Profile.FirstName} {booking.Provider.Profile.LastName}"
                : null;
            vm.ScheduledAt = booking.ScheduledAt;
            vm.Reasons = reasons.Select(r => new ReportReasonItemViewModel
            {
                Id = r.Id,
                Name = r.Name?.Translate() ?? "",
                Description = r.Description?.Translate()
            }).ToList();

            return View(vm);
        }

        await _reportService.CreateReportAsync(
            ReportTargetType.Booking,
            bookingId,
            vm.ReportReasonId,
            vm.CreateTitle!,
            vm.CreateDescription!,
            user.Id);

        return RedirectToAction("Index");
    }

    // ---------- DETAILS ----------
    public async Task<IActionResult> Details(Guid id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        var report = await _reportService.GetReportByIdAsync(id);
        if (report == null) return NotFound();

        if (report.ReporterId != user.Id) return Forbid();

        var vm = new ReportDetailsViewModel
        {
            Id = report.Id,
            Title = report.Title,
            Category = report.ReportReason?.Name?.Translate(),
            Status = report.Status,
            CreatedAt = report.CreatedAt,
            Description = report.Description,
            AdminResponse = report.AdminResponse
        };

        return View(vm);
    }
}