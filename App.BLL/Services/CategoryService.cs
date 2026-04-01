using App.Domain;
using Contracts.DAL;

namespace App.BLL.Services;

public class CategoryService
{
    private readonly IUnitOfWork _uow;

    public CategoryService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<IEnumerable<Category>> GetCategoriesWithServicesAsync()
    {
        // Use GetAllAsync to get all categories, then manually include Services
        var categories = await _uow.Categories.GetAllAsync();
        var list = categories.ToList();
        
        // Force load Services for each category
        foreach (var category in list)
        {
            _ = category.Services;
        }
        
        // Filter in memory for active categories and order
        return list
            .Where(c => c.IsActive)
            .OrderBy(c => c.Name.ToString())
            .ToList();
    }

    public async Task<IEnumerable<Category>> GetActiveCategoriesAsync()
    {
        var categories = await _uow.Categories.FindAsync(c => c.IsActive);
        return categories.OrderBy(c => c.Name.ToString());
    }
}