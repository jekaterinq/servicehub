using App.Domain;
using App.DTO.v1.Services;

namespace App.BLL.Mappers
{
    public static class ServiceMapper
    {
        public static ServiceDto ToDto(App.Domain.Service service)
        {
            
            return new ServiceDto
            {
                Id = service.Id,
                Title = service.Title ?? string.Empty,
                Description = service.Description ?? string.Empty,
                Price = service.Price,
                CurrencyCode = service.Currency?.Code ?? "EUR",
                CountryName = service.Country?.Name ?? string.Empty,
                CityName = service.City?.Name,
                AddressLine = service.AddressLine,
                DurationMinutes = service.DurationMinutes,
                IsActive = service.IsActive,
                ImageUrl = service.ImageUrl,
                ProviderId = service.ProviderId,
                ProviderUserName = service.Provider?.UserName ?? string.Empty,
                ProviderFirstName = service.Provider?.Profile?.FirstName ?? string.Empty,
                ProviderLastName = service.Provider?.Profile?.LastName ?? string.Empty,
                CategoryId = service.CategoryId,
                CategoryName = service.Category?.Name?.ToString() ?? string.Empty,
                Tags = service.ServiceTags?.Select(st => st.Tag?.Title ?? string.Empty).ToList() ?? new List<string>(),
                CreatedAt = service.CreatedAt
            };
        }
    }
}