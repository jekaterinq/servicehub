namespace WebApp.Areas.Root.ViewModels;

public class ReportReasonViewModel
{
    public string NameEn { get; set; } = default!;
    public string? NameEt { get; set; }
    public string? NameRu { get; set; }
    
    public string DescriptionEn { get; set; } = default!;
    public string? DescriptionEt { get; set; }
    public string? DescriptionRu { get; set; }
    
    public bool IsActive { get; set; }
}
