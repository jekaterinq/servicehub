using App.Application.DTOs.v1.Categories;
using App.Domain;
using App.Domain.Entities;

namespace App.Application.Mappers
{
    public static class CategoryMapper
    {
        public static CategoryDto ToDto(Category category)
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