using App.Domain;
using App.Domain.Entities;
using App.Domain.Enums;

namespace WebApp.Areas.Root.ViewModels;

public class ReportEditViewModel
{
    public Report Report { get; set; } = null!;
    public IEnumerable<ReportReason> Reasons { get; set; } = new List<ReportReason>();
}