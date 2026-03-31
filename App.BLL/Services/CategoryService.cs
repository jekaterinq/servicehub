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
        var categories = await _uow.Categories.GetAllAsync(
            c => c.Services!
        );
        
        return categories.Where(c => c.IsActive).OrderBy(c => c.Name.ToString());
    }

    public async Task<IEnumerable<Category>> GetActiveCategoriesAsync()
    {
        var categories = await _uow.Categories.FindAsync(c => c.IsActive);
        return categories.OrderBy(c => c.Name.ToString());
    }
}