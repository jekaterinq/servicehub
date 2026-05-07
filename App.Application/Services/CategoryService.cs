using App.Application.Interfaces;
using App.Domain;
using App.Domain.Entities;

namespace App.Application.Services;

public class CategoryService
{
    private readonly IUnitOfWork _uow;

    public CategoryService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<IEnumerable<Category>> GetCategoriesWithServicesAsync()
    {
        var categories = await _uow.Categories.GetAllAsync();
        var list = categories.ToList();
        
        foreach (var category in list)
        {
            _ = category.Services;
        }
        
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