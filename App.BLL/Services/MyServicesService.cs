using App.Domain;
using Contracts.DAL;
using Microsoft.EntityFrameworkCore;

namespace App.BLL.Services;

public class MyServicesService
{
    private readonly IUnitOfWork _uow;
    private readonly TagService _tagService;

    public MyServicesService(IUnitOfWork uow, TagService tagService)
    {
        _uow = uow;
        _tagService = tagService;
    }

    // 🔹 Все сервисы пользователя
    public async Task<IEnumerable<Service>> GetUserServicesAsync(Guid userId)
    {
        return await _uow.Services.Query(s => s.Category!, s => s.Currency!, s => s.Country!)
            .Where(s => s.ProviderId == userId)
            .OrderBy(s => s.Title)
            .ToListAsync();
    }

    // 🔹 Один сервис пользователя
    public async Task<Service?> GetServiceAsync(Guid id, Guid userId)
    {
        return await _uow.Services.FirstOrDefaultAsync(
            s => s.Id == id && s.ProviderId == userId,
            s => s.Category!,
            s => s.Currency!,
            s => s.Country!
        );
    }

    // 🔹 Сервис пользователя с категорией (алиас для совместимости)
    public async Task<Service?> GetServiceWithCategoryAsync(Guid id, Guid userId)
    {
        return await _uow.Services.FirstOrDefaultAsync(
            s => s.Id == id && s.ProviderId == userId,
            s => s.Category!,
            s => s.Currency!,
            s => s.Country!
        );
    }

    // 🔹 Сервис с категориями и слотами
    public async Task<Service?> GetServiceWithSlotsAsync(Guid id, Guid userId)
    {
        return await _uow.Services.FirstOrDefaultAsync(
            s => s.Id == id && s.ProviderId == userId,
            s => s.Category!,
            s => s.AvailabilitySlots!
        );
    }

    // 🔹 Создание сервиса
    public async Task<Service> CreateServiceAsync(Service service, string? tagsText = null)
    {
        await _uow.Services.AddAsync(service);

        if (!string.IsNullOrWhiteSpace(tagsText))
        {
            var tags = await _tagService.ProcessTagsAsync(tagsText, service.Id);

            foreach (var tag in tags)
            {
                await _uow.ServiceTags.AddAsync(tag);
            }
        }

        await _uow.SaveChangesAsync();
        return service;
    }

    // 🔹 Обновление сервиса
    public async Task UpdateServiceAsync(Service service, string? tagsText = null)
    {
        _uow.Services.Update(service);

        if (!string.IsNullOrWhiteSpace(tagsText))
        {
            await _tagService.RemoveAllTagsFromServiceAsync(service.Id);

            var tags = await _tagService.ProcessTagsAsync(tagsText, service.Id);

            foreach (var tag in tags)
            {
                await _uow.ServiceTags.AddAsync(tag);
            }
        }

        await _uow.SaveChangesAsync();
    }

    // 🔹 Удаление сервиса
    public async Task<bool> DeleteServiceAsync(Guid id, Guid userId)
    {
        var service = await _uow.Services.FirstOrDefaultAsync(s => s.Id == id && s.ProviderId == userId);

        if (service == null)
            return false;

        // 🔥 1. Загружаем связанные ServiceTags
        var serviceTags = await _uow.ServiceTags.FindAsync(t => t.ServiceId == id);
        _uow.ServiceTags.RemoveRange(serviceTags);

        // 🔥 2. (если есть ещё зависимости — добавь сюда)
        // например:
        // bookings, reviews и т.д.

        // 🔥 3. Удаляем сам сервис
        _uow.Services.Remove(service);

        await _uow.SaveChangesAsync();

        return true;
    }

    // 🔹 Получить слоты сервиса (с фильтрами)
    public async Task<IEnumerable<AvailabilitySlot>> GetAvailabilitySlotsAsync(
        Guid serviceId,
        DateTime? startDate = null,
        DateTime? endDate = null)
    {
        var query = _uow.AvailabilitySlots.Query()
            .Where(s => s.ServiceId == serviceId);

        if (startDate.HasValue)
            query = query.Where(s => s.StartTime >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(s => s.StartTime <= endDate.Value);

        return await query
            .OrderBy(s => s.StartTime)
            .ToListAsync();
    }

    // 🔹 Создать слот
    public async Task<AvailabilitySlot> CreateAvailabilitySlotAsync(Guid serviceId, Guid providerId, AvailabilitySlot slot)
    {
        var service = await _uow.Services.FirstOrDefaultAsync(
            s => s.Id == serviceId && s.ProviderId == providerId
        );

        if (service == null)
            throw new Exception("Access denied");

        slot.ServiceId = serviceId;
        slot.ProviderId = providerId;
        slot.EndTime = slot.StartTime.AddMinutes(service.DurationMinutes);

        await _uow.AvailabilitySlots.AddAsync(slot);
        await _uow.SaveChangesAsync();

        return slot;
    }

    // 🔹 Обновить слот
    public async Task UpdateAvailabilitySlotAsync(AvailabilitySlot slot)
    {
        _uow.AvailabilitySlots.Update(slot);
        await _uow.SaveChangesAsync();
    }

    // 🔹 Удалить слот
    public async Task DeleteAvailabilitySlotAsync(Guid slotId, Guid serviceId, Guid providerId)
    {
        var slot = await _uow.AvailabilitySlots.FirstOrDefaultAsync(
            s => s.Id == slotId && s.ServiceId == serviceId && s.ProviderId == providerId
        );

        if (slot == null) return;

        _uow.AvailabilitySlots.Remove(slot);
        await _uow.SaveChangesAsync();
    }

    // 🔹 Категории для dropdown
    public async Task<IEnumerable<Category>> GetCategoriesAsync()
    {
        return await _uow.Categories.Query()
            .Where(c => c.IsActive)
            .OrderBy(c => c.Name)
            .ToListAsync();
    }
    
    // 🔹 Валюты для dropdown
    public async Task<IEnumerable<Currency>> GetCurrenciesAsync()
    {
        return await _uow.Currencies.Query()
            .OrderBy(c => c.Code)
            .ToListAsync();
    }
    
    // 🔹 Страны для dropdown
    public async Task<IEnumerable<Country>> GetCountriesAsync()
    {
        return await _uow.Countries.Query()
            .OrderBy(c => c.Name)
            .ToListAsync();
    }
    
    // 🔹 Города для dropdown (по стране)
    public async Task<IEnumerable<City>> GetCitiesAsync(Guid? countryId = null)
    {
        IQueryable<City> query = _uow.Cities.Query().Include(c => c.Country);
        
        if (countryId.HasValue)
        {
            query = query.Where(c => c.CountryId == countryId.Value);
        }
        
        return await query.OrderBy(c => c.Name).ToListAsync();
    }
    
}