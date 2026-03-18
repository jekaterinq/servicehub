using System.ComponentModel.DataAnnotations;
using App.Domain.Identity;

namespace App.Domain;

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
    
    public ICollection<Service> Services { get; set; } = default!;
    
    public ICollection<Booking> Bookings { get; set; } = default!;
    
    public ICollection<Review> Reviews { get; set; } = default!;
}