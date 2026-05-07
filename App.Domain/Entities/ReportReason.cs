using App.Domain.Common;

namespace App.Domain.Entities;

public class ReportReason : BaseEntity
{
    public LangStr Name { get; set; } = default!;

    public LangStr Description { get; set; } = default!;

    public bool IsActive { get; set; } = true;

    public ICollection<Report>? Reports { get; set; }
}
