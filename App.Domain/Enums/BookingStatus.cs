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
    ConfirmedByProvider = 1,
    
    CancelledByClient = 2,

    CancelledByProvider = 3,
    
    /// <summary>
    /// Payment has been processed (simulated)
    /// </summary>
    Paid = 4,
    
    /// <summary>
    /// Service has been completed automatically after payment and after booking ending time
    /// </summary>
    Completed = 5,

    /// <summary>
    /// Booking has been cancelled by the system (e.g., past booking)
    /// </summary>
    CancelledBySystem = 6
    
}
