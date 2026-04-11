using System.ComponentModel.DataAnnotations;

namespace App.DTO.v1.Identity;

public class LogoutInfoDto
{
    [MaxLength(128)]
    [Required]
    public string RefreshToken { get; set; } = default!;
}