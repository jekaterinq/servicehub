using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using App.Domain.Common;
using App.Domain.Enums;
using App.Domain.Identity;

namespace App.Domain.Entities;

public class Report : BaseEntity
{
    /// <summary>
    /// Type of entity being reported
    /// </summary>
    public ReportTargetType TargetType { get; set; }

    /// <summary>
    /// ID of the reported entity (Booking, Service, or Profile)
    /// </summary>
    public Guid TargetId { get; set; }

    public Guid? ReportReasonId { get; set; }
    public ReportReason? ReportReason { get; set; }

    public string Title { get; set; } = default!;
    public string Description { get; set; } = default!;

    public ReportStatus Status { get; set; } = ReportStatus.Pending;

    // User who created the report
    public Guid ReporterId { get; set; }
    public AppUser? Reporter { get; set; }

    [MaxLength(700)]
    public string? AdminResponse { get; set; }

    /// <summary>
    /// Non-persisted property for resolved target entity display
    /// </summary>
    [NotMapped]
    public object? TargetEntity { get; set; }
}
