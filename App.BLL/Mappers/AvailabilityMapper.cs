using App.Domain;
using App.DTO.v1.Availability;

namespace App.BLL.Mappers
{
    public static class AvailabilityMapper
    {
        public static AvailabilitySlotDto ToDto(AvailabilitySlot slot, App.Domain.Service service)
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