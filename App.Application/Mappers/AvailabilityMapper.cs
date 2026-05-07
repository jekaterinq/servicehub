using App.Application.DTOs.v1.Availability;
using App.Domain;
using App.Domain.Entities;

namespace App.Application.Mappers
{
    public static class AvailabilityMapper
    {
        public static AvailabilitySlotDto ToDto(AvailabilitySlot slot, Service service)
        {
            return new AvailabilitySlotDto
            {
                Id = slot.Id,
                StartTime = slot.StartTime,
                EndTime = slot.EndTime,
                IsAvailable = slot.IsAvailable,
                ServiceId = slot.ServiceId,
                ServiceTitle = service?.Title ?? string.Empty,
                Notes = slot.Notes,
                CreatedAt = slot.CreatedAt
            };
        }
    }
}