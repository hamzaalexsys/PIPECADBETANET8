using System;
using System.Collections.Generic;

namespace PIPECAD.Infrastructure.Persistence.Entities;

public partial class Asmestress
{
    public Guid Id { get; set; }

    public string Specification { get; set; } = null!;

    public string Grade { get; set; } = null!;

    public decimal TemperatureF { get; set; }

    public decimal AllowableStress { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
