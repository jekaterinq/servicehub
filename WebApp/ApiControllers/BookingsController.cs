using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using App.Application.DTOs.v1;
using App.Application.DTOs.v1.Bookings;
using App.Application.Services;
using App.Application.Mappers;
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
public class BookingsController : ControllerBase
{
    private readonly BookingService _bookingService;

    public BookingsController(BookingService bookingService)
    {
        _bookingService = bookingService;
    }

    [HttpGet("my")]
    [ProducesResponseType(typeof(BookingListDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<BookingListDto>> GetMyBookings(
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
    {
        var userId = User.UserId();
        var (upcoming, past) = await _bookingService.GetClientBookingsAsync(userId, startDate, endDate);
        
         var allBookings = upcoming.Concat(past).ToList();
         var bookingDtos = allBookings.Select(BookingMapper.ToDto).Where(x => x != null).ToList()!;

         return Ok(new BookingListDto { 
             Bookings = bookingDtos,
             TotalCount = bookingDtos.Count });
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(BookingDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BookingDto>> GetBooking(Guid id)
    {
        var userId = User.UserId();
        var booking = await _bookingService.GetBookingDetailsForUserAsync(id, userId);

        if (booking == null)
            return NotFound();

        if (booking.ClientId != userId && booking.ProviderId != userId)
            return Forbid();

         return Ok(BookingMapper.ToDto(booking));
    }

    [HttpPost]
    [ProducesResponseType(typeof(BookingDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<BookingDto>> CreateBooking([FromBody] CreateBookingDto createDto)
    {
        var userId = User.UserId();

        var service = await _bookingService.GetServiceWithSlotsAsync(createDto.ServiceId);
        if (service == null)
            return BadRequest(new Message("Service not found"));

        var slot = await _bookingService.GetSlotAsync(createDto.SlotId, createDto.ServiceId);
        if (slot == null)
            return BadRequest(new Message("Slot not found"));

        if (!slot.IsAvailable)
            return BadRequest(new Message("Slot is not available"));
        
        if (service.ProviderId == userId)
            return BadRequest(new Message("Cannot book your own service"));

        try
        {
            var booking = await _bookingService.CreateBookingAsync(
                createDto.ServiceId,
                service.ProviderId,
                userId,
                createDto.SlotId,
                service.Price,
                createDto.Note);

             var createdBooking = await _bookingService.GetBookingDetailsForUserAsync(booking.Id, userId);
             return CreatedAtAction(nameof(GetBooking), new { id = booking.Id }, BookingMapper.ToDto(createdBooking!));
        }
        catch (Exception ex)
        {
            // Log error internally, don't expose details
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CancelBooking(Guid id)
    {
        var userId = User.UserId();
        var booking = await _bookingService.GetBookingDetailsForUserAsync(id, userId);

        if (booking == null)
            return NotFound();

        if (booking.ClientId != userId && booking.ProviderId != userId)
            return Forbid();

        var isProvider = booking.ProviderId == userId;
        var success = await _bookingService.CancelBookingAsync(id, userId, isProvider);
        if (!success)
            return BadRequest(new Message("Cannot cancel this booking"));

        return NoContent();
    }

     [HttpGet("provider")]
     [ProducesResponseType(typeof(BookingListDto), StatusCodes.Status200OK)]
     public async Task<ActionResult<BookingListDto>> GetProviderBookings(
         [FromQuery] DateTime? startDate = null,
         [FromQuery] DateTime? endDate = null)
     {
         var userId = User.UserId();
         var (upcoming, past) = await _bookingService.GetProviderBookingsAsync(userId, startDate, endDate);
         
         var allBookings = upcoming.Concat(past).ToList();
         var bookingDtos = allBookings.Select(BookingMapper.ToDto).Where(x => x != null).ToList()!;

         return Ok(new BookingListDto { 
             Bookings = bookingDtos,
             TotalCount = bookingDtos.Count });
     }
}