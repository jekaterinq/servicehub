namespace App.Domain;

public class City : BaseEntity
{
    public Guid CountryId { get; set; }
    public Country Country { get; set; } = default!;
    
    public string Name { get; set; } = default!;
}