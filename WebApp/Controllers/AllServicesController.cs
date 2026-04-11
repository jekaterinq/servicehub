using System.Linq;
using System.Threading.Tasks;
using App.BLL.Services;
using App.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;

namespace WebApp.Controllers;

[ApiExplorerSettings(IgnoreApi = true)]
[Route("Services")]
public class AllServicesController : Controller
{
    private readonly ServiceService _serviceService;
    private readonly TagService _tagService;
    private readonly UserManager<App.Domain.Identity.AppUser> _userManager;

    public AllServicesController(ServiceService serviceService, TagService tagService, UserManager<App.Domain.Identity.AppUser> userManager)
    {
        _serviceService = serviceService;
        _tagService = tagService;
        _userManager = userManager;
    }

    // GET: /Services or /Services/Index - All services page with pagination and filters
    [Route("Index")]
    public async Task<IActionResult> Index(
        int page = 1, 
        int pageSize = 30,
        string? search = null,
        Guid? categoryId = null,
        string? category = null, // Category slug from home page
        string? providerName = null,
        decimal? minPrice = null,
        decimal? maxPrice = null,
        int? minDuration = null,
        int? maxDuration = null,
        string? tag = null)
    {
        var (services, totalServices, totalPages) = await _serviceService.GetServicesAsync(
            page, pageSize, search, categoryId, providerName, minPrice, maxPrice, tag);

        var categories = await _serviceService.GetCategoriesAsync();
        var allTags = await _tagService.GetAllTagsAsync();

        // Adjust page if out of bounds
        if (page > totalPages && totalPages > 0) page = totalPages;

        // Set ViewData for pagination and filters
        ViewData["CurrentPage"] = page;
        ViewData["PageSize"] = pageSize;
        ViewData["TotalPages"] = totalPages;
        ViewData["TotalServices"] = totalServices;
        
        // Preserve filter values
        ViewData["Search"] = search;
        ViewData["CategoryId"] = categoryId;
        ViewData["CategorySlug"] = category;
        ViewData["ProviderName"] = providerName;
        ViewData["MinPrice"] = minPrice;
        ViewData["MaxPrice"] = maxPrice;
        ViewData["MinDuration"] = minDuration;
        ViewData["MaxDuration"] = maxDuration;
        ViewData["Tag"] = tag;
        
        // Pass categories and tags to view
        ViewData["Categories"] = categories;
        ViewData["Tags"] = allTags;

        return View(services);
    }

    // GET: /Services/Details/5
    [Route("Details/{id}")]
    public async Task<IActionResult> Details(Guid? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var service = await _serviceService.GetServiceDetailsAsync(id.Value);

        if (service == null)
        {
            return NotFound();
        }

        // Check if current user is the provider of this service
        var currentUser = await _userManager.GetUserAsync(User);
        var isProvider = currentUser != null && service.ProviderId == currentUser.Id;
        ViewData["IsServiceProvider"] = isProvider;

        return View(service);
    }
}
