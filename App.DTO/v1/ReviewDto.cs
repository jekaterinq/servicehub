using System.ComponentModel.DataAnnotations;

namespace App.DTO.v1;

public class ReviewDto
{
    public Guid Id { get; set; }

    public int Rating { get; set; }

    [MaxLength(100)]
    public string? Comment { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? RespondedAt { get; set; }

    public Guid ServiceId { get; set; }

    public string? ServiceTitle { get; set; }

    public Guid? BookingId { get; set; }

    public Guid ClientId { get; set; }

    public string? ClientFirstName { get; set; }

    public string? ClientLastName { get; set; }

    public Guid ProviderId { get; set; }

    public string? ProviderFirstName { get; set; }

    public string? ProviderLastName { get; set; }
}
