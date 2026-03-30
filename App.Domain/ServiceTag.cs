using System;

namespace App.Domain;

public class ServiceTag
{
    public Guid ServiceId { get; set; }
    public Service? Service { get; set; }

    public Guid TagId { get; set; }
    public Tag? Tag { get; set; }
}