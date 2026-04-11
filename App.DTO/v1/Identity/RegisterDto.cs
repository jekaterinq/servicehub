using System.ComponentModel.DataAnnotations;

namespace App.DTO.v1.Identity;

public class RegisterDto
{
    [MaxLength(100)]
    [Required]
    public string FirstName { get; set; } = default!;
    
    [MaxLength(100)]
    [Required]
    public string LastName { get; set; } = default!;
    
    [MaxLength(256)]
    [Required]
    public string Username { get; set; } = default!;
        
    [MaxLength(256)]
    [EmailAddress]
    [Required]
    public string Email { get; set; } = default!;
        
    [MinLength(6)]
    [MaxLength(100)]
    [Required]
    public string Password { get; set; } = default!;
}
