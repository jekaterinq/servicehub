using App.Application.DTOs.v1.Reports;
using App.Domain;
using App.Domain.Entities;

namespace App.Application.Mappers
{
    public static class ReportMapper
    {
        public static ReportDto ToDto(Report report)
        {
            
            string? targetTitle = null;
            
            if (report.TargetEntity != null)
            {
                if (report.TargetType == App.Domain.Enums.ReportTargetType.Service)
                {
                    var service = report.TargetEntity as Service;
                    targetTitle = service?.Title;
                }
                else if (report.TargetType == App.Domain.Enums.ReportTargetType.Booking)
                {
                    var booking = report.TargetEntity as Booking;
                    targetTitle = booking?.Service?.Title;
                }
                else if (report.TargetType == App.Domain.Enums.ReportTargetType.Profile)
                {
                    var profile = report.TargetEntity as Profile;
                    targetTitle = $"{profile?.FirstName} {profile?.LastName}";
                }
            }

            return new ReportDto
            {
                Id = report.Id,
                TargetType = report.TargetType.ToString(),
                TargetId = report.TargetId,
                TargetTitle = targetTitle,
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
}