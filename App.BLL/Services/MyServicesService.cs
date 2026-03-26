using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using App.DAL.EF;
using App.Domain;
using Microsoft.EntityFrameworkCore;

namespace App.BLL.Services;

public class MyServicesService
{
    private readonly AppDbContext _context;

    public MyServicesService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Service>> GetUserServicesAsync(Guid userId)
    {
        return await _context.Services
            .Include(s => s.Category)
            .Where(s => s.ProviderId == userId)
            .ToListAsync();
    }

    public async Task<Service?> GetServiceAsync(Guid id, Guid userId)
    {
        return await _context.Services
            .FirstOrDefaultAsync(s => s.Id == id && s.ProviderId == userId);
    }

    public async Task<Service?> GetServiceWithCategoryAsync(Guid id, Guid userId)
    {
        return await _context.Services
            .Include(s => s.Category)
            .FirstOrDefaultAsync(s => s.Id == id && s.ProviderId == userId);
    }

    public async Task<Service> CreateServiceAsync(Service service)
    {
        _context.Services.Add(service);
        await _context.SaveChangesAsync();
        return service;
    }

    public async Task UpdateServiceAsync(Service service)
    {
        _context.Services.Update(service);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteServiceAsync(Guid id, Guid userId)
    {
        var service = await _context.Services
            .FirstOrDefaultAsync(s => s.Id == id && s.ProviderId == userId);

        if (service != null)
        {
            _context.Services.Remove(service);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<Category>> GetCategoriesAsync()
    {
        return await _context.Categories
            .Where(c => c.IsActive)
            .ToListAsync();
    }
}