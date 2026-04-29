using App.Domain;
using App.Domain.Enums;
using Contracts.DAL;
using Microsoft.EntityFrameworkCore;

namespace App.BLL.Services;

public class BookingService
{
    private readonly IUnitOfWork _uow;

    public BookingService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    // 🔹 Получить сервис с слотами
    public async Task<Service?> GetServiceWithSlotsAsync(Guid serviceId)
    {
        var service = await _uow.Services.FirstOrDefaultAsync(
            s => s.Id == serviceId,
            s => s.Category!,
            s => s.Provider!,
            s => s.Provider!.Profile!,
            s => s.AvailabilitySlots!
        );

        if (service == null) return null;

        var now = DateTime.Now;

        service.AvailabilitySlots = service.AvailabilitySlots!
            .Where(s => s.IsAvailable && s.StartTime > now)
            .OrderBy(s => s.StartTime)
            .ToList();

        return service;
    }

    // 🔹 Получить конкретный слот
    public async Task<AvailabilitySlot?> GetSlotAsync(Guid slotId, Guid serviceId)
    {
        return await _uow.AvailabilitySlots.FirstOrDefaultAsync(
            s => s.Id == slotId && s.ServiceId == serviceId
        );
    }

    // 🔹 Создать бронирование
    public async Task<Booking> CreateBookingAsync(
        Guid serviceId,
        Guid providerId,
        Guid clientId,
        Guid slotId,
        decimal totalPrice,
        string? note = null)
    {
        var slot = await _uow.AvailabilitySlots.GetByIdAsync(slotId);
        if (slot == null || !slot.IsAvailable)
            throw new Exception("Slot is not available");

        // Prevent booking slots in the past
        var now = DateTime.Now;
        if (slot.StartTime <= now)
            throw new Exception("Cannot book a slot that has already started or is in the past");

        var booking = new Booking
        {
            Id = Guid.NewGuid(),
            ServiceId = serviceId,
            ProviderId = providerId,
            ClientId = clientId,
            AvailabilitySlotId = slotId,
            ScheduledAt = slot.StartTime,
            TotalPrice = totalPrice,
            Status = BookingStatus.Pending,
            Note = note ?? string.Empty
        };

        // ⚠️ важный момент — атомарность (упрощённо)
        slot.IsAvailable = false;
        _uow.AvailabilitySlots.Update(slot);

        await _uow.Bookings.AddAsync(booking);
        await _uow.SaveChangesAsync();

        return booking;
    }

    // 🔹 Получить бронирование с деталями (для клиента)
    public async Task<Booking?> GetBookingDetailsAsync(Guid bookingId, Guid clientId)
    {
        return await _uow.Bookings.Query()
            .Include(b => b.Service)!
            .ThenInclude(s => s!.Category)!
            .Include(b => b.Provider)!
            .ThenInclude(p => p!.Profile)!
            .Include(b => b.AvailabilitySlot)!
            .Where(b => b.Id == bookingId && b.ClientId == clientId)
            .FirstOrDefaultAsync();
    }

    // 🔹 Получить бронирование с деталями (для провайдера)
    public async Task<Booking?> GetBookingDetailsForProviderAsync(Guid bookingId, Guid providerId)
    {
        return await _uow.Bookings.Query()
            .Include(b => b.Service)!
            .ThenInclude(s => s!.Category)!
            .Include(b => b.Client)!
            .ThenInclude(c => c!.Profile)!
            .Include(b => b.AvailabilitySlot)!
            .Where(b => b.Id == bookingId && b.ProviderId == providerId)
            .FirstOrDefaultAsync();
    }

    // 🔹 Получить бронирование с деталями (универсальный - для клиента или провайдера)
    public async Task<Booking?> GetBookingDetailsForUserAsync(Guid bookingId, Guid userId)
    {
        return await _uow.Bookings.Query()
            .Include(b => b.Service)!
            .ThenInclude(s => s!.Category)!
            .Include(b => b.Provider)!
            .ThenInclude(p => p!.Profile)!
            .Include(b => b.Client)!
            .ThenInclude(c => c!.Profile)!
            .Include(b => b.AvailabilitySlot)!
            .Where(b => b.Id == bookingId && (b.ClientId == userId || b.ProviderId == userId))
            .FirstOrDefaultAsync();
    }

    // 🔹 Отмена (универсальная)
    public async Task<bool> CancelBookingAsync(Guid bookingId, Guid userId, bool isProvider)
    {
        var booking = await _uow.Bookings.GetByIdAsync(bookingId);
        if (booking == null) return false;

        if (isProvider && booking.ProviderId != userId) return false;
        if (!isProvider && booking.ClientId != userId) return false;

        booking.Status = isProvider
            ? BookingStatus.CancelledByProvider
            : BookingStatus.CancelledByClient;

        // вернуть слот
        if (booking.AvailabilitySlotId.HasValue)
        {
            var slot = await _uow.AvailabilitySlots.GetByIdAsync(booking.AvailabilitySlotId.Value);
            if (slot != null)
            {
                slot.IsAvailable = true;
                _uow.AvailabilitySlots.Update(slot);
            }
        }

        _uow.Bookings.Update(booking);
        await _uow.SaveChangesAsync();

        return true;
    }

    // 🔹 Подтверждение провайдером
    public async Task<bool> ConfirmBookingAsync(Guid bookingId, Guid providerId)
    {
        var booking = await _uow.Bookings.GetByIdAsync(bookingId);
        if (booking == null || booking.ProviderId != providerId) return false;

        booking.Status = BookingStatus.ConfirmedByProvider;

        _uow.Bookings.Update(booking);
        await _uow.SaveChangesAsync();

        return true;
    }

    // 🔹 Оплата
    public async Task<bool> MarkAsPaidAsync(Guid bookingId, Guid clientId)
    {
        var booking = await _uow.Bookings.GetByIdAsync(bookingId);
        if (booking == null || booking.ClientId != clientId) return false;

        booking.Status = BookingStatus.Paid;

        _uow.Bookings.Update(booking);
        await _uow.SaveChangesAsync();

        return true;
    }

    // 🔹 Завершение
    public async Task<bool> CompleteAsync(Guid bookingId, Guid providerId)
    {
        var booking = await _uow.Bookings.GetByIdAsync(bookingId);
        if (booking == null || booking.ProviderId != providerId) return false;

        if (booking.Status != BookingStatus.Paid) return false;

        booking.Status = BookingStatus.Completed;

        _uow.Bookings.Update(booking);
        await _uow.SaveChangesAsync();

        return true;
    }

    // 🔹 Список бронирований клиента (with date filter)
    public async Task<(IEnumerable<Booking> Upcoming, IEnumerable<Booking> Past)> GetClientBookingsAsync(
        Guid clientId,
        DateTime? startDate = null,
        DateTime? endDate = null)
    {
        var now = DateTime.Now;

        var query = _uow.Bookings.Query()
            .Include(b => b.Service)!
            .ThenInclude(s => s!.Category)!
            .Include(b => b.Provider)!
            .ThenInclude(p => p!.Profile)!
            .Include(b => b.AvailabilitySlot)!
            .Where(b => b.ClientId == clientId);
            
        var bookings = await query.ToListAsync();

        // Apply date filtering
        if (startDate.HasValue)
        {
            bookings = bookings.Where(b => b.ScheduledAt >= startDate.Value).ToList();
        }
        if (endDate.HasValue)
        {
            bookings = bookings.Where(b => b.ScheduledAt <= endDate.Value).ToList();
        }

        var upcoming = bookings
            .Where(b => b.ScheduledAt > now &&
                        b.Status != BookingStatus.CancelledByClient &&
                        b.Status != BookingStatus.CancelledByProvider &&
                        b.Status != BookingStatus.Completed)
            .OrderBy(b => b.ScheduledAt);

        var past = bookings
            .Where(b => b.ScheduledAt <= now ||
                        b.Status == BookingStatus.CancelledByClient ||
                        b.Status == BookingStatus.CancelledByProvider ||
                        b.Status == BookingStatus.Completed)
            .OrderByDescending(b => b.ScheduledAt);

        return (upcoming, past);
    }

    // 🔹 Список бронирований провайдера (with date filter)
    public async Task<(IEnumerable<Booking> Upcoming, IEnumerable<Booking> Past)> GetProviderBookingsAsync(
        Guid providerId,
        DateTime? startDate = null,
        DateTime? endDate = null)
    {
        var now = DateTime.Now;

        var query = _uow.Bookings.Query()
            .Include(b => b.Service)!
            .ThenInclude(s => s!.Category)!
            .Include(b => b.Client)!
            .ThenInclude(c => c!.Profile)!
            .Include(b => b.AvailabilitySlot)!
            .Where(b => b.ProviderId == providerId);
            
        var bookings = await query.ToListAsync();

        // Apply date filtering
        if (startDate.HasValue)
        {
            bookings = bookings.Where(b => b.ScheduledAt >= startDate.Value).ToList();
        }
        if (endDate.HasValue)
        {
            bookings = bookings.Where(b => b.ScheduledAt <= endDate.Value).ToList();
        }

        var upcoming = bookings
            .Where(b => b.ScheduledAt > now &&
                        b.Status != BookingStatus.CancelledByClient &&
                        b.Status != BookingStatus.CancelledByProvider &&
                        b.Status != BookingStatus.Completed)
            .OrderBy(b => b.ScheduledAt);

        var past = bookings
            .Where(b => b.ScheduledAt <= now ||
                        b.Status == BookingStatus.CancelledByClient ||
                        b.Status == BookingStatus.CancelledByProvider ||
                        b.Status == BookingStatus.Completed)
            .OrderByDescending(b => b.ScheduledAt);

        return (upcoming, past);
    }

    // 🔹 Слоты провайдера
    public async Task<IEnumerable<AvailabilitySlot>> GetProviderSlotsAsync(Guid providerId)
    {
        var now = DateTime.Now;

        return await _uow.AvailabilitySlots.GetAllAsync(
            s => s.ProviderId == providerId &&
                 s.IsAvailable &&
                 s.StartTime > now,
            s => s.Service!,
            s => s.Bookings
        );
    }

    // 🔹 Создать слот
    public async Task<AvailabilitySlot> CreateAvailabilitySlotAsync(
        Guid serviceId,
        Guid providerId,
        DateTime startTime,
        string? notes)
    {
        var service = await _uow.Services.FirstOrDefaultAsync(
            s => s.Id == serviceId && s.ProviderId == providerId
        );

        if (service == null)
            throw new Exception("Service not found or access denied");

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

    // 🔹 Удалить слот
    public async Task<bool> DeleteAvailabilitySlotAsync(Guid slotId, Guid providerId)
    {
        var slot = await _uow.AvailabilitySlots.FirstOrDefaultAsync(
            s => s.Id == slotId && s.ProviderId == providerId
        );

        if (slot == null) return false;

        _uow.AvailabilitySlots.Remove(slot);
        await _uow.SaveChangesAsync();

        return true;
    }

    // 🔹 Отменить прошлые бронирования (вызывается фоновым сервисом)
    public async Task<int> CancelPastBookingsAsync()
    {
        var now = DateTime.Now;
        var pastBookings = await _uow.Bookings.Query()
            .Where(b => b.ScheduledAt <= now &&
                       b.Status != BookingStatus.CancelledByClient &&
                       b.Status != BookingStatus.CancelledByProvider &&
                       b.Status != BookingStatus.Completed &&
                       b.Status != BookingStatus.CancelledBySystem)
            .ToListAsync();

        int cancelledCount = 0;

        foreach (var booking in pastBookings)
        {
            booking.Status = BookingStatus.CancelledBySystem;
            booking.CancelledAt = now;
            
            // вернуть слот
            if (booking.AvailabilitySlotId.HasValue)
            {
                var slot = await _uow.AvailabilitySlots.GetByIdAsync(booking.AvailabilitySlotId.Value);
                if (slot != null)
                {
                    slot.IsAvailable = true;
                    _uow.AvailabilitySlots.Update(slot);
                }
            }

            _uow.Bookings.Update(booking);
            cancelledCount++;
        }

        if (cancelledCount > 0)
        {
            await _uow.SaveChangesAsync();
        }

        return cancelledCount;
    }
}