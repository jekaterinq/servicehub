using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Contracts.DAL;
using App.BLL.Services;
using App.Domain;
using App.Domain.Enums;

namespace WebApp.Areas.Root.Controllers
{
    [Area("Root")]
    [Authorize(Roles = "root")]
    public class ReportsController : Controller
    {
        private readonly ReportService _reportService;
        private readonly IUnitOfWork _uow;

        public ReportsController(
            ReportService reportService,
            IUnitOfWork uow)
        {
            _reportService = reportService;
            _uow = uow;
        }

        // GET: /Root/Reports
        public async Task<IActionResult> Index(
            DateTime? startDate,
            DateTime? endDate,
            ReportStatus? status,
            Guid? reportReasonId)
        {
            var reports = await _reportService.GetAllReportsFilteredAsync(
                startDate,
                endDate,
                status,
                reportReasonId);

            var reasons = await _uow.ReportReasons.GetAllAsync();

            ViewData["StartDate"] = startDate;
            ViewData["EndDate"] = endDate;
            ViewData["Status"] = status;
            ViewData["ReportReasonId"] = reportReasonId;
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

            var reasons = await _uow.ReportReasons.GetAllAsync();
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

            var reasons = await _uow.ReportReasons.GetAllAsync();
            ViewData["Reasons"] = reasons.ToList();

            return View(report);
        }
    }
}