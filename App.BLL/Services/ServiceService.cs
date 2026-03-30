using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using App.Domain;
using Contracts.DAL;
using Contracts.DAL.Repositories;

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
        string? category = null,
        string? providerName = null,
        decimal? minPrice = null,
        decimal? maxPrice = null,
        int? minDuration = null,
        int? maxDuration = null,
        string? tag = null)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 30;
        if (pageSize > 30) pageSize = 30;

        // If category slug is provided, look up the category ID
        if (!categoryId.HasValue && !string.IsNullOrWhiteSpace(category))
        {
            var categories = await _uow.Categories.FindAsync(c => c.Slug == category && c.IsActive);
            var cat = categories.FirstOrDefault();
            if (cat != null)
            {
                categoryId = cat.Id;
            }
        }

        // Get all active services with includes
        var servicesWithIncludes = await _uow.Services.GetAllAsync(
            s => s.Category!,
            s => s.Provider!,
            s => s.Provider!.Profile!,
            s => s.ServiceTags!);
        
        // Now load the Tags for each ServiceTag manually
        var allTags = await _uow.Tags.GetAllAsync();
        var tagDict = allTags.ToDictionary(t => t.Id);
        
        foreach (var service in servicesWithIncludes)
        {
            if (service.ServiceTags != null && service.ServiceTags.Count > 0)
            {
                var tagIds = service.ServiceTags.Select(st => st.TagId).ToList();
                var serviceTagDict = tagDict.Where(kvp => tagIds.Contains(kvp.Key)).ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
                
                foreach (var st in service.ServiceTags)
                {
                    if (serviceTagDict.TryGetValue(st.TagId, out var tagItem))
                    {
                        st.Tag = tagItem;
                    }
                }
            }
        }

        var servicesQuery = servicesWithIncludes.Where(s => s.IsActive).AsQueryable();

        // Apply search filter
        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchLower = search.ToLower();
            servicesQuery = servicesQuery.Where(s => 
                (s.Title != null && s.Title.ToLower().Contains(searchLower)) || 
                (s.Description != null && s.Description.ToLower().Contains(searchLower)));
        }

        // Apply category filter
        if (categoryId.HasValue)
        {
            servicesQuery = servicesQuery.Where(s => s.CategoryId == categoryId.Value);
        }

        // Apply provider name filter - access through navigation
        if (!string.IsNullOrWhiteSpace(providerName))
        {
            var searchLower = providerName.ToLower();
            servicesQuery = servicesQuery.Where(s =>
                s.Provider != null && (
                    (s.Provider.Profile != null && (
                        (s.Provider.Profile.FirstName != null && s.Provider.Profile.FirstName.ToLower().Contains(searchLower)) ||
                        (s.Provider.Profile.LastName != null && s.Provider.Profile.LastName.ToLower().Contains(searchLower))
                    )) ||
                    (s.Provider.UserName != null && s.Provider.UserName.ToLower().Contains(searchLower))
                ));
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

        // Apply tag filter
        if (!string.IsNullOrWhiteSpace(tag))
        {
            var tagLower = tag.ToLower();
            var serviceTags = await _uow.ServiceTags.FindAsync(st => st.Tag!.Title!.ToLower() == tagLower);
            var serviceIdsWithTag = serviceTags.Select(st => st.ServiceId).ToHashSet();
            servicesQuery = servicesQuery.Where(s => serviceIdsWithTag.Contains(s.Id));
        }

        // Get total count
        var totalServices = servicesQuery.Count();

        // Calculate pagination
        var totalPages = (int)Math.Ceiling(totalServices / (double)pageSize);
        if (page > totalPages && totalPages > 0) page = totalPages;

        // Get paginated services
        var services = servicesQuery
            .OrderBy(s => s.Title)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return (services, totalServices, totalPages);
    }

    public async Task<IEnumerable<Category>> GetCategoriesAsync()
    {
        return await _uow.Categories.FindAsync(c => c.IsActive);
    }

    public async Task<Service?> GetServiceDetailsAsync(Guid id)
    {
        var services = await _uow.Services.GetAllAsync(
            s => s.Category!,
            s => s.Provider!,
            s => s.Provider!.Profile!,
            s => s.Reviews!,
            s => s.ServiceTags!);
        
        var service = services.FirstOrDefault(s => s.Id == id);
        
        // Manually load Tag for each ServiceTag - the Repository doesn't support nested ThenInclude easily
        if (service?.ServiceTags != null && service.ServiceTags.Count > 0)
        {
            var tagIds = service.ServiceTags.Select(st => st.TagId).ToList();
            var allTags = await _uow.Tags.GetAllAsync();
            var tagDict = allTags.Where(t => tagIds.Contains(t.Id)).ToDictionary(t => t.Id);
            
            foreach (var st in service.ServiceTags)
            {
                if (tagDict.TryGetValue(st.TagId, out var tag))
                {
                    st.Tag = tag;
                }
            }
        }
        
        return service;
    }
}