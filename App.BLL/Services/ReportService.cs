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
        var reasons = await _uow.ReportReasons.FindAsync(r => r.IsActive);
        return reasons.ToList();
    }

    /// <summary>
    /// Gets all report reasons (including inactive) - for admin use
    /// </summary>
    public async Task<IEnumerable<ReportReason>> GetAllReasonsAsync()
    {
        return await _uow.ReportReasons.GetAllAsync();
    }

    public async Task<ReportReason?> GetReasonByIdAsync(Guid reasonId)
    {
        return await _uow.ReportReasons.GetByIdAsync(reasonId);
    }

    /// <summary>
    /// Creates a report for a specific target (Booking, Service, or Profile)
    /// </summary>
    public async Task<Report> CreateReportAsync(
        ReportTargetType targetType,
        Guid targetId,
        Guid? reportReasonId,
        string title,
        string description,
        Guid reporterId)
    {
        // Validate target exists based on type
        switch (targetType)
        {
            case ReportTargetType.Booking:
                var booking = await _uow.Bookings.GetByIdAsync(targetId);
                if (booking == null)
                    throw new InvalidOperationException($"Booking with ID {targetId} not found.");
                break;

            case ReportTargetType.Service:
                var service = await _uow.Services.GetByIdAsync(targetId);
                if (service == null)
                    throw new InvalidOperationException($"Service with ID {targetId} not found.");
                break;

            case ReportTargetType.Profile:
                var profile = await _uow.Profiles.GetByIdAsync(targetId);
                if (profile == null)
                    throw new InvalidOperationException($"Profile with ID {targetId} not found.");
                break;
        }

        // Validate user hasn't already reported this target
        var existingReport = await _uow.Reports.FirstOrDefaultAsync(
            r => r.TargetType == targetType && r.TargetId == targetId && r.ReporterId == reporterId);
        
        if (existingReport != null)
        {
            throw new InvalidOperationException("You have already reported this entity.");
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
            TargetType = targetType,
            TargetId = targetId,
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

    /// <summary>
    /// Gets a report by ID with resolved target entity
    /// </summary>
    public async Task<Report?> GetReportByIdAsync(Guid reportId)
    {
        var report = await _uow.Reports.FirstOrDefaultAsync(
            r => r.Id == reportId,
            r => r.ReportReason!,
            r => r.Reporter!,
            r => r.Reporter!.Profile!);
        
        if (report == null) return null;

        // Resolve the target entity based on TargetType
        await ResolveTargetEntityAsync(report);
        
        return report;
    }

    /// <summary>
    /// Gets reports for a specific user
    /// </summary>
    public async Task<IEnumerable<Report>> GetReportsByUserAsync(Guid userId)
    {
        var reports = await _uow.Reports.FindAsync(
            r => r.ReporterId == userId,
            r => r.ReportReason!,
            r => r.Reporter!,
            r => r.Reporter!.Profile!);
        
        // Resolve target entities
        var reportList = reports.ToList();
        foreach (var report in reportList)
        {
            await ResolveTargetEntityAsync(report);
        }
        
        return reportList.OrderByDescending(r => r.CreatedAt).ToList();
    }

    /// <summary>
    /// Gets all reports with optional filtering
    /// </summary>
    public async Task<IEnumerable<Report>> GetAllReportsAsync()
    {
        var reports = await _uow.Reports.FindAsync(
            r => true,
            r => r.ReportReason!,
            r => r.Reporter!,
            r => r.Reporter!.Profile!);
        
        // Resolve target entities
        var reportList = reports.ToList();
        foreach (var report in reportList)
        {
            await ResolveTargetEntityAsync(report);
        }
        
        return reportList.OrderByDescending(r => r.CreatedAt).ToList();
    }

    /// <summary>
    /// Gets filtered reports with additional filtering options
    /// </summary>
    public async Task<IEnumerable<Report>> GetAllReportsFilteredAsync(
        DateTime? startDate,
        DateTime? endDate,
        ReportStatus? status,
        Guid? reportReasonId,
        ReportTargetType? targetType)
    {
        var reports = await _uow.Reports.FindAsync(
            r => true,
            r => r.ReportReason!,
            r => r.Reporter!,
            r => r.Reporter!.Profile!);
        
        var query = reports.AsEnumerable();

        // Apply filters
        if (startDate.HasValue)
            query = query.Where(r => r.CreatedAt >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(r => r.CreatedAt <= endDate.Value);

        if (status.HasValue)
            query = query.Where(r => r.Status == status.Value);

        if (reportReasonId.HasValue)
            query = query.Where(r => r.ReportReasonId == reportReasonId.Value);

        if (targetType.HasValue)
            query = query.Where(r => r.TargetType == targetType.Value);

        var reportList = query.OrderByDescending(r => r.CreatedAt).ToList();
        
        // Resolve target entities
        foreach (var report in reportList)
        {
            await ResolveTargetEntityAsync(report);
        }
        
        return reportList;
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

    public async Task<bool> HasUserReportedTargetAsync(ReportTargetType targetType, Guid targetId, Guid userId)
    {
        var report = await _uow.Reports.FirstOrDefaultAsync(
            r => r.TargetType == targetType && r.TargetId == targetId && r.ReporterId == userId);
        
        return report != null;
    }

    public async Task<bool> UpdateReportWithResponseAsync(
        Guid reportId,
        ReportStatus newStatus,
        string? adminResponse)
    {
        var report = await _uow.Reports.GetByIdAsync(reportId);
        if (report == null) return false;

        report.Status = newStatus;
        report.AdminResponse = adminResponse;
        report.UpdatedAt = DateTime.UtcNow;

        _uow.Reports.Update(report);
        await _uow.SaveChangesAsync();

        return true;
    }

    /// <summary>
    /// Resolves the target entity based on TargetType and TargetId.
    /// The resolved entity is stored in a temporary property for display purposes.
    /// </summary>
    private async Task ResolveTargetEntityAsync(Report report)
    {
        switch (report.TargetType)
        {
            case ReportTargetType.Booking:
                report.TargetEntity = await _uow.Bookings.FirstOrDefaultAsync(
                    b => b.Id == report.TargetId,
                    b => b.Service!,
                    b => b.Client!.Profile!,
                    b => b.Provider!.Profile!);
                break;

            case ReportTargetType.Service:
                report.TargetEntity = await _uow.Services.FirstOrDefaultAsync(
                    s => s.Id == report.TargetId,
                    s => s.Provider!.Profile!,
                    s => s.Category!);
                break;

            case ReportTargetType.Profile:
                report.TargetEntity = await _uow.Profiles.FirstOrDefaultAsync(
                    p => p.Id == report.TargetId,
                    p => p.AppUser!);
                break;
        }
    }

    /// <summary>
    /// Gets a Booking by ID (for admin actions)
    /// </summary>
    public async Task<Booking?> GetBookingByIdAsync(Guid bookingId)
    {
        return await _uow.Bookings.FirstOrDefaultAsync(
            b => b.Id == bookingId,
            b => b.Service!,
            b => b.Client!.Profile!,
            b => b.Provider!.Profile!);
    }

    /// <summary>
    /// Gets a Service by ID (for admin actions)
    /// </summary>
    public async Task<Service?> GetServiceByIdAsync(Guid serviceId)
    {
        return await _uow.Services.FirstOrDefaultAsync(
            s => s.Id == serviceId,
            s => s.Provider!.Profile!,
            s => s.Category!);
    }

    /// <summary>
    /// Gets a Profile by ID (for admin actions)
    /// </summary>
    public async Task<Profile?> GetProfileByIdAsync(Guid profileId)
    {
        return await _uow.Profiles.FirstOrDefaultAsync(
            p => p.Id == profileId,
            p => p.AppUser!);
    }

    /// <summary>
    /// Gets all bookings related to a service
    /// </summary>
    public async Task<IEnumerable<Booking>> GetBookingsByServiceIdAsync(Guid serviceId)
    {
        return await _uow.Bookings.FindAsync(
            b => b.ServiceId == serviceId,
            b => b.Client!.Profile!,
            b => b.Provider!.Profile!);
    }

    /// <summary>
    /// Deletes a service and optionally handles related bookings
    /// </summary>
    public async Task<bool> DeleteServiceAsync(Guid serviceId, bool cascadeBookings = false)
    {
        var service = await _uow.Services.GetByIdAsync(serviceId);
        if (service == null) return false;

        if (cascadeBookings)
        {
            // Get all bookings for this service
            var bookings = await _uow.Bookings.FindAsync(b => b.ServiceId == serviceId);
            foreach (var booking in bookings)
            {
                _uow.Bookings.Remove(booking);
            }
        }

        _uow.Services.Remove(service);
        await _uow.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Admin deletes a service and cancels related active bookings (not completed/cancelled ones)
    /// </summary>
    public async Task<bool> AdminDeleteServiceAsync(Guid serviceId)
    {
        var service = await _uow.Services.GetByIdAsync(serviceId);
        if (service == null) return false;

        // Cancel related active bookings (not completed or already cancelled)
        var relatedBookings = await _uow.Bookings.FindAsync(b => b.ServiceId == serviceId);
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
        return true;
    }

    /// <summary>
    /// Blocks or unblocks a profile
    /// </summary>
    public async Task<bool> SetProfileBlockedAsync(Guid profileId, bool isBlocked, string? blockReason = null)
    {
        var profile = await _uow.Profiles.GetByIdAsync(profileId);
        if (profile == null) return false;

        profile.IsBlocked = isBlocked;
        profile.BlockReason = blockReason;
        _uow.Profiles.Update(profile);
        await _uow.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Cancels a booking (sets status to CancelledByProvider)
    /// </summary>
    public async Task<bool> CancelBookingAsync(Guid bookingId)
    {
        var booking = await _uow.Bookings.GetByIdAsync(bookingId);
        if (booking == null) return false;

        booking.Status = BookingStatus.CancelledByProvider;
        booking.CancelledAt = DateTime.UtcNow;
        _uow.Bookings.Update(booking);
        await _uow.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Deletes a booking completely
    /// </summary>
    public async Task<bool> DeleteBookingAsync(Guid bookingId)
    {
        var booking = await _uow.Bookings.GetByIdAsync(bookingId);
        if (booking == null) return false;

        _uow.Bookings.Remove(booking);
        await _uow.SaveChangesAsync();
        return true;
    }

    public async Task<bool> TargetExistsAsync(ReportTargetType targetType, Guid targetId)
    {
        return targetType switch
        {
            ReportTargetType.Booking => await _uow.Bookings.GetByIdAsync(targetId) != null,
            ReportTargetType.Service => await _uow.Services.GetByIdAsync(targetId) != null,
            ReportTargetType.Profile => await _uow.Profiles.GetByIdAsync(targetId) != null,
            _ => false
        };
    }
}
