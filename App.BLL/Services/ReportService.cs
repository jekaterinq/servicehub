using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using App.Domain;
using App.Domain.Enums;
using Contracts.DAL;
using Contracts.DAL.Repositories;

namespace App.BLL.Services;

public class ReportService
{
    private readonly IUnitOfWork _uow;

    public ReportService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<IEnumerable<ReportReason>> GetActiveReasonsAsync()
    {
        // Use FindAsync with predicate for database-side filtering
        var reasons = await _uow.ReportReasons.FindAsync(r => r.IsActive);
        return reasons.ToList();
    }

    public async Task<ReportReason?> GetReasonByIdAsync(Guid reasonId)
    {
        return await _uow.ReportReasons.GetByIdAsync(reasonId);
    }

    public async Task<Report> CreateReportAsync(
        Guid bookingId,
        Guid? reportReasonId,
        string title,
        string description,
        Guid reporterId)
    {
        // Validate booking exists
        var booking = await _uow.Bookings.GetByIdAsync(bookingId);
        if (booking == null)
        {
            throw new InvalidOperationException($"Booking with ID {bookingId} not found.");
        }

        // Validate user hasn't already reported this booking (database-side check)
        var existingReport = await _uow.Reports.FirstOrDefaultAsync(
            r => r.BookingId == bookingId && r.ReporterId == reporterId);
        
        if (existingReport != null)
        {
            throw new InvalidOperationException("You have already reported this booking.");
        }

        // Validate ReportReasonId if provided
        if (reportReasonId.HasValue)
        {
            var reason = await _uow.ReportReasons.GetByIdAsync(reportReasonId.Value);
            if (reason == null)
            {
                throw new InvalidOperationException($"Report reason with ID {reportReasonId} not found.");
            }
        }

        var report = new Report
        {
            Id = Guid.NewGuid(),
            BookingId = bookingId,
            ReportReasonId = reportReasonId,
            Title = title,
            Description = description,
            ReporterId = reporterId,
            Status = ReportStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        await _uow.Reports.AddAsync(report);
        await _uow.SaveChangesAsync();

        return report;
    }

    public async Task<Report?> GetReportByIdAsync(Guid reportId)
    {
        return await _uow.Reports.FirstOrDefaultAsync(
            r => r.Id == reportId,
            r => r.Booking!,
            r => r.ReportReason!);
    }

    public async Task<Report?> GetReportByBookingIdAsync(Guid bookingId)
    {
        return await _uow.Reports.FirstOrDefaultAsync(
            r => r.BookingId == bookingId,
            r => r.Booking!,
            r => r.ReportReason!);
    }

    public async Task<IEnumerable<Report>> GetReportsByUserAsync(Guid userId)
    {
        // Use FindAsync with predicate for database-side filtering
        var reports = await _uow.Reports.FindAsync(
            r => r.ReporterId == userId,
            r => r.Booking!,
            r => r.ReportReason!);
        
        return reports.OrderByDescending(r => r.CreatedAt).ToList();
    }

    public async Task<IEnumerable<Report>> GetAllReportsAsync()
    {
        // Use FindAsync to get all reports with optional filtering
        var reports = await _uow.Reports.FindAsync(
            r => true, // Match all - could be optimized with GetAllAsync if repository supports it
            r => r.Booking!,
            r => r.Booking!.Service!,
            r => r.Booking!.Client!.Profile!,
            r => r.ReportReason!);
        
        return reports.OrderByDescending(r => r.CreatedAt).ToList();
    }

    public async Task<bool> UpdateReportStatusAsync(Guid reportId, ReportStatus newStatus)
    {
        var report = await _uow.Reports.GetByIdAsync(reportId);
        if (report == null) return false;

        report.Status = newStatus;
        _uow.Reports.Update(report);
        await _uow.SaveChangesAsync();

        return true;
    }

    public async Task<bool> HasUserReportedBookingAsync(Guid bookingId, Guid userId)
    {
        // Use FirstOrDefaultAsync with predicate for efficient database-side check
        var report = await _uow.Reports.FirstOrDefaultAsync(
            r => r.BookingId == bookingId && r.ReporterId == userId);
        
        return report != null;
    }
}
