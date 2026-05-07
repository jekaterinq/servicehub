using System.ComponentModel.DataAnnotations;
using App.Domain.Common;

namespace App.Domain.Entities;

public class Tag : BaseEntity
{
    [MaxLength(50)]
    public string Title { get; set; } = default!;

    public ICollection<ServiceTag>? ServiceTags { get; set; }
}