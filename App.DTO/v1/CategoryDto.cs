using System.ComponentModel.DataAnnotations;

namespace App.DTO.v1;

public class CategoryDto
{
    public Guid Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string NameEn { get; set; } = default!;

    [MaxLength(100)]
    public string? NameEt { get; set; }

    [MaxLength(100)]
    public string? NameRu { get; set; }

    [Required]
    [MaxLength(200)]
    public string DescriptionEn { get; set; } = default!;

    [MaxLength(200)]
    public string? DescriptionEt { get; set; }

    [MaxLength(200)]
    public string? DescriptionRu { get; set; }

    [MaxLength(100)]
    public string Slug { get; set; } = default!;

    public bool IsActive { get; set; }

    public int ServiceCount { get; set; }
}
