using System.ComponentModel.DataAnnotations;

namespace App.Domain;

public class Currency : BaseEntity
{
    [MaxLength(3)]
    public string Code { get; set; } = default!; // EUR, USD
    [MaxLength(1)]
    public string Symbol { get; set; } = default!; // €, $
}