namespace WebApp.ViewModels;

public class AvailabilityViewModel
{
    public List<ServiceItemViewModel> Services { get; set; } = new();
    public List<AvailabilitySlotViewModel> Slots { get; set; } = new();

    // форма создания
    public Guid? SelectedServiceId { get; set; }
    public DateTime? StartTime { get; set; }
    public string? Notes { get; set; }
}

public class ServiceItemViewModel
{
    public Guid Id { get; set; }
    public string Title { get; set; } = default!;
    public int DurationMinutes { get; set; }
}

public class AvailabilitySlotViewModel
{
    public Guid Id { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public bool IsAvailable { get; set; }
}