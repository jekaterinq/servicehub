namespace App.Domain;

public class Location : BaseEntity
{
    public Guid CountryId { get; set; }
    public Country Country { get; set; } = default!;
    
    public Guid? CityId { get; set; }
    public City? City { get; set; }
    
    public string? AddressLine { get; set; }
}