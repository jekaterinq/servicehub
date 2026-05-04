using System;
using System.Collections.Generic;

namespace WebApp.ViewModels;

// =========================
// LIST PAGE
// =========================
public class ServiceListViewModel
{
    public List<ServiceListItemViewModel> Services { get; set; } = new();

    public int CurrentPage { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
    public int TotalServices { get; set; }

    // filters
    public string? Search { get; set; }
    public Guid? CategoryId { get; set; }
    public string? CategorySlug { get; set; }
    public string? ProviderName { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public int? MinDuration { get; set; }
    public int? MaxDuration { get; set; }
    public string? Tag { get; set; }

    public List<ServiceCategoryViewModel> Categories { get; set; } = new();
    public List<TagViewModel> Tags { get; set; } = new();
}

public class ServiceListItemViewModel
{
    public Guid Id { get; set; }
    public string Title { get; set; } = default!;
    public string? Category { get; set; }
    public decimal Price { get; set; }
    public int DurationMinutes { get; set; }
    public string? ProviderName { get; set; }
}


// =========================
// DETAILS PAGE
// =========================
public class ServiceDetailsViewModel
{
    public Guid Id { get; set; }

    public string Title { get; set; } = default!;
    public string? Description { get; set; }

    public decimal Price { get; set; }
    public int DurationMinutes { get; set; }

    public string? Category { get; set; }

    public string? ProviderName { get; set; }
    public string? ProviderDescription { get; set; }

    public bool IsServiceProvider { get; set; }

    public List<ServiceReviewViewModel> Reviews { get; set; } = new();
}

public class ServiceReviewViewModel
{
    public string UserName { get; set; } = default!;
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; }
}


// =========================
// CATEGORY
// =========================
public class ServiceCategoryViewModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
}


// =========================
// TAG
// =========================
public class TagViewModel
{
    public Guid Id { get; set; }
    public string Title { get; set; } = default!;
}