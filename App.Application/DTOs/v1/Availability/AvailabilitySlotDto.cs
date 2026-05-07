namespace App.Application.DTOs.v1.Availability;

public class AvailabilitySlotDto
{
    public Guid Id { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public bool IsAvailable { get; set; }
    public Guid ServiceId { get; set; }
    public string ServiceTitle { get; set; } = default!;
    public string? ProviderName { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class AvailabilityListDto
{
    public List<AvailabilitySlotDto> Slots { get; set; } = new();
}

public class CreateAvailabilityDto
{
    public Guid ServiceId { get; set; }
    public DateTime StartTime { get; set; }
    public string? Notes { get; set; }
}