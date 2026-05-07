using System.ComponentModel.DataAnnotations;
using App.Domain.Common;
using App.Domain.Identity;

namespace App.Domain.Entities;

public class Review : BaseEntity
{
    public int Rating { get; set; }

    [MaxLength(500)]
    public string? Comment { get; set; }

    public new DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? RespondedAt { get; set; }

    // public string ProviderResponse { get; set; } = default!;

    public Guid ServiceId { get; set; }

    public Service? Service { get; set; }

    public Guid? BookingId { get; set; }

    public Booking? Booking { get; set; }

    public Guid ClientId { get; set; }

    public AppUser? Client { get; set; }

    public Guid ProviderId { get; set; }

    public AppUser? Provider { get; set; }
}
