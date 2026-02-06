using System;
using System.Collections.Generic;

namespace PIPECAD.Infrastructure.Persistence.Entities;

public partial class PipeMaterial
{
    public Guid Id { get; set; }

    public string Code { get; set; } = null!;

    public string Specification { get; set; } = null!;

    public string? Grade { get; set; }

    public string Type { get; set; } = null!;

    public decimal Density { get; set; }

    public decimal? YieldStrength { get; set; }

    public decimal? AlphaPerC { get; set; }

    public string? StandardId { get; set; }

    public string? MaterialType { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
