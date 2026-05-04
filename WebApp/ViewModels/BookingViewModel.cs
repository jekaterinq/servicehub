using System;
using System.Collections.Generic;

namespace WebApp.ViewModels;

public class BookingCreateViewModel
{
    public Guid ServiceId { get; set; }

    public string ServiceTitle { get; set; } = default!;
    public decimal Price { get; set; }
    public int DurationMinutes { get; set; }
    public string? Category { get; set; }

    public string? ProviderName { get; set; }

    public List<DateTime> AvailableDates { get; set; } = new();
    public Dictionary<DateTime, List<BookingSlotViewModel>> SlotsByDate { get; set; } = new();

    public Guid SelectedSlotId { get; set; }
    public string? Note { get; set; }
}

public class BookingSlotViewModel
{
    public Guid Id { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string? Notes { get; set; }
}

public class BookingDetailsViewModel
{
    public Guid Id { get; set; }

    public string ServiceTitle { get; set; } = default!;
    public string? Category { get; set; }

    public decimal Price { get; set; }

    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }

    public string Status { get; set; } = default!;

    public string? ProviderName { get; set; }

    public string? Note { get; set; }
    public string? ProviderNote { get; set; }
}


public class BookingListItemViewModel
{
    public Guid Id { get; set; }

    public string ServiceTitle { get; set; } = default!;
    public string? Category { get; set; }

    public DateTime ScheduledAt { get; set; }

    public decimal Price { get; set; }

    public string Status { get; set; } = default!;

    public string? ProviderName { get; set; }
}

public class BookingListViewModel
{
    public List<BookingListItemViewModel> Upcoming { get; set; } = new();
    public List<BookingListItemViewModel> Past { get; set; } = new();
}