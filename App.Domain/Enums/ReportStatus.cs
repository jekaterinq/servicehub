namespace App.Domain.Enums;

/// <summary>
/// Status of a report in the system
/// </summary>
public enum ReportStatus
{
    /// <summary>
    /// Report has been created but not yet reviewed
    /// </summary>
    Pending = 0,

    /// <summary>
    /// Report has been reviewed and is being processed
    /// </summary>
    InProgress = 1,

    /// <summary>
    /// Report has been resolved
    /// </summary>
    Resolved = 2,

    /// <summary>
    /// Report has been rejected
    /// </summary>
    Rejected = 3
}