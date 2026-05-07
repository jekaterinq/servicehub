using System.ComponentModel.DataAnnotations;

namespace App.Application.DTOs.v1.Identity;

public class LogoutInfoDto
{
    [MaxLength(128)]
    [Required]
    public string RefreshToken { get; set; } = default!;
}