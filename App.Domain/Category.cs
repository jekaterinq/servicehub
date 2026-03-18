using System.ComponentModel.DataAnnotations;

namespace App.Domain;

public class Category : BaseEntity
{
    [MaxLength(100)]
    public string Name { get; set; } = default!;

    [MaxLength(200)]
    public string Description { get; set; } = default!;

    [MaxLength(100)]
    public string Slug { get; set; } = default!;

    public bool IsActive { get; set; } = true;

    public ICollection<Service> Services { get; set; } = default!;
}
