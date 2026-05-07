using System.ComponentModel.DataAnnotations;
using App.Domain.Common;

namespace App.Domain.Entities;

public class Category : BaseEntity
{
    public LangStr Name { get; set; } = default!;

    public LangStr Description { get; set; } = default!;

    [MaxLength(100)]
    public string Slug { get; set; } = default!;

    public bool IsActive { get; set; } = true;

    public ICollection<Service>? Services { get; set; }
}
