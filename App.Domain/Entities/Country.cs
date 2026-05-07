using App.Domain.Common;

namespace App.Domain.Entities;

public class Country : BaseEntity
{
    
    public string Code { get; set; } = default!; // EE, US, DE
    public string Name { get; set; } = default!; // Estonia, Germany
}