using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using App.BLL.Services;
using App.Domain;
using App.Domain.Enums;

namespace WebApp.Areas.Root.Controllers
{
    [Area("Root")]
    [Authorize(Roles = "root, admin")]
    public class ReportsController : Controller
    {
        private readonly ReportService _reportService;

        public ReportsController(ReportService reportService)
        {
            _reportService = reportService;
        }

        // GET: /Root/Reports
        public async Task<IActionResult> Index(
            DateTime? startDate,
            DateTime? endDate,
            ReportStatus? status,
            Guid? reportReasonId,
            ReportTargetType? targetType)
        {
        var reports = await _reportService.GetAllReportsFilteredAsync(
            startDate,
            endDate,
            status,
            reportReasonId,
            targetType);

            var reasons = await _reportService.GetAllReasonsAsync();

            ViewData["StartDate"] = startDate;
            ViewData["EndDate"] = endDate;
            ViewData["Status"] = status;
            ViewData["ReportReasonId"] = reportReasonId;
            ViewData["TargetType"] = targetType;
            ViewData["Reasons"] = reasons.ToList();

            return View(reports);
        }

        // GET: /Root/Reports/Details/{id}
        public async Task<IActionResult> Details(Guid id)
        {
            var report = await _reportService.GetReportByIdAsync(id);
            if (report == null)
            {
                return NotFound();
            }

            return View(report);
        }

        // GET: /Root/Reports/Edit/{id}
        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var report = await _reportService.GetReportByIdAsync(id);
            if (report == null)
            {
                return NotFound();
            }

            var reasons = await _reportService.GetAllReasonsAsync();
            ViewData["Reasons"] = reasons.ToList();

            return View(report);
        }

        // POST: /Root/Reports/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            Guid id,
            ReportStatus Status,
            string? AdminResponse)
        {
            var report = await _reportService.GetReportByIdAsync(id);
            if (report == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                await _reportService.UpdateReportWithResponseAsync(
                    id,
                    Status,
                    string.IsNullOrWhiteSpace(AdminResponse) ? null : AdminResponse.Trim());

                TempData["Success"] = "Report updated successfully.";
                return RedirectToAction("Index");
            }

            var reasons = await _reportService.GetAllReasonsAsync();
            ViewData["Reasons"] = reasons.ToList();

            return View(report);
        }

        // POST: /Root/Reports/DeleteService/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteService(Guid id)
        {
            var success = await _reportService.AdminDeleteServiceAsync(id);
            if (!success)
            {
                return NotFound();
            }

            TempData["Success"] = "Service deleted successfully. Related bookings have been cancelled.";
            return RedirectToAction("Index");
        }

        // POST: /Root/Reports/BlockProfile/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BlockProfile(Guid id, string? blockReason)
        {
            var success = await _reportService.SetProfileBlockedAsync(id, true, blockReason);
            if (!success)
            {
                return NotFound();
            }

            TempData["Success"] = "Profile has been blocked.";
            return RedirectToAction("Index");
        }

        // POST: /Root/Reports/UnblockProfile/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UnblockProfile(Guid id)
        {
            var success = await _reportService.SetProfileBlockedAsync(id, false);
            if (!success)
            {
                return NotFound();
            }

            TempData["Success"] = "Profile has been unblocked.";
            return RedirectToAction("Index");
        }

        // POST: /Root/Reports/CancelBooking/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelBooking(Guid id)
        {
            var success = await _reportService.CancelBookingAsync(id);
            if (!success)
            {
                return NotFound();
            }

            TempData["Success"] = "Booking has been cancelled.";
            return RedirectToAction("Index");
        }

        // POST: /Root/Reports/DeleteBooking/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteBooking(Guid id)
        {
            var success = await _reportService.DeleteBookingAsync(id);
            if (!success)
            {
                return NotFound();
            }

            TempData["Success"] = "Booking has been deleted.";
            return RedirectToAction("Index");
        }
    }
}
