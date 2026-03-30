using System.ComponentModel.DataAnnotations;

namespace App.DTO.v1;

public class ProfileDto
{
    public Guid Id { get; set; }

    public Guid AppUserId { get; set; }

    [MaxLength(100)]
    public string FirstName { get; set; } = default!;

    [MaxLength(100)]
    public string LastName { get; set; } = default!;

    [MaxLength(400)]
    public string? Description { get; set; }

    public string? Email { get; set; }

    public int ServicesCount { get; set; }

    public int BookingsCount { get; set; }

    public int ReviewsCount { get; set; }
}
