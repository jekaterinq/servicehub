using App.Domain.Enums;

namespace App.Domain;

public class Report : BaseEntity
{
    public Guid BookingId { get; set; }
    public Booking? Booking { get; set; }

    public Guid? ReportReasonId { get; set; }
    public ReportReason? ReportReason { get; set; }

    public string Title { get; set; } = default!;
    public string Description { get; set; } = default!;

    public ReportStatus Status { get; set; } = ReportStatus.Pending;

    // User who created the report
    public Guid ReporterId { get; set; }
}
