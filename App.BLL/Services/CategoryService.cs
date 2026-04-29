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

    public async Task<IEnumerable<Category>> GetAllAsync()
    {
        return await _uow.Categories.GetAllAsync();
    }

    public async Task<Category?> GetByIdAsync(Guid id)
    {
        return await _uow.Categories.GetByIdAsync(id);
    }

    public async Task AddAsync(Category category)
    {
        await _uow.Categories.AddAsync(category);
        await _uow.SaveChangesAsync();
    }

    public async Task UpdateAsync(Category category)
    {
        _uow.Categories.Update(category);
        await _uow.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var category = await _uow.Categories.GetByIdAsync(id);
        if (category != null)
        {
            _uow.Categories.Remove(category);
            await _uow.SaveChangesAsync();
        }
    }
}