using System.Collections.Generic;
using App.Domain;
using App.Domain.Entities;

namespace WebApp.Areas.Root.ViewModels;

public class ServicesIndexViewModel
{
    public IEnumerable<Service> Services { get; set; } = new List<Service>();
    
    // Filter properties
    public string? SearchString { get; set; }
    public string? ProviderEmail { get; set; }
    public Guid? CategoryId { get; set; }
    public bool? IsActive { get; set; }
    
    // Filter options
    public IEnumerable<Category> Categories { get; set; } = new List<Category>();
}