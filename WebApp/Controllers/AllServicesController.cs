using System.Linq;
using System.Threading.Tasks;
using App.DAL.EF;
using App.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace WebApp.Controllers;

[Route("Services")]
public class AllServicesController : Controller
{
    private readonly AppDbContext _context;
    private readonly UserManager<App.Domain.Identity.AppUser> _userManager;

    public AllServicesController(AppDbContext context, UserManager<App.Domain.Identity.AppUser> userManager)
    {
        _context = context;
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
        int? maxDuration = null)
    {
        // Validate pagination parameters
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 30;
        if (pageSize > 30) pageSize = 30; // Max 30 per page as requested

        // If category slug is provided, look up the category ID
        if (!categoryId.HasValue && !string.IsNullOrWhiteSpace(category))
        {
            var cat = await _context.Categories
                .FirstOrDefaultAsync(c => c.Slug == category && c.IsActive);
            if (cat != null)
            {
                categoryId = cat.Id;
            }
        }

        // Base query
        var servicesQuery = _context.Services
            .Include(s => s.Category)
            .Include(s => s.Provider!)
                .ThenInclude(u => u.Profile)
            .Where(s => s.IsActive)
            .AsQueryable();

        // Apply search filter (title contains search term)
        if (!string.IsNullOrWhiteSpace(search))
        {
            servicesQuery = servicesQuery.Where(s => s.Title.Contains(search) || s.Description.Contains(search));
        }

        // Apply category filter
        if (categoryId.HasValue)
        {
            servicesQuery = servicesQuery.Where(s => s.CategoryId == categoryId.Value);
        }

        // Apply provider name filter (search in Profile FirstName and LastName)
        if (!string.IsNullOrWhiteSpace(providerName))
        {
            servicesQuery = servicesQuery.Where(s => 
                s.Provider!.Profile != null && 
                (s.Provider.Profile.FirstName.Contains(providerName) || 
                 s.Provider.Profile.LastName.Contains(providerName)));
        }

        // Apply price range filter
        if (minPrice.HasValue)
        {
            servicesQuery = servicesQuery.Where(s => s.Price >= minPrice.Value);
        }
        if (maxPrice.HasValue)
        {
            servicesQuery = servicesQuery.Where(s => s.Price <= maxPrice.Value);
        }

        // Apply duration range filter (in minutes)
        if (minDuration.HasValue)
        {
            servicesQuery = servicesQuery.Where(s => s.DurationMinutes >= minDuration.Value);
        }
        if (maxDuration.HasValue)
        {
            servicesQuery = servicesQuery.Where(s => s.DurationMinutes <= maxDuration.Value);
        }

        // Get total count for pagination
        var totalServices = await servicesQuery.CountAsync();

        // Calculate pagination values
        var totalPages = (int)System.Math.Ceiling(totalServices / (double)pageSize);
        if (page > totalPages && totalPages > 0) page = totalPages;

        // Get paginated services with related data
        var services = await servicesQuery
            .OrderBy(s => s.Title)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        // Get all categories for filter dropdown
        var categories = await _context.Categories
            .Where(c => c.IsActive)
            .OrderBy(c => c.Name)
            .ToListAsync();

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
        
        // Pass categories to view
        ViewData["Categories"] = categories;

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

        var service = await _context.Services
            .Include(s => s.Category)
            .Include(s => s.Provider!)
                .ThenInclude(u => u.Profile)
            .Include(s => s.Reviews)
                .ThenInclude(r => r.Client)
            .FirstOrDefaultAsync(s => s.Id == id);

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
