namespace App.Application.DTOs.v1.Identity;

public class RefreshTokenModelDto
{
    public string Jwt { get; set; } = default!;
    public string RefreshToken { get; set; } = default!;
}