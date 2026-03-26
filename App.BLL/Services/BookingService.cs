using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using App.DAL.EF;
using App.Domain;
using App.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace App.BLL.Services;

public class BookingService
{
    private readonly AppDbContext _context;

    public BookingService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Service?> GetServiceWithSlotsAsync(Guid serviceId)
    {
        return await _context.Services
            .Include(s => s.Category)
            .Include(s => s.Provider!)
                .ThenInclude(u => u.Profile)
            .Include(s => s.AvailabilitySlots)
                .ThenInclude(availabilitySlot => availabilitySlot.Bookings!)
            .FirstOrDefaultAsync(s => s.Id == serviceId);
    }

    public async Task<Service?> GetServiceForCreateAsync(Guid serviceId)
    {
        return await _context.Services
            .Include(s => s.Category)
            .Include(s => s.Provider!)
                .ThenInclude(u => u.Profile)
            .Include(s => s.AvailabilitySlots)
                .ThenInclude(availabilitySlot => availabilitySlot.Bookings!)
            .FirstOrDefaultAsync(s => s.Id == serviceId);
    }

    public static List<AvailabilitySlot> GetAvailableSlots(Service service)
    {
        return service.AvailabilitySlots
            .Where(s => s.IsAvailable && s.StartTime > DateTime.Now)
            .Where(s => !s.Bookings!.Any(b => b.Status != BookingStatus.CancelledByClient && b.Status != BookingStatus.CancelledByProvider))
            .OrderBy(s => s.StartTime)
            .ToList();
    }

    public static Dictionary<DateTime, List<AvailabilitySlot>> GetSlotsByDate(List<AvailabilitySlot> availableSlots)
    {
        return availableSlots
            .GroupBy(s => s.StartTime.Date)
            .OrderBy(g => g.Key)
            .ToDictionary(g => g.Key, g => g.ToList());
    }

    public async Task<AvailabilitySlot?> GetSlotWithBookingsAsync(Guid slotId, Guid serviceId)
    {
        return await _context.AvailabilitySlots
            .Include(s => s.Bookings)
            .FirstOrDefaultAsync(s => s.Id == slotId && s.ServiceId == serviceId);
    }

    public async Task<Booking> CreateBookingAsync(Guid serviceId, Guid providerId, Guid clientId, AvailabilitySlot selectedSlot, decimal totalPrice)
    {
        var booking = new Booking
        {
            Id = Guid.NewGuid(),
            ServiceId = serviceId,
            ProviderId = providerId,
            ClientId = clientId,
            AvailabilitySlotId = selectedSlot.Id,
            ScheduledAt = selectedSlot.StartTime,
            TotalPrice = totalPrice,
            Status = BookingStatus.Pending
        };

        // Mark slot as unavailable
        selectedSlot.IsAvailable = false;

        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();

        return booking;
    }

    public async Task<(IEnumerable<Booking> Upcoming, IEnumerable<Booking> Past)> GetClientBookingsAsync(Guid clientId)
    {
        var now = DateTime.UtcNow;

        // Auto-complete bookings that have passed their end time and are paid
        var paidBookingsToComplete = await _context.Bookings
            .Where(b => b.ClientId == clientId
                && b.Status == BookingStatus.Paid
                && b.ScheduledAt.AddMinutes(b.Service!.DurationMinutes) < now)
            .ToListAsync();

        foreach (var booking in paidBookingsToComplete)
        {
            booking.Status = BookingStatus.Completed;
            booking.CompletedAt = now;
        }

        if (paidBookingsToComplete.Any())
        {
            await _context.SaveChangesAsync();
        }

        // Get all bookings from last 6 months
        var sixMonthsAgo = now.AddMonths(-6);
        var allBookings = await _context.Bookings
            .Include(b => b.Service)
                .ThenInclude(s => s!.Category)
            .Include(b => b.Provider)
                .ThenInclude(u => u!.Profile)
            .Where(b => b.ClientId == clientId && b.ScheduledAt >= sixMonthsAgo)
            .OrderByDescending(b => b.ScheduledAt)
            .ToListAsync();

        // Split into upcoming and past
        var upcomingBookings = allBookings
            .Where(b => b.ScheduledAt >= now)
            .OrderBy(b => b.ScheduledAt)
            .AsEnumerable();

        var pastBookings = allBookings
            .Where(b => b.ScheduledAt < now)
            .OrderByDescending(b => b.ScheduledAt)
            .AsEnumerable();

        return (upcomingBookings, pastBookings);
    }

    public async Task<Booking?> GetBookingDetailsAsync(Guid id, Guid userId)
    {
        return await _context.Bookings
            .Include(b => b.Service)
                .ThenInclude(s => s!.Category)
            .Include(b => b.Service)
                .ThenInclude(s => s!.Reviews)
                    .ThenInclude(r => r.Client)
            .Include(b => b.Provider)
                .ThenInclude(u => u!.Profile)
            .Include(b => b.AvailabilitySlot)
            .FirstOrDefaultAsync(b => b.Id == id && (b.ClientId == userId || b.ProviderId == userId));
    }

    public async Task<bool> ClientCancelAsync(Guid id, Guid clientId)
    {
        var booking = await _context.Bookings
            .FirstOrDefaultAsync(b => b.Id == id && b.ClientId == clientId);

        if (booking == null)
        {
            return false;
        }

        if (booking.Status != BookingStatus.Pending)
        {
            return false;
        }

        // Re-release the availability slot
        if (booking.AvailabilitySlotId != null)
        {
            await _context.Database.ExecuteSqlRawAsync(
                "UPDATE \"AvailabilitySlots\" SET \"IsAvailable\" = {0} WHERE \"Id\" = {1}",
                true,
                booking.AvailabilitySlotId!);
        }

        // Use direct SQL update
        var rowsAffected = await _context.Database
            .ExecuteSqlRawAsync(
                "UPDATE \"Bookings\" SET \"Status\" = {0}, \"CancelledAt\" = {1} WHERE \"Id\" = {2}",
                (int)BookingStatus.CancelledByClient,
                DateTime.UtcNow,
                id);

        return rowsAffected > 0;
    }

    public async Task<bool> PayAsync(Guid id, Guid clientId)
    {
        var booking = await _context.Bookings
            .FirstOrDefaultAsync(b => b.Id == id && b.ClientId == clientId);

        if (booking == null)
        {
            return false;
        }

        if (booking.Status != BookingStatus.ConfirmedByProvider)
        {
            return false;
        }

        var rowsAffected = await _context.Database
            .ExecuteSqlRawAsync(
                "UPDATE \"Bookings\" SET \"Status\" = {0}, \"PaidAt\" = {1} WHERE \"Id\" = {2}",
                (int)BookingStatus.Paid,
                DateTime.UtcNow,
                id);

        return rowsAffected > 0;
    }

    public async Task<bool> ProviderCancelAsync(Guid id, Guid providerId)
    {
        var booking = await _context.Bookings
            .Include(b => b.AvailabilitySlot)
            .FirstOrDefaultAsync(b => b.Id == id && b.ProviderId == providerId);

        if (booking == null)
        {
            return false;
        }

        if (booking.Status != BookingStatus.Pending && booking.Status != BookingStatus.ConfirmedByProvider)
        {
            return false;
        }

        // Re-release the availability slot
        if (booking.AvailabilitySlotId != null)
        {
            await _context.Database.ExecuteSqlRawAsync(
                "UPDATE \"AvailabilitySlots\" SET \"IsAvailable\" = {0} WHERE \"Id\" = {1}",
                true,
                booking.AvailabilitySlotId!);
        }

        var rowsAffected = await _context.Database
            .ExecuteSqlRawAsync(
                "UPDATE \"Bookings\" SET \"Status\" = {0}, \"CancelledAt\" = {1} WHERE \"Id\" = {2}",
                (int)BookingStatus.CancelledByProvider,
                DateTime.UtcNow,
                id);

        return rowsAffected > 0;
    }

    public async Task<bool> ProviderConfirmAsync(Guid id, Guid providerId)
    {
        var booking = await _context.Bookings
            .FirstOrDefaultAsync(b => b.Id == id && b.ProviderId == providerId);

        if (booking == null)
        {
            return false;
        }

        if (booking.Status != BookingStatus.Pending)
        {
            return false;
        }

        var rowsAffected = await _context.Database
            .ExecuteSqlRawAsync(
                "UPDATE \"Bookings\" SET \"Status\" = {0} WHERE \"Id\" = {1}",
                (int)BookingStatus.ConfirmedByProvider,
                id);

        return rowsAffected > 0;
    }

    public async Task<bool> ProviderCompleteAsync(Guid id, Guid providerId)
    {
        var booking = await _context.Bookings
            .FirstOrDefaultAsync(b => b.Id == id && b.ProviderId == providerId);

        if (booking == null)
        {
            return false;
        }

        if (booking.Status != BookingStatus.Paid)
        {
            return false;
        }

        var rowsAffected = await _context.Database
            .ExecuteSqlRawAsync(
                "UPDATE \"Bookings\" SET \"Status\" = {0}, \"CompletedAt\" = {1} WHERE \"Id\" = {2}",
                (int)BookingStatus.Completed,
                DateTime.UtcNow,
                id);

        return rowsAffected > 0;
    }

    // Provider methods for schedule view
    public async Task<(IEnumerable<Booking> Upcoming, IEnumerable<Booking> Past, IEnumerable<AvailabilitySlot> Slots)> 
        GetProviderScheduleAsync(Guid providerId)
    {
        var now = DateTime.UtcNow;

        // Auto-complete bookings that have passed their end time and are paid
        var paidBookingsToComplete = await _context.Bookings
            .Include(b => b.Service)
            .Where(b => b.ProviderId == providerId
                && b.Status == BookingStatus.Paid
                && b.ScheduledAt.AddMinutes(b.Service!.DurationMinutes) < now)
            .ToListAsync();

        foreach (var booking in paidBookingsToComplete)
        {
            booking.Status = BookingStatus.Completed;
            booking.CompletedAt = now;
        }

        if (paidBookingsToComplete.Any())
        {
            await _context.SaveChangesAsync();
        }

        var upcomingBookings = await _context.Bookings
            .Include(b => b.Service)
            .Include(b => b.Client)
            .Where(b => b.ProviderId == providerId && b.ScheduledAt >= now)
            .Where(b => b.Status != BookingStatus.CancelledByClient && b.Status != BookingStatus.CancelledByProvider && b.Status != BookingStatus.Completed)
            .OrderBy(b => b.ScheduledAt)
            .ToListAsync();

        // Get past bookings (last 6 months)
        var sixMonthsAgo = now.AddMonths(-6);
        var pastBookings = await _context.Bookings
            .Include(b => b.Service)
            .Include(b => b.Client)
            .Where(b => b.ProviderId == providerId && b.ScheduledAt >= sixMonthsAgo)
            .Where(b => b.Status == BookingStatus.Completed || b.Status == BookingStatus.CancelledByClient || b.Status == BookingStatus.CancelledByProvider)
            .OrderByDescending(b => b.ScheduledAt)
            .Take(50)
            .ToListAsync();

        // Get availability slots for the next 30 days
        var startDate = DateTime.UtcNow.Date;
        var endDate = startDate.AddDays(30);

        var availabilitySlots = await _context.AvailabilitySlots
            .Include(s => s.Service)
            .Include(s => s.Bookings)
            .Where(s => s.ProviderId == providerId && s.StartTime >= startDate && s.StartTime <= endDate)
            .OrderBy(s => s.StartTime)
            .ToListAsync();

        // Update IsAvailable based on bookings
        foreach (var slot in availabilitySlots)
        {
            slot.IsAvailable = !slot.Bookings.Any(b => b.Status != BookingStatus.CancelledByClient && b.Status != BookingStatus.CancelledByProvider);
        }

        return (upcomingBookings, pastBookings, availabilitySlots);
    }

    public async Task<IEnumerable<Service>> GetProviderServicesAsync(Guid providerId)
    {
        return await _context.Services
            .Where(s => s.ProviderId == providerId && s.IsActive)
            .ToListAsync();
    }

    public async Task<AvailabilitySlot> CreateAvailabilitySlotAsync(Guid serviceId, Guid providerId, DateTime startTime, string notes)
    {
        var service = await _context.Services
            .FirstOrDefaultAsync(s => s.Id == serviceId && s.ProviderId == providerId);

        if (service == null)
        {
            throw new InvalidOperationException("Service not found.");
        }

        var endTime = startTime.AddMinutes(service.DurationMinutes);

        var slot = new AvailabilitySlot
        {
            ServiceId = serviceId,
            ProviderId = providerId,
            StartTime = startTime,
            EndTime = endTime,
            Notes = notes ?? string.Empty,
            IsAvailable = true
        };

        _context.AvailabilitySlots.Add(slot);
        await _context.SaveChangesAsync();

        return slot;
    }

    public async Task<bool> DeleteAvailabilitySlotAsync(Guid slotId, Guid providerId)
    {
        var slot = await _context.AvailabilitySlots
            .FirstOrDefaultAsync(s => s.Id == slotId && s.ProviderId == providerId);

        if (slot == null)
        {
            return false;
        }

        _context.AvailabilitySlots.Remove(slot);
        await _context.SaveChangesAsync();

        return true;
    }
}