using System;
using System.Collections.Generic;

namespace PIPECAD.Infrastructure.Persistence.Entities;

public partial class PipeDimension
{
    public Guid Id { get; set; }

    public decimal Size { get; set; }

    public decimal Dn { get; set; }

    public decimal? Dnimp { get; set; }

    public decimal Od { get; set; }

    public string? ThicknessBySchedule { get; set; }

    public string? StandardId { get; set; }

    public string? MaterialType { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
