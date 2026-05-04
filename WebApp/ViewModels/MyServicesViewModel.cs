using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApp.ViewModels;

public class MyServicesViewModel
{
    // CREATE / EDIT
    public Guid Id { get; set; }
    public string Title { get; set; } = default!;
    public string Description { get; set; } = default!;
    public decimal Price { get; set; }
    public Guid CurrencyId { get; set; }
    public Guid ProviderId { get; set; }
    public List<SelectListItem> Currencies { get; set; } = new();

    public Guid CountryId { get; set; }
    public List<SelectListItem> Countries { get; set; } = new();

    public Guid? CityId { get; set; }
    public List<SelectListItem> Cities { get; set; } = new();

    public string? AddressLine { get; set; }
    public int DurationMinutes { get; set; }
    public bool IsActive { get; set; }

    public Guid CategoryId { get; set; }
    public List<SelectListItem> Categories { get; set; } = new();

    public string? ImageUrl { get; set; }
    public string? Tags { get; set; }
}

public class MyServiceItemViewModel
{
    // INDEX (список)
    public Guid Id { get; set; }
    public string Title { get; set; } = default!;
    public string Category { get; set; } = default!;
    public decimal Price { get; set; }
    public int DurationMinutes { get; set; }
    public string? City { get; set; }
    public string Country { get; set; } = default!;
    public bool IsActive { get; set; }
}

public class MyServicesIndexViewModel
{
    public List<MyServiceItemViewModel> Services { get; set; } = new();
}

public class MyServiceDetailsViewModel
{
    public Guid Id { get; set; }

    public string Title { get; set; } = default!;
    public string Description { get; set; } = default!;
    public decimal Price { get; set; }
    public int DurationMinutes { get; set; }

    public string? Category { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; }

    public bool IsActive { get; set; }
}

public class MyServiceDeleteViewModel
{
    public Guid Id { get; set; }

    public string Title { get; set; } = default!;
    public string Description { get; set; } = default!;
    public decimal Price { get; set; }
    public int DurationMinutes { get; set; }

    public string? Category { get; set; }
    public bool IsActive { get; set; }
}