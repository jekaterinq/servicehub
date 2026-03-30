using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using App.Domain;
using App.BLL.Services;
using Contracts.DAL;
using Contracts.DAL.Repositories;

namespace App.BLL.Services;

public class MyServicesService
{
    private readonly IUnitOfWork _uow;

    public MyServicesService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<IEnumerable<Service>> GetUserServicesAsync(Guid userId)
    {
        var services = await _uow.Services.GetAllAsync(s => s.Category!);
        return services.Where(s => s.ProviderId == userId).ToList();
    }

    public async Task<Service?> GetServiceAsync(Guid id, Guid userId)
    {
        var services = await _uow.Services.GetAllAsync();
        return services.FirstOrDefault(s => s.Id == id && s.ProviderId == userId);
    }

    public async Task<Service?> GetServiceWithCategoryAsync(Guid id, Guid userId)
    {
        var services = await _uow.Services.GetAllAsync(s => s.Category!);
        return services.FirstOrDefault(s => s.Id == id && s.ProviderId == userId);
    }

    public async Task<Service> CreateServiceAsync(Service service, string? tagsText = null, TagService? tagService = null)
    {
        await _uow.Services.AddAsync(service);
        await _uow.SaveChangesAsync();
        
        // Process tags from the Tags field
        if (tagService != null && !string.IsNullOrWhiteSpace(tagsText))
        {
            var serviceTags = await tagService.ProcessTagsAsync(tagsText, service.Id);
            foreach (var st in serviceTags)
            {
                await _uow.ServiceTags.AddAsync(st);
            }
            await _uow.SaveChangesAsync();
        }
        
        return service;
    }

    public async Task UpdateServiceAsync(Service service, string? tagsText = null, TagService? tagService = null)
    {
        _uow.Services.Update(service);
        await _uow.SaveChangesAsync();
        
        // Process tags from the Tags field
        if (tagService != null && !string.IsNullOrWhiteSpace(tagsText))
        {
            // Remove existing tags
            await tagService.RemoveAllTagsFromServiceAsync(service.Id);
            
            // Add new tags
            var serviceTags = await tagService.ProcessTagsAsync(tagsText, service.Id);
            foreach (var st in serviceTags)
            {
                await _uow.ServiceTags.AddAsync(st);
            }
            await _uow.SaveChangesAsync();
        }
    }

    public async Task DeleteServiceAsync(Guid id, Guid userId)
    {
        var service = await GetServiceAsync(id, userId);
        if (service != null)
        {
            _uow.Services.Remove(service);
            await _uow.SaveChangesAsync();
        }
    }

    public async Task<Service?> GetServiceWithSlotsAsync(Guid id, Guid userId)
    {
        var services = await _uow.Services.GetAllAsync(
            s => s.Category!,
            s => s.AvailabilitySlots!);
        return services.FirstOrDefault(s => s.Id == id && s.ProviderId == userId);
    }

    public async Task<IEnumerable<AvailabilitySlot>> GetAvailabilitySlotsAsync(Guid serviceId, DateTime? startDate = null, DateTime? endDate = null)
    {
        var services = await _uow.Services.GetAllAsync(s => s.AvailabilitySlots!);
        var service = services.FirstOrDefault(s => s.Id == serviceId);
        
        if (service == null) return Enumerable.Empty<AvailabilitySlot>();
        
        var slots = service.AvailabilitySlots.AsEnumerable();
        
        if (startDate.HasValue)
            slots = slots.Where(s => s.StartTime >= startDate.Value);
            
        if (endDate.HasValue)
            slots = slots.Where(s => s.StartTime <= endDate.Value);
            
        return slots.OrderBy(s => s.StartTime).ToList();
    }

    public async Task<AvailabilitySlot> CreateAvailabilitySlotAsync(Guid serviceId, AvailabilitySlot slot)
    {
        slot.ServiceId = serviceId;
        await _uow.AvailabilitySlots.AddAsync(slot);
        await _uow.SaveChangesAsync();
        return slot;
    }

    public async Task UpdateAvailabilitySlotAsync(AvailabilitySlot slot)
    {
        _uow.AvailabilitySlots.Update(slot);
        await _uow.SaveChangesAsync();
    }

    public async Task DeleteAvailabilitySlotAsync(Guid slotId, Guid serviceId)
    {
        var slots = await _uow.AvailabilitySlots.FindAsync(s => s.Id == slotId && s.ServiceId == serviceId);
        var slot = slots.FirstOrDefault();
        
        if (slot != null)
        {
            _uow.AvailabilitySlots.Remove(slot);
            await _uow.SaveChangesAsync();
        }
    }

    // Get all categories for dropdown
    public async Task<IEnumerable<Category>> GetCategoriesAsync()
    {
        var categories = await _uow.Categories.FindAsync(c => c.IsActive);
        return categories.OrderBy(c => c.Name).ToList();
    }
}