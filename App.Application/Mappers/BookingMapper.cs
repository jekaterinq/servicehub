using App.Application.DTOs.v1.Bookings;
using App.Domain;
using App.Domain.Entities;

namespace App.Application.Mappers
{
    public static class BookingMapper
    {
        public static BookingDto ToDto(Booking booking)
        {
            
            return new BookingDto
            {
                Id = booking.Id,
                Status = booking.Status.ToString(),
                ScheduledAt = booking.ScheduledAt,
                TotalPrice = booking.TotalPrice,
                CurrencyCode = booking.Service?.Currency?.Code ?? "EUR",
                PaidAt = booking.PaidAt,
                CompletedAt = booking.CompletedAt,
                CancelledAt = booking.CancelledAt,
                Note = booking.Note,
                ServiceId = booking.ServiceId,
                ServiceTitle = booking.Service?.Title ?? string.Empty,
                ServiceImageUrl = booking.Service?.ImageUrl,
                ClientId = booking.ClientId,
                ClientFirstName = booking.Client?.Profile?.FirstName ?? string.Empty,
                ClientLastName = booking.Client?.Profile?.LastName ?? string.Empty,
                ProviderId = booking.ProviderId,
                ProviderFirstName = booking.Provider?.Profile?.FirstName ?? string.Empty,
                ProviderLastName = booking.Provider?.Profile?.LastName ?? string.Empty,
                AvailabilitySlotId = booking.AvailabilitySlotId,
                SlotStartTime = booking.AvailabilitySlot?.StartTime,
                CreatedAt = booking.CreatedAt
            };
        }
    }
}