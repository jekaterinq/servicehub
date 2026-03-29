using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using App.Domain;
using Contracts.DAL;
using Contracts.DAL.Repositories;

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
        var categories = await _uow.Categories.GetAllAsync(c => c.Services!);
        return categories.Where(c => c.IsActive).OrderBy(c => c.Name);
    }

    public async Task<IEnumerable<Category>> GetActiveCategoriesAsync()
    {
        var categories = await _uow.Categories.FindAsync(c => c.IsActive);
        return categories.OrderBy(c => c.Name);
    }
}