using App.Domain.Enums;

namespace App.DTO.v1;

public class BookingDto
{
    public Guid Id { get; set; }

    public BookingStatus Status { get; set; } = BookingStatus.Pending;

    public DateTime ScheduledAt { get; set; }

    public decimal TotalPrice { get; set; }

    public DateTime? PaidAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public DateTime? CancelledAt { get; set; }

    public Guid ServiceId { get; set; }

    public string? ServiceTitle { get; set; }

    public string? ServiceImageUrl { get; set; }

    public Guid ClientId { get; set; }

    public string? ClientFirstName { get; set; }

    public string? ClientLastName { get; set; }

    public Guid ProviderId { get; set; }

    public string? ProviderFirstName { get; set; }

    public string? ProviderLastName { get; set; }

    public Guid? AvailabilitySlotId { get; set; }
}
