using System.ComponentModel.DataAnnotations;
using App.Domain.Enums;
using App.Domain.Identity;

namespace App.Domain;

public class Booking : BaseEntity
{
    public BookingStatus Status { get; set; } = BookingStatus.Pending;

    public DateTime ScheduledAt { get; set; }

    public decimal TotalPrice { get; set; }

    //public string Currency { get; set; } = "EUR";

    //public string PaymentTransactionId { get; set; } = default!;

    public DateTime? PaidAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public DateTime? CancelledAt { get; set; }

    //public string CancellationReason { get; set; } = default!;

    public Guid ServiceId { get; set; }

    public Service? Service { get; set; }

    public Guid ClientId { get; set; }

    public AppUser? Client { get; set; }

    public Guid ProviderId { get; set; }

    public AppUser? Provider { get; set; }

    public Guid? AvailabilitySlotId { get; set; }

    public AvailabilitySlot? AvailabilitySlot { get; set; }

    [MaxLength(1000)]
    public string Note { get; set; } = string.Empty;

    public ICollection<Review> Reviews { get; set; } = default!;
}
