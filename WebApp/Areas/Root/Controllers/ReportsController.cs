using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using App.Application.Services;
using App.Domain;
using App.Domain.Enums;
using WebApp.Areas.Root.ViewModels;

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

            var viewModel = new ReportsIndexViewModel
            {
                Reports = reports,
                StartDate = startDate,
                EndDate = endDate,
                Status = status,
                ReportReasonId = reportReasonId,
                TargetType = targetType,
                Reasons = reasons.ToList()
            };

            return View(viewModel);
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

            var viewModel = new ReportEditViewModel
            {
                Report = report,
                Reasons = reasons.ToList()
            };

            return View(viewModel);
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
            var viewModel = new ReportEditViewModel
            {
                Report = report,
                Reasons = reasons.ToList()
            };
            return View(viewModel);
        }
    }
}
