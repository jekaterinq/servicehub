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
            Guid? reportReasonId,
            ReportTargetType? targetType)
        {
            var reports = await _reportService.GetAllReportsFilteredAsync(
                startDate,
                endDate,
                status,
                reportReasonId,
                targetType);

            var reasons = await _uow.ReportReasons.GetAllAsync();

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

        // POST: /Root/Reports/DeleteService/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteService(Guid id)
        {
            var service = await _reportService.GetServiceByIdAsync(id);
            if (service == null)
            {
                return NotFound();
            }

            // Cancel related bookings before deleting
            var relatedBookings = await _reportService.GetBookingsByServiceIdAsync(id);
            foreach (var booking in relatedBookings)
            {
                if (booking.Status != BookingStatus.CancelledByClient && 
                    booking.Status != BookingStatus.CancelledByProvider &&
                    booking.Status != BookingStatus.Completed)
                {
                    booking.Status = BookingStatus.CancelledByProvider;
                    booking.CancelledAt = DateTime.UtcNow;
                    _uow.Bookings.Update(booking);
                }
            }

            // Delete the service
            _uow.Services.Remove(service);
            await _uow.SaveChangesAsync();

            TempData["Success"] = "Service deleted successfully. Related bookings have been cancelled.";
            return RedirectToAction("Index");
        }

        // POST: /Root/Reports/BlockProfile/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BlockProfile(Guid id, string? blockReason)
        {
            var profile = await _reportService.GetProfileByIdAsync(id);
            if (profile == null)
            {
                return NotFound();
            }

            profile.IsBlocked = true;
            profile.BlockReason = blockReason;
            
            _uow.Profiles.Update(profile);
            await _uow.SaveChangesAsync();

            TempData["Success"] = "Profile has been blocked.";
            return RedirectToAction("Index");
        }

        // POST: /Root/Reports/UnblockProfile/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UnblockProfile(Guid id)
        {
            var profile = await _reportService.GetProfileByIdAsync(id);
            if (profile == null)
            {
                return NotFound();
            }

            profile.IsBlocked = false;
            profile.BlockReason = null;
            
            _uow.Profiles.Update(profile);
            await _uow.SaveChangesAsync();

            TempData["Success"] = "Profile has been unblocked.";
            return RedirectToAction("Index");
        }

        // POST: /Root/Reports/CancelBooking/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelBooking(Guid id)
        {
            var booking = await _reportService.GetBookingByIdAsync(id);
            if (booking == null)
            {
                return NotFound();
            }

            booking.Status = BookingStatus.CancelledByProvider;
            booking.CancelledAt = DateTime.UtcNow;
            
            _uow.Bookings.Update(booking);
            await _uow.SaveChangesAsync();

            TempData["Success"] = "Booking has been cancelled.";
            return RedirectToAction("Index");
        }

        // POST: /Root/Reports/DeleteBooking/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteBooking(Guid id)
        {
            var booking = await _reportService.GetBookingByIdAsync(id);
            if (booking == null)
            {
                return NotFound();
            }

            _uow.Bookings.Remove(booking);
            await _uow.SaveChangesAsync();

            TempData["Success"] = "Booking has been deleted.";
            return RedirectToAction("Index");
        }
    }
}
