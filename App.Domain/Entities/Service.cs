using System.ComponentModel.DataAnnotations;
using App.Domain.Common;
using App.Domain.Identity;

namespace App.Domain.Entities;

public class Service : BaseEntity
{
    [MaxLength(100)]
    public string Title { get; set; } = default!;
    
    [MaxLength(500)]
    public string Description { get; set; } = default!;
    
    public decimal Price { get; set; }

    public Guid CurrencyId { get; set; }
    public Currency Currency { get; set; } = default!;
    
    public Guid CountryId { get; set; }
    public Country Country { get; set; } = default!;
    
    public Guid? CityId { get; set; }
    public City? City { get; set; } = default!;
    
    [MaxLength(300)]
    public string? AddressLine { get; set; }
    
    public int DurationMinutes { get; set; }
    
    public bool IsActive { get; set; } = true;
    
    public string? ImageUrl { get; set; }
    
    public Guid ProviderId { get; set; }
    public AppUser? Provider { get; set; }
    
    public Guid CategoryId { get; set; }
    public Category? Category { get; set; }
    
    public ICollection<AvailabilitySlot> AvailabilitySlots { get; set; } = default!;
    
    public ICollection<Booking> Bookings { get; set; } = default!;
    
    public ICollection<Review> Reviews { get; set; } = default!;
    
    public ICollection<ServiceTag> ServiceTags { get; set; } = default!;
}
