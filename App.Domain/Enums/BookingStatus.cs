namespace App.Domain.Enums;

/// <summary>
/// Status of a booking in the system
/// </summary>
public enum BookingStatus
{
    /// <summary>
    /// Booking has been created but not yet confirmed
    /// </summary>
    Pending = 0,

    /// <summary>
    /// Booking has been confirmed by the service provider
    /// </summary>
    Confirmed = 1,

    /// <summary>
    /// Booking has been cancelled
    /// </summary>
    Cancelled = 2,

    /// <summary>
    /// Service has been completed
    /// </summary>
    Completed = 3,

    /// <summary>
    /// Payment has been processed (simulated)
    /// </summary>
    Paid = 4,

    /// <summary>
    /// Booking was not attended by the client
    /// </summary>
    NoShow = 5
}
