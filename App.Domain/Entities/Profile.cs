using System.ComponentModel.DataAnnotations;
using App.Domain.Common;
using App.Domain.Identity;

namespace App.Domain.Entities;

public class Profile : BaseEntity
{
    public Guid AppUserId { get; set; }
    public AppUser AppUser { get; set; } = default!;

    [MaxLength(100)]
    public string FirstName { get; set; } = default!;
    [MaxLength(100)]
    public string LastName { get; set; } = default!;
    
    [MaxLength(400)]
    public string? Description { get; set; }
    
    /// <summary>
    /// Indicates whether the profile is blocked by an admin
    /// </summary>
    public bool IsBlocked { get; set; } = false;
    
    /// <summary>
    /// Reason for blocking, if blocked
    /// </summary>
    [MaxLength(500)]
    public string? BlockReason { get; set; }
    
    public ICollection<Service> Services { get; set; } = default!;
    
    public ICollection<Booking> Bookings { get; set; } = default!;
    
    public ICollection<Review> Reviews { get; set; } = default!;
}
