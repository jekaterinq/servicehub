using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using App.Domain;
using App.Domain.Enums;
using Contracts.DAL;
using Contracts.DAL.Repositories;

namespace App.BLL.Services;

public class BookingService
{
    private readonly IUnitOfWork _uow;

    public BookingService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    #pragma warning disable CS8603
    public async Task<Service?> GetServiceWithSlotsAsync(Guid serviceId)
    {
        var services = await _uow.Services.GetAllAsync(
            s => s.Category!,
            s => s.Provider!,
            s => s.Provider!.Profile,
            s => s.AvailabilitySlots!);
        
        return services.FirstOrDefault(s => s.Id == serviceId);
    }

    public async Task<Service?> GetServiceForCreateAsync(Guid serviceId)
    {
        var services = await _uow.Services.GetAllAsync(
            s => s.Category!,
            s => s.Provider!,
            s => s.Provider!.Profile,
            s => s.AvailabilitySlots!);
        
        return services.FirstOrDefault(s => s.Id == serviceId);
    }
    #pragma warning restore CS8603

    public static List<AvailabilitySlot> GetAvailableSlots(Service service)
    {
        if (service.AvailabilitySlots == null)
        {
            return new List<AvailabilitySlot>();
        }
        
        return service.AvailabilitySlots
            .Where(s => s.IsAvailable && s.StartTime > DateTime.Now)
            .Where(s => s.Bookings == null || !s.Bookings.Any(b => b.Status != BookingStatus.CancelledByClient && b.Status != BookingStatus.CancelledByProvider))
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
        var services = await _uow.Services.GetAllAsync(
            s => s.AvailabilitySlots!);
        
        var service = services.FirstOrDefault(s => s.Id == serviceId);
        return service?.AvailabilitySlots.FirstOrDefault(slot => slot.Id == slotId);
    }

    public async Task<Booking> CreateBookingAsync(Guid serviceId, Guid providerId, Guid clientId, AvailabilitySlot selectedSlot, decimal totalPrice, string? note = null)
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
            Status = BookingStatus.Pending,
            Note = note ?? string.Empty
        };

        // Mark slot as unavailable
        selectedSlot.IsAvailable = false;

        await _uow.Bookings.AddAsync(booking);
        await _uow.SaveChangesAsync();

        return booking;
    }

    public async Task<(IEnumerable<Booking> Upcoming, IEnumerable<Booking> Past)> GetClientBookingsAsync(Guid clientId)
    {
        var now = DateTime.UtcNow;

        // Auto-complete bookings that have passed their end time and are paid
        var allBookings = await _uow.Bookings.FindAsync(b => b.ClientId == clientId, b => b.Service!);
        var bookingsList = allBookings.ToList();
        
        foreach (var booking in bookingsList.Where(b => 
            b.Status == BookingStatus.Paid && 
            b.ScheduledAt.AddMinutes(b.Service!.DurationMinutes) < now))
        {
            booking.Status = BookingStatus.Completed;
        }

        var paidBookings = bookingsList.Where(b => b.Status == BookingStatus.Paid).ToList();
        if (paidBookings.Any())
        {
            await _uow.SaveChangesAsync();
        }

        var upcoming = bookingsList
            .Where(b => b.ScheduledAt > now && 
                   b.Status != BookingStatus.CancelledByClient && 
                   b.Status != BookingStatus.CancelledByProvider)
            .OrderBy(b => b.ScheduledAt);

        var past = bookingsList
            .Where(b => b.ScheduledAt <= now || 
                   b.Status == BookingStatus.CancelledByClient || 
                   b.Status == BookingStatus.CancelledByProvider)
            .OrderByDescending(b => b.ScheduledAt);

        return (upcoming, past);
    }

    #pragma warning disable CS8603
    public async Task<Booking?> GetBookingWithDetailsAsync(Guid bookingId, Guid userId)
    {
        var bookings = await _uow.Bookings.FindAsync(
            b => b.Id == bookingId && b.ClientId == userId,
            b => b.Service!,
            b => b.Service!.Category!,
            b => b.Provider!,
            b => b.Provider!.Profile,
            b => b.AvailabilitySlot!);
        return bookings.FirstOrDefault();
    }
    #pragma warning restore CS8603

    public async Task<bool> CancelBookingAsync(Guid bookingId, Guid userId, bool asProvider = false)
    {
        var booking = await _uow.Bookings.GetByIdAsync(bookingId);
        if (booking == null) return false;

        BookingStatus newStatus;
        if (asProvider)
        {
            if (booking.ProviderId != userId) return false;
            newStatus = BookingStatus.CancelledByProvider;
        }
        else
        {
            if (booking.ClientId != userId) return false;
            newStatus = BookingStatus.CancelledByClient;
        }

        // Make the slot available again
        if (booking.AvailabilitySlotId.HasValue)
        {
            var slot = await _uow.AvailabilitySlots.GetByIdAsync(booking.AvailabilitySlotId.Value);
            if (slot != null)
            {
                slot.IsAvailable = true;
                _uow.AvailabilitySlots.Update(slot);
            }
        }

        // Use direct SQL update
        await _uow.Bookings.ExecuteSqlRawAsync(
            "UPDATE \"Bookings\" SET \"Status\" = {0} WHERE \"Id\" = {1}",
            (int)newStatus,
            bookingId);

        return true;
    }

    public async Task<bool> ConfirmBookingAsync(Guid bookingId, Guid providerId)
    {
        var booking = await _uow.Bookings.GetByIdAsync(bookingId);
        if (booking == null || booking.ProviderId != providerId) return false;

        // Use direct SQL update
        await _uow.Bookings.ExecuteSqlRawAsync(
            "UPDATE \"Bookings\" SET \"Status\" = {0} WHERE \"Id\" = {1}",
            (int)BookingStatus.ConfirmedByProvider,
            bookingId);

        return true;
    }

    public async Task<bool> MarkAsPaidAsync(Guid bookingId, Guid clientId)
    {
        var booking = await _uow.Bookings.GetByIdAsync(bookingId);
        if (booking == null || booking.ClientId != clientId) return false;

        // Use direct SQL update
        await _uow.Bookings.ExecuteSqlRawAsync(
            "UPDATE \"Bookings\" SET \"Status\" = {0} WHERE \"Id\" = {1}",
            (int)BookingStatus.Paid,
            bookingId);

        return true;
    }

    // Provider: Get services owned by the provider
    #pragma warning disable CS8603
    public async Task<IEnumerable<Service>> GetProviderServicesAsync(Guid providerId)
    {
        var services = await _uow.Services.GetAllAsync(s => s.Category!);
        return services.Where(s => s.ProviderId == providerId).ToList();
    }
    #pragma warning restore CS8603

    // Provider: Get schedule with upcoming/past bookings and availability slots
    #pragma warning disable CS8603
    public async Task<(IEnumerable<Booking> Upcoming, IEnumerable<Booking> Past, IEnumerable<AvailabilitySlot> Slots)> GetProviderScheduleAsync(Guid providerId)
    {
        var now = DateTime.UtcNow;

        // Get bookings for this provider's services
        var allBookings = await _uow.Bookings.GetAllAsync(
            b => b.Service!,
            b => b.Client!.Profile,
            b => b.AvailabilitySlot!);
            
        var bookingsList = allBookings.Where(b => b.Service!.ProviderId == providerId).ToList();

        // Auto-complete bookings
        foreach (var booking in bookingsList.Where(b => 
            b.Status == BookingStatus.Paid && 
            b.ScheduledAt.AddMinutes(b.Service!.DurationMinutes) < now))
        {
            booking.Status = BookingStatus.Completed;
        }

        var paidBookings = bookingsList.Where(b => b.Status == BookingStatus.Paid).ToList();
        if (paidBookings.Any())
        {
            await _uow.SaveChangesAsync();
        }

        var upcoming = bookingsList
            .Where(b => b.ScheduledAt > now && 
                   b.Status != BookingStatus.CancelledByClient && 
                   b.Status != BookingStatus.CancelledByProvider)
            .OrderBy(b => b.ScheduledAt);

        var past = bookingsList
            .Where(b => b.ScheduledAt <= now || 
                   b.Status == BookingStatus.CancelledByClient || 
                   b.Status == BookingStatus.CancelledByProvider)
            .OrderByDescending(b => b.ScheduledAt);

        // Get booked slot IDs from all bookings (not cancelled)
        var bookedSlotIds = allBookings
            .Where(b => b.Status != BookingStatus.CancelledByClient && b.Status != BookingStatus.CancelledByProvider)
            .Select(b => b.AvailabilitySlotId)
            .Where(id => id != null)
            .ToHashSet();
        
        var services = await _uow.Services.GetAllAsync(s => s.AvailabilitySlots!);
        var providerServices = services.Where(s => s.ProviderId == providerId).ToList();
        var slots = providerServices
            .SelectMany(s => s.AvailabilitySlots!)
            .Where(s => s.IsAvailable && s.StartTime > now && !bookedSlotIds.Contains(s.Id))
            .OrderBy(s => s.StartTime)
            .ToList();

        return (upcoming, past, slots);
    }
    #pragma warning restore CS8603

    // Provider: Create availability slot for a service
    public async Task<AvailabilitySlot> CreateAvailabilitySlotAsync(Guid serviceId, Guid providerId, DateTime startTime, string? notes)
    {
        // Use FirstOrDefaultAsync to get a tracked entity
        var service = await _uow.Services.FirstOrDefaultAsync(
            s => s.Id == serviceId && s.ProviderId == providerId);
        
        if (service == null)
        {
            throw new InvalidOperationException("Service not found or access denied");
        }

        var slot = new AvailabilitySlot
        {
            Id = Guid.NewGuid(),
            ServiceId = serviceId,
            ProviderId = providerId,
            StartTime = startTime,
            EndTime = startTime.AddMinutes(service.DurationMinutes),
            IsAvailable = true,
            Notes = notes ?? string.Empty
        };

        await _uow.AvailabilitySlots.AddAsync(slot);
        await _uow.SaveChangesAsync();
        
        return slot;
    }

    // Provider: Delete availability slot
    public async Task<bool> DeleteAvailabilitySlotAsync(Guid slotId, Guid providerId)
    {
        var services = await _uow.Services.GetAllAsync(s => s.AvailabilitySlots!);
        var providerServices = services.Where(s => s.ProviderId == providerId).ToList();
        var serviceIds = providerServices.Select(s => s.Id).ToList();

        var slots = await _uow.AvailabilitySlots.FindAsync(s => s.Id == slotId && serviceIds.Contains(s.ServiceId));
        var slot = slots.FirstOrDefault();

        if (slot == null) return false;

        _uow.AvailabilitySlots.Remove(slot);
        await _uow.SaveChangesAsync();
        return true;
    }

    // Get booking details for client
    #pragma warning disable CS8603
    public async Task<Booking?> GetBookingDetailsAsync(Guid bookingId, Guid clientId)
    {
        var bookings = await _uow.Bookings.GetAllAsync(
            b => b.Service!,
            b => b.Service!.Category,
            b => b.Provider!.Profile,
            b => b.Client!.Profile,
            b => b.AvailabilitySlot!);
        
        return bookings.FirstOrDefault(b => b.Id == bookingId && b.ClientId == clientId);
    }
    #pragma warning restore CS8603

    // Client cancels their booking
    public async Task<bool> ClientCancelAsync(Guid bookingId, Guid clientId)
    {
        // Verify booking belongs to client
        var booking = await _uow.Bookings.GetByIdAsync(bookingId);
        if (booking == null || booking.ClientId != clientId) return false;

        // Make the slot available again before cancelling
        if (booking.AvailabilitySlotId.HasValue)
        {
            var slot = await _uow.AvailabilitySlots.GetByIdAsync(booking.AvailabilitySlotId.Value);
            if (slot != null)
            {
                slot.IsAvailable = true;
                _uow.AvailabilitySlots.Update(slot);
            }
        }

        // Use direct SQL update
        await _uow.Bookings.ExecuteSqlRawAsync(
            "UPDATE \"Bookings\" SET \"Status\" = {0} WHERE \"Id\" = {1}",
            (int)BookingStatus.CancelledByClient,
            bookingId);

        return true;
    }

    // Client makes payment (simulated)
    public async Task<bool> PayAsync(Guid bookingId, Guid clientId)
    {
        // Verify booking belongs to client
        var booking = await _uow.Bookings.GetByIdAsync(bookingId);
        if (booking == null || booking.ClientId != clientId) return false;

        // Use direct SQL update
        await _uow.Bookings.ExecuteSqlRawAsync(
            "UPDATE \"Bookings\" SET \"Status\" = {0} WHERE \"Id\" = {1}",
            (int)BookingStatus.Paid,
            bookingId);

        return true;
    }

    // Provider cancels booking
    public async Task<bool> ProviderCancelAsync(Guid bookingId, Guid providerId)
    {
        // Verify booking exists and belongs to this provider
        var booking = await _uow.Bookings.GetByIdAsync(bookingId);
        if (booking == null) return false;

        // Load Service to check provider ownership
        var service = await _uow.Services.GetByIdAsync(booking.ServiceId);
        if (service == null || service.ProviderId != providerId) return false;

        // Make the slot available again
        if (booking.AvailabilitySlotId.HasValue)
        {
            var slot = await _uow.AvailabilitySlots.GetByIdAsync(booking.AvailabilitySlotId.Value);
            if (slot != null)
            {
                slot.IsAvailable = true;
                _uow.AvailabilitySlots.Update(slot);
            }
        }

        // Use direct SQL update
        await _uow.Bookings.ExecuteSqlRawAsync(
            "UPDATE \"Bookings\" SET \"Status\" = {0} WHERE \"Id\" = {1}",
            (int)BookingStatus.CancelledByProvider,
            bookingId);

        return true;
    }

    // Provider confirms booking
    public async Task<bool> ProviderConfirmAsync(Guid bookingId, Guid providerId)
    {
        // First verify the booking exists and belongs to this provider
        // Use FindAsync which returns tracked entity
        var booking = await _uow.Bookings.GetByIdAsync(bookingId);
        if (booking == null) return false;

        // Load Service to check provider ownership
        var service = await _uow.Services.GetByIdAsync(booking.ServiceId);
        if (service == null || service.ProviderId != providerId) return false;

        // Use direct SQL update to bypass any EF tracking issues
        // Using quoted identifiers for PostgreSQL (case-sensitive)
        await _uow.Bookings.ExecuteSqlRawAsync(
            "UPDATE \"Bookings\" SET \"Status\" = {0} WHERE \"Id\" = {1}",
            (int)BookingStatus.ConfirmedByProvider,
            bookingId);
        
        return true;
    }

    // Provider marks booking as completed
    public async Task<bool> ProviderCompleteAsync(Guid bookingId, Guid providerId)
    {
        // Verify booking exists
        var booking = await _uow.Bookings.GetByIdAsync(bookingId);
        if (booking == null) return false;

        // Load Service to check provider ownership
        var service = await _uow.Services.GetByIdAsync(booking.ServiceId);
        if (service == null || service.ProviderId != providerId) return false;
        if (booking.Status != BookingStatus.Paid) return false;

        // Use direct SQL update
        await _uow.Bookings.ExecuteSqlRawAsync(
            "UPDATE \"Bookings\" SET \"Status\" = {0} WHERE \"Id\" = {1}",
            (int)BookingStatus.Completed,
            bookingId);

        return true;
    }
}