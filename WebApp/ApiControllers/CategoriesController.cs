using System.Linq;
using System.Threading.Tasks;
using App.BLL.Services;
using App.DTO.v1;
using App.DTO.v1.Categories;
using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.ApiControllers;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
public class CategoriesController : ControllerBase
{
    private readonly CategoryService _categoryService;

    public CategoriesController(CategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(CategoryListDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<CategoryListDto>> GetCategories()
    {
        var categories = await _categoryService.GetActiveCategoriesAsync();

        var categoryDtos = categories.Select(c => new CategoryDto
        {
            Id = c.Id,
            Name = c.Name?.ToString() ?? string.Empty,
            Description = c.Description?.ToString() ?? string.Empty,
            Slug = c.Slug ?? string.Empty,
            IsActive = c.IsActive,
            ServicesCount = c.Services?.Count ?? 0
        }).ToList();

        return Ok(new CategoryListDto { Categories = categoryDtos });
    }
}