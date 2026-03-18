using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApp.ViewModels;

public class ServiceViewModel
{
    public Guid Id { get; set; }
    
    [Required]
    [MaxLength(100)]
    [Display(Name = "Title")]
    public string Title { get; set; } = default!;
    
    [Required]
    [MaxLength(500)]
    [Display(Name = "Description")]
    public string Description { get; set; } = default!;
    
    [Required]
    [Range(0.01, 99999.99)]
    [Display(Name = "Price")]
    public decimal Price { get; set; }
    
    [Required]
    [Range(1, 1440)]
    [Display(Name = "Duration (minutes)")]
    public int DurationMinutes { get; set; }
    
    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;
    
    [Display(Name = "Image URL")]
    public string ImageUrl { get; set; } = default!;
    
    public Guid ProviderId { get; set; }
    
    [Required]
    [Display(Name = "Category")]
    public Guid CategoryId { get; set; }
    
    public List<SelectListItem> Categories { get; set; } = new();
    
    public string? CategoryName { get; set; }
}
