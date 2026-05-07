using App.Application.Interfaces;
using App.Domain;
using App.Domain.Entities;
using App.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace App.Application.Services;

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
        decimal? maxPrice = null,
        string? tag = null)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 30;
        if (pageSize > 30) pageSize = 30;

        IQueryable<Service> query = _uow.Services.Query()
            .Include(s => s.Category)
            .Include(s => s.Provider)
            .ThenInclude(p => p!.Profile)
            .Include(s => s.ServiceTags)
            .ThenInclude(st => st.Tag);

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

        if (!string.IsNullOrWhiteSpace(tag))
        {
            var t = tag.ToLower();
            query = query.Where(x =>
                x.ServiceTags!.Any(st => st.Tag!.Title!.ToLower().Contains(t)));
        }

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
        return await _uow.Services.Query()
            .Include(s => s.Category)
            .Include(s => s.Provider)
            .ThenInclude(p => p!.Profile)
            .Include(s => s.Reviews)
            .ThenInclude(r => r.Client)
            .ThenInclude(c => c!.Profile)
            .Include(s => s.ServiceTags)
            .ThenInclude(st => st.Tag)
            .AsQueryable()
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<IEnumerable<Category>> GetCategoriesAsync()
    {
        return await _uow.Categories.FindAsync(c => c.IsActive);
    }

    public async Task<IEnumerable<AvailabilitySlot>> GetServiceAvailabilitySlotsAsync(
        Guid serviceId,
        DateTime? startDate = null,
        DateTime? endDate = null)
    {
        var query = _uow.AvailabilitySlots.Query()
            .Include(s => s.Service)
            .ThenInclude(svc => svc!.Provider)
            .ThenInclude(p => p!.Profile)
            .Where(s => s.ServiceId == serviceId);

        if (startDate.HasValue)
            query = query.Where(s => s.StartTime >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(s => s.StartTime <= endDate.Value);

        return await query
            .OrderBy(s => s.StartTime)
            .ToListAsync();
    }
    
    public async Task<IEnumerable<Service>> GetAllServicesWithDetailsAsync()
    {
        return await _uow.Services.Query()
            .Include(s => s.Category)
            .Include(s => s.Provider)
            .ThenInclude(p => p!.Profile)
            .Include(s => s.Reviews)
            .ThenInclude(r => r.Client)
            .ThenInclude(c => c!.Profile)
            .Include(s => s.ServiceTags)
            .ThenInclude(st => st.Tag)
            .AsQueryable()
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();
    }
    
    public async Task<Service?> GetServiceWithDetailsAsync(Guid id)
    {
        return await _uow.Services.Query()
            .Include(s => s.Category)
            .Include(s => s.Provider)
            .ThenInclude(p => p!.Profile)
            .Include(s => s.Reviews)
            .ThenInclude(r => r.Client)
            .ThenInclude(c => c!.Profile)
            .Include(s => s.ServiceTags)
            .ThenInclude(st => st.Tag)
            .FirstOrDefaultAsync(s => s.Id == id);
    }
    
    public async Task<bool> AdminDeleteServiceAsync(Guid serviceId)
    {
        var service = await _uow.Services.GetByIdAsync(serviceId);
        if (service == null) return false;

        var relatedBookings = await _uow.Bookings.FindAsync(b => b.ServiceId == serviceId);
        foreach (var booking in relatedBookings)
        {
            if (booking.Status != BookingStatus.CancelledByClient &&
                booking.Status != BookingStatus.CancelledByProvider &&
                booking.Status != BookingStatus.Completed)
            {
                booking.Status = BookingStatus.CancelledByProvider;
                booking.CancelledAt = DateTime.UtcNow;
                _uow.Bookings.Update(booking);
            }
        }

        _uow.Services.Remove(service);
        await _uow.SaveChangesAsync();
        return true;
    }
    
    public async Task<bool> AdminToggleActiveAsync(Guid serviceId)
    {
        var service = await _uow.Services.GetByIdAsync(serviceId);
        if (service == null) return false;

        service.IsActive = !service.IsActive;
        _uow.Services.Update(service);
        await _uow.SaveChangesAsync();
        return true;
    }
}