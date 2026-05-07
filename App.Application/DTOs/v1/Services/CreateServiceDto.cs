namespace App.Application.DTOs.v1.Services;

public class CreateServiceDto
{
    public string Title { get; set; } = default!;
    public string Description { get; set; } = default!;
    public decimal Price { get; set; }
    public Guid CurrencyId { get; set; }
    public Guid CountryId { get; set; }
    public Guid? CityId { get; set; }
    public string? AddressLine { get; set; }
    public int DurationMinutes { get; set; }
    public Guid CategoryId { get; set; }
    public string? ImageUrl { get; set; }
    public string? Tags { get; set; }
}

public class UpdateServiceDto
{
    public string Title { get; set; } = default!;
    public string Description { get; set; } = default!;
    public decimal Price { get; set; }
    public Guid CurrencyId { get; set; }
    public Guid CountryId { get; set; }
    public Guid? CityId { get; set; }
    public string? AddressLine { get; set; }
    public int DurationMinutes { get; set; }
    public Guid CategoryId { get; set; }
    public bool IsActive { get; set; }
    public string? ImageUrl { get; set; }
    public string? Tags { get; set; }
}