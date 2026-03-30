using System.ComponentModel.DataAnnotations;

namespace App.Domain;

public class Tag : BaseEntity
{
    [MaxLength(50)]
    public string Title { get; set; } = default!;

    public ICollection<ServiceTag>? ServiceTags { get; set; }
}