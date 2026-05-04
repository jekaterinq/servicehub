using App.Domain.Enums;

namespace WebApp.ViewModels;

public class ScheduleViewModel
{
    public List<BookingScheduleItemViewModel> Upcoming { get; set; } = new();
    public List<BookingScheduleItemViewModel> Past { get; set; } = new();

    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}

public class BookingScheduleItemViewModel
{
    public Guid Id { get; set; }

    public DateTime ScheduledAt { get; set; }
    public int DurationMinutes { get; set; }

    public string ServiceTitle { get; set; } = default!;
    public string? ClientName { get; set; }

    public decimal Price { get; set; }

    public BookingStatus Status { get; set; }
}