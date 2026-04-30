using App.Domain.Enums;

namespace WebApp.ViewModels;

// ---------- INDEX ----------
public class ReportsIndexViewModel
{
    public List<ReportItemViewModel> Reports { get; set; } = new();
}

// ---------- DETAILS ----------
public class ReportDetailsViewModel
{
    public Guid Id { get; set; }
    public string Title { get; set; } = default!;
    public string? Category { get; set; }
    public ReportStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? Description { get; set; }
    public string? AdminResponse { get; set; }
}

// ---------- CREATE ----------
public class ReportCreateViewModel
{
    public Guid TargetId { get; set; }

    public string? TargetTitle { get; set; }
    public string? ProviderName { get; set; }
    public DateTime? ScheduledAt { get; set; }

    public List<ReportReasonItemViewModel> Reasons { get; set; } = new();

    public Guid? ReportReasonId { get; set; }
    public string CreateTitle { get; set; } = default!;
    public string CreateDescription { get; set; } = default!;
}

// ---------- SHARED ----------
public class ReportItemViewModel
{
    public Guid Id { get; set; }
    public string Title { get; set; } = default!;
    public string? Category { get; set; }
    public ReportStatus Status { get; set; } = default!;
    public DateTime CreatedAt { get; set; }
}

public class ReportReasonItemViewModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
}