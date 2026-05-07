using System.Linq;
using System.Threading.Tasks;
using App.Application.DTOs.v1.Categories;
using App.Application.Services;
using App.Application.Mappers;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.ApiControllers;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
[AllowAnonymous]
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

        var categoryDtos = categories.Select(CategoryMapper.ToDto).Where(x => x != null).ToList()!;

        return Ok(new CategoryListDto { Categories = categoryDtos });
    }
}