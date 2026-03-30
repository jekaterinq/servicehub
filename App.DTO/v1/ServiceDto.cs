using System.ComponentModel.DataAnnotations;

namespace App.DTO.v1;

public class ServiceDto
{
    public Guid Id { get; set; }

    [MaxLength(100)]
    public string Title { get; set; } = default!;

    [MaxLength(500)]
    public string Description { get; set; } = default!;

    public decimal Price { get; set; }

    public int DurationMinutes { get; set; }

    public bool IsActive { get; set; }

    public string ImageUrl { get; set; } = "";

    public Guid ProviderId { get; set; }

    public Guid CategoryId { get; set; }

    public string? CategoryName { get; set; }

    public string? ProviderFirstName { get; set; }

    public string? ProviderLastName { get; set; }
}
