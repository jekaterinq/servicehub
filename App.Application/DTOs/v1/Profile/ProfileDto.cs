namespace App.Application.DTOs.v1.Profile;

public class ProfileDto
{
    public Guid Id { get; set; }
    public Guid AppUserId { get; set; }
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public string? Description { get; set; }
    public string Email { get; set; } = default!;
    public string? UserName { get; set; }
    public int ServicesCount { get; set; }
}

public class UpdateProfileDto
{
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public string? Description { get; set; }
}