namespace App.Application.DTOs.v1.Bookings;

public class CreateBookingDto
{
    public Guid ServiceId { get; set; }
    public Guid SlotId { get; set; }
    public string? Note { get; set; }
}