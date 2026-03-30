using System.ComponentModel.DataAnnotations;

namespace App.Domain;

public class AvailabilitySlot : BaseEntity
{
    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    public bool IsAvailable { get; set; } = true;

    public Guid ServiceId { get; set; }

    public Service? Service { get; set; }

    public Guid ProviderId { get; set; }

    public Identity.AppUser? Provider { get; set; }

    [MaxLength(200)]
    public string? Notes { get; set; } = default!;

    public ICollection<Booking> Bookings { get; set; } = default!;
}
