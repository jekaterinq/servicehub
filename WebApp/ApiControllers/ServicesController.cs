using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using App.Application.DTOs.v1.Services;
using App.Application.Services;
using App.Application.Mappers;
using App.Domain.Entities;
using Asp.Versioning;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApp.Helpers;

namespace WebApp.ApiControllers;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme + "," + "Test")]
public class ServicesController : ControllerBase
{
    private readonly ServiceService _serviceService;
    private readonly MyServicesService _myServicesService;

    public ServicesController(ServiceService serviceService, MyServicesService myServicesService)
    {
        _serviceService = serviceService;
        _myServicesService = myServicesService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ServiceListDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceListDto>> GetServices(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 30,
        [FromQuery] string? search = null,
        [FromQuery] Guid? categoryId = null,
        [FromQuery] string? providerName = null,
        [FromQuery] decimal? minPrice = null,
        [FromQuery] decimal? maxPrice = null,
        [FromQuery] string? tag = null)
    {
         var (services, totalCount, totalPages) = await _serviceService.GetServicesAsync(
             page, pageSize, search, categoryId, providerName, minPrice, maxPrice, tag);
 
         var serviceDtos = services.Select(ServiceMapper.ToDto).Where(x => x != null).ToList()!;
 
         return Ok(new ServiceListDto
         {
             Services = serviceDtos,
             TotalCount = totalCount,
             TotalPages = totalPages,
             Page = page,
             PageSize = pageSize
         });
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ServiceDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ServiceDto>> GetService(Guid id)
    {
        var service = await _serviceService.GetServiceDetailsAsync(id);
         if (service == null)
             return NotFound();
 
         return Ok(ServiceMapper.ToDto(service));
    }

    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [HttpGet("my")]
    [ProducesResponseType(typeof(List<ServiceDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ServiceDto>>> GetMyServices()
    {
        var userId = User.UserId();
         var services = await _myServicesService.GetUserServicesAsync(userId);
         var serviceDtos = services.Select(ServiceMapper.ToDto).Where(x => x != null).ToList()!;
         return Ok(serviceDtos);
    }

    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [HttpPost]
    [ProducesResponseType(typeof(ServiceDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ServiceDto>> CreateService([FromBody] CreateServiceDto createDto)
    {
        var userId = User.UserId();

        var service = new Service
        {
            Id = Guid.NewGuid(),
            Title = createDto.Title,
            Description = createDto.Description,
            Price = createDto.Price,
            CurrencyId = createDto.CurrencyId,
            CountryId = createDto.CountryId,
            CityId = createDto.CityId,
            AddressLine = createDto.AddressLine,
            DurationMinutes = createDto.DurationMinutes,
            CategoryId = createDto.CategoryId,
            IsActive = true,
            ImageUrl = createDto.ImageUrl,
            ProviderId = userId,
            CreatedAt = DateTime.UtcNow
        };

         var created = await _myServicesService.CreateServiceAsync(service, createDto.Tags);
         return CreatedAtAction(nameof(GetService), new { id = created.Id }, ServiceMapper.ToDto(created));
    }

     [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
     [HttpPut("{id}")]
     [ProducesResponseType(typeof(ServiceDto), StatusCodes.Status200OK)]
     [ProducesResponseType(StatusCodes.Status403Forbidden)]
     [ProducesResponseType(StatusCodes.Status404NotFound)]
     public async Task<ActionResult<ServiceDto>> UpdateService(Guid id, [FromBody] UpdateServiceDto updateDto)
     {
         var userId = User.UserId();
         var existing = await _myServicesService.GetServiceAsync(id, userId);
         
         if (existing == null)
             return NotFound();
 
         if (existing.ProviderId != userId)
             return Forbid();
 
         existing.Title = updateDto.Title;
         existing.Description = updateDto.Description;
         existing.Price = updateDto.Price;
         existing.CurrencyId = updateDto.CurrencyId;
         existing.CountryId = updateDto.CountryId;
         existing.CityId = updateDto.CityId;
         existing.AddressLine = updateDto.AddressLine;
         existing.DurationMinutes = updateDto.DurationMinutes;
         existing.CategoryId = updateDto.CategoryId;
         existing.IsActive = updateDto.IsActive;
         existing.ImageUrl = updateDto.ImageUrl;
         existing.UpdatedAt = DateTime.UtcNow;
 
         await _myServicesService.UpdateServiceAsync(existing, updateDto.Tags);
 
         var updated = await _myServicesService.GetServiceAsync(id, userId);
         return Ok(ServiceMapper.ToDto(updated!));
     }

    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteService(Guid id)
    {
        var userId = User.UserId();

        // 🔍 получаем сервис
        var existing = await _myServicesService.GetServiceAsync(id, userId);

        if (existing == null)
            return NotFound();

        // 🔐 IDOR защита
        if (existing.ProviderId != userId)
            return Forbid();

        // 🧹 удаление (включая связанные данные)
        await _myServicesService.DeleteServiceAsync(id, userId);

        return NoContent();
    }


}