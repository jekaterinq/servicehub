namespace App.Application.DTOs.v1.Services;

public class ServiceDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = default!;
    public string Description { get; set; } = default!;
    public decimal Price { get; set; }
    public string CurrencyCode { get; set; } = default!;
    public string CountryName { get; set; } = default!;
    public string? CityName { get; set; }
    public string? AddressLine { get; set; }
    public int DurationMinutes { get; set; }
    public bool IsActive { get; set; }
    public string? ImageUrl { get; set; }
    public Guid ProviderId { get; set; }
    public string ProviderUserName { get; set; } = default!;
    public string ProviderFirstName { get; set; } = default!;
    public string ProviderLastName { get; set; } = default!;
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; } = default!;
    public List<string> Tags { get; set; } = new();
    public DateTime CreatedAt { get; set; }
}

public class ServiceListDto
{
    public List<ServiceDto> Services { get; set; } = new();
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}