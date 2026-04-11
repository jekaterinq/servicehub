using System;
using System.Linq;
using System.Threading.Tasks;
using App.BLL.Services;
using App.DTO.v1;
using App.DTO.v1.Reports;
using App.Domain.Enums;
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
public class ReportsController : ControllerBase
{
    private readonly ReportService _reportService;

    public ReportsController(ReportService reportService)
    {
        _reportService = reportService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ReportListDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<ReportListDto>> GetMyReports()
    {
        var userId = User.UserId();
        var reports = await _reportService.GetReportsByUserAsync(userId);
        
        var reportDtos = reports.Select(MapToReportDto).ToList();
        return Ok(new ReportListDto { Reports = reportDtos });
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ReportDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ReportDto>> GetReport(Guid id)
    {
        var userId = User.UserId();
        var report = await _reportService.GetReportByIdAsync(id);

        if (report == null)
            return NotFound();

        if (report.ReporterId != userId)
            return Forbid();

        return Ok(MapToReportDto(report));
    }

    [HttpPost]
    [ProducesResponseType(typeof(ReportDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ReportDto>> CreateReport([FromBody] CreateReportDto createDto)
    {
        var userId = User.UserId();

        if (!Enum.TryParse<ReportTargetType>(createDto.TargetType, true, out var targetType))
            return BadRequest(new Message("Invalid target type. Valid values: Booking, Service, Profile"));

        if (!await _reportService.TargetExistsAsync(targetType, createDto.TargetId))
        {
            return BadRequest(new Message("Target does not exist"));
        }
        
        try
        {
            var report = await _reportService.CreateReportAsync(
                targetType,
                createDto.TargetId,
                createDto.ReportReasonId,
                createDto.Title,
                createDto.Description,
                userId);

            var createdReport = await _reportService.GetReportByIdAsync(report.Id);
            return CreatedAtAction(nameof(GetReport), new { id = report.Id }, MapToReportDto(createdReport!));
        }
        catch (Exception ex)
        {
            return BadRequest(new Message(ex.Message));
        }
    }

    private static ReportDto MapToReportDto(App.Domain.Report r)
    {
        string? targetTitle = null;
        
        if (r.TargetEntity != null)
        {
            if (r.TargetType == ReportTargetType.Service)
            {
                var service = r.TargetEntity as App.Domain.Service;
                targetTitle = service?.Title;
            }
            else if (r.TargetType == ReportTargetType.Booking)
            {
                var booking = r.TargetEntity as App.Domain.Booking;
                targetTitle = booking?.Service?.Title;
            }
            else if (r.TargetType == ReportTargetType.Profile)
            {
                var profile = r.TargetEntity as App.Domain.Profile;
                targetTitle = $"{profile?.FirstName} {profile?.LastName}";
            }
        }

        return new ReportDto
        {
            Id = r.Id,
            TargetType = r.TargetType.ToString(),
            TargetId = r.TargetId,
            TargetTitle = targetTitle,
            ReportReasonId = r.ReportReasonId,
            ReportReasonName = r.ReportReason?.Name?.ToString(),
            Title = r.Title ?? string.Empty,
            Description = r.Description ?? string.Empty,
            Status = r.Status.ToString(),
            AdminResponse = r.AdminResponse,
            CreatedAt = r.CreatedAt,
            UpdatedAt = r.UpdatedAt,
            ReporterId = r.ReporterId,
            ReporterFirstName = r.Reporter?.Profile?.FirstName ?? string.Empty,
            ReporterLastName = r.Reporter?.Profile?.LastName ?? string.Empty
        };
    }
}