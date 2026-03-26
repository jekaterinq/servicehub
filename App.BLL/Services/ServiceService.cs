using System.Linq;
using System.Threading.Tasks;
using App.DAL.EF;
using App.Domain;
using Microsoft.EntityFrameworkCore;

namespace App.BLL.Services;

public class ServiceService
{
    private readonly AppDbContext _context;

    public ServiceService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<(IEnumerable<Service> Services, int TotalCount, int TotalPages)> GetServicesAsync(
        int page = 1,
        int pageSize = 30,
        string? search = null,
        Guid? categoryId = null,
        string? category = null,
        string? providerName = null,
        decimal? minPrice = null,
        decimal? maxPrice = null,
        int? minDuration = null,
        int? maxDuration = null)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 30;
        if (pageSize > 30) pageSize = 30;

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

        // Apply search filter
        if (!string.IsNullOrWhiteSpace(search))
        {
            servicesQuery = servicesQuery.Where(s => s.Title.Contains(search) || s.Description.Contains(search));
        }

        // Apply category filter
        if (categoryId.HasValue)
        {
            servicesQuery = servicesQuery.Where(s => s.CategoryId == categoryId.Value);
        }

        // Apply provider name filter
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

        // Apply duration range filter
        if (minDuration.HasValue)
        {
            servicesQuery = servicesQuery.Where(s => s.DurationMinutes >= minDuration.Value);
        }
        if (maxDuration.HasValue)
        {
            servicesQuery = servicesQuery.Where(s => s.DurationMinutes <= maxDuration.Value);
        }

        // Get total count
        var totalServices = await servicesQuery.CountAsync();

        // Calculate pagination
        var totalPages = (int)Math.Ceiling(totalServices / (double)pageSize);
        if (page > totalPages && totalPages > 0) page = totalPages;

        // Get paginated services
        var services = await servicesQuery
            .OrderBy(s => s.Title)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (services, totalServices, totalPages);
    }

    public async Task<IEnumerable<Category>> GetCategoriesAsync()
    {
        return await _context.Categories
            .Where(c => c.IsActive)
            .OrderBy(c => c.Name)
            .ToListAsync();
    }

    public async Task<Service?> GetServiceDetailsAsync(Guid id)
    {
        return await _context.Services
            .Include(s => s.Category)
            .Include(s => s.Provider!)
                .ThenInclude(u => u.Profile)
            .Include(s => s.Reviews)
                .ThenInclude(r => r.Client)
            .FirstOrDefaultAsync(s => s.Id == id);
    }
}