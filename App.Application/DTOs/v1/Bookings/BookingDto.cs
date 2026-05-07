namespace App.Application.DTOs.v1.Bookings;

public class BookingDto
{
    public Guid Id { get; set; }
    public string Status { get; set; } = default!;
    public DateTime ScheduledAt { get; set; }
    public decimal TotalPrice { get; set; }
    public string CurrencyCode { get; set; } = default!;
    public DateTime? PaidAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime? CancelledAt { get; set; }
    public string? Note { get; set; } = default!;
    
    public Guid ServiceId { get; set; }
    public string ServiceTitle { get; set; } = default!;
    public string? ServiceImageUrl { get; set; }
    
    public Guid ClientId { get; set; }
    public string ClientFirstName { get; set; } = default!;
    public string ClientLastName { get; set; } = default!;
    
    public Guid ProviderId { get; set; }
    public string ProviderFirstName { get; set; } = default!;
    public string ProviderLastName { get; set; } = default!;
    
    public Guid? AvailabilitySlotId { get; set; }
    public DateTime? SlotStartTime { get; set; }
    
    public DateTime CreatedAt { get; set; }
}

public class BookingListDto
{
    public List<BookingDto> Bookings { get; set; } = new();
    public int TotalCount { get; set; }
}