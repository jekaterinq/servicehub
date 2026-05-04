using System.Linq;
using App.BLL.Services;
using App.Domain.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using WebApp.ViewModels;

namespace WebApp.Controllers;

[ApiExplorerSettings(IgnoreApi = true)]
[Route("Services")]
public class AllServicesController : Controller
{
    private readonly ServiceService _serviceService;
    private readonly TagService _tagService;
    private readonly UserManager<AppUser> _userManager;

    public AllServicesController(
        ServiceService serviceService,
        TagService tagService,
        UserManager<AppUser> userManager)
    {
        _serviceService = serviceService;
        _tagService = tagService;
        _userManager = userManager;
    }

    // =========================
    // INDEX
    // =========================
    [Route("Index")]
    public async Task<IActionResult> Index(
        int page = 1,
        int pageSize = 30,
        string? search = null,
        Guid? categoryId = null,
        string? category = null,
        string? providerName = null,
        decimal? minPrice = null,
        decimal? maxPrice = null,
        int? minDuration = null,
        int? maxDuration = null,
        string? tag = null)
    {
        var (services, totalServices, totalPages) =
            await _serviceService.GetServicesAsync(
                page, pageSize, search, categoryId, providerName, minPrice, maxPrice, tag);

        var categories = await _serviceService.GetCategoriesAsync();
        var allTags = await _tagService.GetAllTagsAsync();

        var vm = new ServiceListViewModel
        {
            Services = services.Select(s => new ServiceListItemViewModel
            {
                Id = s.Id,
                Title = s.Title,
                Category = s.Category?.Name,
                Price = s.Price,
                DurationMinutes = s.DurationMinutes,
                ProviderName = s.Provider?.Profile != null
                    ? $"{s.Provider.Profile.FirstName} {s.Provider.Profile.LastName}"
                    : null
            }).ToList(),

            CurrentPage = page,
            PageSize = pageSize,
            TotalPages = totalPages,
            TotalServices = totalServices,

            Search = search,
            CategoryId = categoryId,
            CategorySlug = category,
            ProviderName = providerName,
            MinPrice = minPrice,
            MaxPrice = maxPrice,
            MinDuration = minDuration,
            MaxDuration = maxDuration,
            Tag = tag,

            Categories = categories.Select(c => new ServiceCategoryViewModel
            {
                Id = c.Id,
                Name = c.Name
            }).ToList(),

            Tags = allTags.Select(t => new TagViewModel
            {
                Id = t.Id,
                Title = t.Title
            }).ToList()
        };

        return View(vm);
    }

    // =========================
    // DETAILS
    // =========================
    [Route("Details/{id}")]
    public async Task<IActionResult> Details(Guid id)
    {
        var service = await _serviceService.GetServiceDetailsAsync(id);

        if (service == null)
            return NotFound();

        var currentUser = await _userManager.GetUserAsync(User);

        var vm = new ServiceDetailsViewModel
        {
            Id = service.Id,
            Title = service.Title,
            Description = service.Description,
            Price = service.Price,
            DurationMinutes = service.DurationMinutes,
            Category = service.Category?.Name,

            ProviderName = service.Provider?.Profile != null
                ? $"{service.Provider.Profile.FirstName} {service.Provider.Profile.LastName}"
                : null,

            ProviderDescription = service.Provider?.Profile?.Description,

            IsServiceProvider = currentUser != null && service.ProviderId == currentUser.Id,

            Reviews = service.Reviews?.Select(r => new ServiceReviewViewModel
            {
                UserName = r.Client?.UserName ?? "User",
                Rating = r.Rating,
                Comment = r.Comment,
                CreatedAt = r.CreatedAt
            }).ToList() ?? new()
        };

        return View(vm);
    }
}