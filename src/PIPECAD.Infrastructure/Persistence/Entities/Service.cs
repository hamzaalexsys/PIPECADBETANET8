using System;
using System.Collections.Generic;

namespace PIPECAD.Infrastructure.Persistence.Entities;

public partial class Service
{
    public Guid Id { get; set; }

    public string ServiceCode { get; set; } = null!;

    public string Description { get; set; } = null!;

    public decimal Density { get; set; }

    public string Toxicity { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
