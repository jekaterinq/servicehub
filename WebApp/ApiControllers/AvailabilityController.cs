using System;
using System.Linq;
using System.Threading.Tasks;
using App.BLL.Services;
using App.DTO.v1;
using App.DTO.v1.Availability;
using App.Domain;
using Asp.Versioning;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApp.Helpers;

namespace WebApp.ApiControllers;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class AvailabilityController : ControllerBase
{
    private readonly MyServicesService _myServicesService;

    public AvailabilityController(MyServicesService myServicesService)
    {
        _myServicesService = myServicesService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(AvailabilityListDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<AvailabilityListDto>> GetMyAvailability(
        [FromQuery] Guid? serviceId = null,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
    {
        var userId = User.UserId();
        
        var services = await _myServicesService.GetUserServicesAsync(userId);
        var serviceList = services.ToList();

        if (!serviceList.Any())
            return Ok(new AvailabilityListDto { Slots = new() });

        if (serviceId.HasValue)
        {
            var service = serviceList.FirstOrDefault(s => s.Id == serviceId.Value);
            if (service == null)
                return Forbid();
            
            var slots = await _myServicesService.GetAvailabilitySlotsAsync(
                serviceId.Value, startDate, endDate);
            
            var slotDtos = slots.Select(s => MapToAvailabilitySlotDto(s, 
                serviceList.FirstOrDefault(serv => serv.Id == s.ServiceId))).ToList();
            
            return Ok(new AvailabilityListDto { Slots = slotDtos });
        }

        var allSlots = new System.Collections.Generic.List<AvailabilitySlot>();
        foreach (var service in serviceList)
        {
            var slots = await _myServicesService.GetAvailabilitySlotsAsync(
                service.Id, startDate, endDate);
            allSlots.AddRange(slots);
        }

        var allSlotDtos = allSlots.Select(s => MapToAvailabilitySlotDto(s,
            serviceList.FirstOrDefault(serv => serv.Id == s.ServiceId))).ToList();

        return Ok(new AvailabilityListDto { Slots = allSlotDtos });
    }

    [HttpPost]
    [ProducesResponseType(typeof(AvailabilitySlotDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<AvailabilitySlotDto>> CreateAvailability([FromBody] CreateAvailabilityDto createDto)
    {
        var userId = User.UserId();

        var service = await _myServicesService.GetServiceAsync(createDto.ServiceId, userId);
        if (service == null)
            return Forbid();

        var slot = new AvailabilitySlot
        {
            Id = Guid.NewGuid(),
            ServiceId = createDto.ServiceId,
            StartTime = createDto.StartTime,
            Notes = createDto.Notes,
            IsAvailable = true,
            CreatedAt = DateTime.UtcNow
        };

        try
        {
            var created = await _myServicesService.CreateAvailabilitySlotAsync(
                createDto.ServiceId, userId, slot);

            return CreatedAtAction(nameof(GetMyAvailability), 
                new { serviceId = createDto.ServiceId }, 
                MapToAvailabilitySlotDto(created, service));
        }
        catch (Exception ex)
        {
            return BadRequest(new Message(ex.Message));
        }
    }

    private static AvailabilitySlotDto MapToAvailabilitySlotDto(AvailabilitySlot s, Service? service)
    {
        return new AvailabilitySlotDto
        {
            Id = s.Id,
            StartTime = s.StartTime,
            EndTime = s.EndTime,
            IsAvailable = s.IsAvailable,
            ServiceId = s.ServiceId,
            ServiceTitle = service?.Title ?? string.Empty,
            Notes = s.Notes,
            CreatedAt = s.CreatedAt
        };
    }
}