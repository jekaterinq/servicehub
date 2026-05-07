namespace App.Application.DTOs.v1.Identity;

// ReSharper disable once InconsistentNaming
public class JWTResponse
{
    // ReSharper disable once InconsistentNaming
    public string JWT { get; set; } = default!;
    public string RefreshToken { get; set; } = default!;
}