using App.Domain;
using App.DTO.v1.Categories;

namespace App.BLL.Mappers
{
    public static class CategoryMapper
    {
        public static CategoryDto ToDto(App.Domain.Category category)
        {
            
            return new CategoryDto
            {
                Id = category.Id,
                Name = category.Name?.ToString() ?? string.Empty,
                Description = category.Description?.ToString() ?? string.Empty,
                Slug = category.Slug ?? string.Empty,
                IsActive = category.IsActive,
                ServicesCount = category.Services?.Count ?? 0
            };
        }
    }
}