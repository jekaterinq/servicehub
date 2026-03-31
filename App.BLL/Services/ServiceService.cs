using App.Domain;
using Contracts.DAL;
using Microsoft.EntityFrameworkCore;

namespace App.BLL.Services;

public class ServiceService
{
    private readonly IUnitOfWork _uow;

    public ServiceService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<(IEnumerable<Service> Services, int TotalCount, int TotalPages)> GetServicesAsync(
        int page = 1,
        int pageSize = 30,
        string? search = null,
        Guid? categoryId = null,
        string? providerName = null,
        decimal? minPrice = null,
        decimal? maxPrice = null)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 30;
        if (pageSize > 30) pageSize = 30;

        var query = _uow.Services.Query(
            s => s.Category!,
            s => s.Provider!,
            s => s.Provider!.Profile!,
            s => s.ServiceTags!
        );

        query = query.Where(s => s.IsActive);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.ToLower();
            query = query.Where(x =>
                x.Title!.ToLower().Contains(s) ||
                x.Description!.ToLower().Contains(s));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(x => x.CategoryId == categoryId.Value);
        }

        if (!string.IsNullOrWhiteSpace(providerName))
        {
            var s = providerName.ToLower();
            query = query.Where(x =>
                x.Provider!.UserName!.ToLower().Contains(s) ||
                (x.Provider.Profile!.FirstName!.ToLower().Contains(s) ||
                 x.Provider.Profile.LastName!.ToLower().Contains(s)));
        }

        if (minPrice.HasValue)
            query = query.Where(x => x.Price >= minPrice.Value);

        if (maxPrice.HasValue)
            query = query.Where(x => x.Price <= maxPrice.Value);

        var total = await query.CountAsync();

        var services = await query
            .OrderBy(x => x.Title)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var totalPages = (int)Math.Ceiling(total / (double)pageSize);

        return (services, total, totalPages);
    }

    public async Task<Service?> GetServiceDetailsAsync(Guid id)
    {
        return await _uow.Services.FirstOrDefaultAsync(
            s => s.Id == id,
            s => s.Category!,
            s => s.Provider!,
            s => s.Provider!.Profile!,
            s => s.Reviews!,
            s => s.ServiceTags!
        );
    }

    public async Task<IEnumerable<Category>> GetCategoriesAsync()
    {
        return await _uow.Categories.FindAsync(c => c.IsActive);
    }
}