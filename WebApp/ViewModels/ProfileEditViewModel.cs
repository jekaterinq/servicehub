using System.ComponentModel.DataAnnotations;

namespace WebApp.ViewModels;

public class ProfileEditViewModel
{
    public Guid Id { get; set; }
    
    public Guid AppUserId { get; set; }
    
    [Required]
    [MaxLength(100)]
    [Display(Name = "Username")]
    public string Username { get; set; } = default!;
    
    [Required]
    [MaxLength(100)]
    [Display(Name = "First Name")]
    public string FirstName { get; set; } = default!;
    
    [Required]
    [MaxLength(100)]
    [Display(Name = "Last Name")]
    public string LastName { get; set; } = default!;
    
    [MaxLength(400)]
    [Display(Name = "Description")]
    public string? Description { get; set; }
}
