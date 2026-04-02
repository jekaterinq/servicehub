namespace App.Domain.Enums;

/// <summary>
/// Type of entity being reported
/// </summary>
public enum ReportTargetType
{
    /// <summary>
    /// A booking is being reported
    /// </summary>
    Booking = 0,

    /// <summary>
    /// A service is being reported
    /// </summary>
    Service = 1,

    /// <summary>
    /// A user profile is being reported
    /// </summary>
    Profile = 2
}
