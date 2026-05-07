using System.ComponentModel.DataAnnotations;

namespace App.Application.DTOs.v1.Identity;

public class LoginDto
{
    [MaxLength(256)]
    [EmailAddress]
    [Required]
    public string Email { get; set; } = default!;

    [MinLength(6)]
    [MaxLength(100)]
    [Required]
    public string Password { get; set; } = default!;

}