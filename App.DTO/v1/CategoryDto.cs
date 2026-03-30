using System.ComponentModel.DataAnnotations;

namespace App.DTO.v1;

public class CategoryDto
{
    public Guid Id { get; set; }

    [MaxLength(100)]
    public string Name { get; set; } = default!;

    [MaxLength(200)]
    public string Description { get; set; } = default!;

    [MaxLength(100)]
    public string Slug { get; set; } = default!;

    public bool IsActive { get; set; }

    public int ServiceCount { get; set; }
}
