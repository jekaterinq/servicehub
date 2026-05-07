using System;
using System.Linq;
using System.Threading.Tasks;
using App.Application.DTOs.v1;
using App.Application.DTOs.v1.Availability;
using App.Application.Services;
using App.Domain;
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
public class AvailabilityController : ControllerBase
{
    private readonly MyServicesService _myServicesService;
    private readonly ServiceService _serviceService;

    public AvailabilityController(MyServicesService myServicesService, ServiceService serviceService)
    {
        _myServicesService = myServicesService;
        _serviceService = serviceService;
    }

    /// <summary>
    /// Get availability slots for a service (public endpoint - no authentication required)
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(AvailabilityListDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [AllowAnonymous]
    public async Task<ActionResult<AvailabilityListDto>> GetAvailability(
        [FromQuery] Guid? serviceId = null,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
    {
        if (!serviceId.HasValue)
            return BadRequest(new Message("serviceId is required"));

        var service = await _serviceService.GetServiceDetailsAsync(serviceId.Value);
        if (service == null || !service.IsActive)
            return NotFound(new Message("Service not found"));

         var slots = await _serviceService.GetServiceAvailabilitySlotsAsync(
             serviceId.Value, startDate, endDate);
 
         var slotDtos = slots.Select(s => AvailabilityMapper.ToDto(s, service)).Where(x => x != null).ToList()!;

        return Ok(new AvailabilityListDto { Slots = slotDtos });
    }

    /// <summary>
    /// Get current user's availability slots
    /// </summary>
    [HttpGet("my")]
    [ProducesResponseType(typeof(AvailabilityListDto), StatusCodes.Status200OK)]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<ActionResult<AvailabilityListDto>> GetMyAvailability(
        [FromQuery] Guid? serviceId = null,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
    {
        var userId = User.UserId();
        
        var services = await _myServicesService.GetUserServicesAsync(userId);
        var serviceList = services.ToList();
        var serviceDict = serviceList.ToDictionary(s => s.Id);

        if (!serviceList.Any())
            return Ok(new AvailabilityListDto { Slots = new() });

        if (serviceId.HasValue)
        {
            var service = serviceList.FirstOrDefault(s => s.Id == serviceId.Value);
            if (service == null)
                return Forbid();
            
            var slots = await _myServicesService.GetAvailabilitySlotsAsync(
                serviceId.Value, startDate, endDate);

            var slotDtos = slots
                .Select(s => AvailabilityMapper.ToDto(s, serviceDict[s.ServiceId]))
                .ToList();
            
            return Ok(new AvailabilityListDto { Slots = slotDtos });
        }

        var allSlots = new System.Collections.Generic.List<AvailabilitySlot>();
        foreach (var service in serviceList)
        {
            var slots = await _myServicesService.GetAvailabilitySlotsAsync(
                service.Id, startDate, endDate);
            allSlots.AddRange(slots);
        }
        

        var allSlotDtos = allSlots
            .Select(s => MapToAvailabilitySlotDto(s, serviceDict[s.ServiceId]))
            .ToList();
        
        return Ok(new AvailabilityListDto { Slots = allSlotDtos });
    }

    /// <summary>
    /// Delete an availability slot by ID
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> DeleteAvailability(Guid id)
    {
        var userId = User.UserId();

        // Find the slot first to check ownership
        var userServices = await _myServicesService.GetUserServicesAsync(userId);
        var serviceIds = userServices.Select(s => s.Id).ToList();

        if (!serviceIds.Any())
            return NotFound(new Message("No services found"));

        // Get slot to find which service it belongs to
        var slot = await _myServicesService.GetAvailabilitySlotsAsync(serviceIds.First(), null, null);
        var targetSlot = slot.FirstOrDefault(s => s.Id == id);

        if (targetSlot == null)
        {
            // Try to find in other services
            foreach (var serviceId in serviceIds.Skip(1))
            {
                var slots = await _myServicesService.GetAvailabilitySlotsAsync(serviceId, null, null);
                targetSlot = slots.FirstOrDefault(s => s.Id == id);
                if (targetSlot != null) break;
            }
        }

        if (targetSlot == null)
            return NotFound(new Message("Slot not found"));

        if (targetSlot.ProviderId != userId)
            return Forbid();

        try
        {
            await _myServicesService.DeleteAvailabilitySlotAsync(id, targetSlot.ServiceId, userId);
            return NoContent();
        }
        catch (Exception)
        {
            // Log the error internally (logger not available in this context)
            // Return generic error message to avoid information disclosure
            return BadRequest(new Message("Failed to delete availability slot. Please try again."));
        }
    }

    [HttpPost]
    [ProducesResponseType(typeof(AvailabilitySlotDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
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

    private AvailabilitySlotDto MapToAvailabilitySlotDto(AvailabilitySlot slot, Service service)
    {
        return AvailabilityMapper.ToDto(slot, service) ?? new AvailabilitySlotDto
        {
            Id = slot.Id,
            StartTime = slot.StartTime,
            EndTime = slot.StartTime.AddMinutes(30),
            IsAvailable = slot.IsAvailable,
            ServiceId = slot.ServiceId,
            ServiceTitle = service?.Title ?? string.Empty,
            Notes = slot.Notes,
            CreatedAt = slot.CreatedAt
        };
    }
}