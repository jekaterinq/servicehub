namespace App.Application.DTOs.v1.Reports;

public class ReportDto
{
    public Guid Id { get; set; }
    public string TargetType { get; set; } = default!;
    public Guid TargetId { get; set; }
    public string? TargetTitle { get; set; }
    public Guid? ReportReasonId { get; set; }
    public string? ReportReasonName { get; set; }
    public string Title { get; set; } = default!;
    public string Description { get; set; } = default!;
    public string Status { get; set; } = default!;
    public string? AdminResponse { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    
    public Guid ReporterId { get; set; }
    public string ReporterFirstName { get; set; } = default!;
    public string ReporterLastName { get; set; } = default!;
}

public class ReportListDto
{
    public List<ReportDto> Reports { get; set; } = new();
}

public class CreateReportDto
{
    public string TargetType { get; set; } = default!;
    public Guid TargetId { get; set; }
    public Guid? ReportReasonId { get; set; }
    public string Title { get; set; } = default!;
    public string Description { get; set; } = default!;
}