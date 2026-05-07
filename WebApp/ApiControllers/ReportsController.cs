using System;
using System.Linq;
using System.Threading.Tasks;
using App.Application.DTOs.v1;
using App.Application.DTOs.v1.Reports;
using App.Application.Services;
using App.Domain.Enums;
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
        
         var reportDtos = reports.Select(ReportMapper.ToDto).Where(x => x != null).ToList()!;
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

         return Ok(ReportMapper.ToDto(report));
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
        catch (Exception)
        {
            // Log error internally, don't expose details
            return BadRequest(new Message("Failed to create report. Please try again."));
        }
    }

    private ReportDto MapToReportDto(Report report)
    {
        return ReportMapper.ToDto(report) ?? new ReportDto
        {
            Id = report.Id,
            TargetType = report.TargetType.ToString(),
            TargetId = report.TargetId,
            TargetTitle = null,
            ReportReasonId = report.ReportReasonId,
            ReportReasonName = report.ReportReason?.Name?.ToString(),
            Title = report.Title ?? string.Empty,
            Description = report.Description ?? string.Empty,
            Status = report.Status.ToString(),
            AdminResponse = report.AdminResponse,
            CreatedAt = report.CreatedAt,
            UpdatedAt = report.UpdatedAt,
            ReporterId = report.ReporterId,
            ReporterFirstName = report.Reporter?.Profile?.FirstName ?? string.Empty,
            ReporterLastName = report.Reporter?.Profile?.LastName ?? string.Empty
        };
    }
}