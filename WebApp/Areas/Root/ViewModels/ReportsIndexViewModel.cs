using System;
using System.Collections.Generic;
using App.Domain;
using App.Domain.Entities;
using App.Domain.Enums;

namespace WebApp.Areas.Root.ViewModels;

public class ReportsIndexViewModel
{
    public IEnumerable<Report> Reports { get; set; } = new List<Report>();
    
    // Filter properties
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public ReportStatus? Status { get; set; }
    public Guid? ReportReasonId { get; set; }
    public ReportTargetType? TargetType { get; set; }
    
    // Filter options
    public IEnumerable<ReportReason> Reasons { get; set; } = new List<ReportReason>();
}