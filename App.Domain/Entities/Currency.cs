using System.ComponentModel.DataAnnotations;
using App.Domain.Common;

namespace App.Domain.Entities;

public class Currency : BaseEntity
{
    [MaxLength(3)]
    public string Code { get; set; } = default!; // EUR, USD
    [MaxLength(1)]
    public string Symbol { get; set; } = default!; // €, $
}