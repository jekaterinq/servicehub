using System.ComponentModel.DataAnnotations;

namespace App.DTO.v1;

public class ReportReasonDto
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
    [MaxLength(500)]
    public string DescriptionEn { get; set; } = default!;

    [MaxLength(500)]
    public string? DescriptionEt { get; set; }

    [MaxLength(500)]
    public string? DescriptionRu { get; set; }

    public bool IsActive { get; set; }
}
