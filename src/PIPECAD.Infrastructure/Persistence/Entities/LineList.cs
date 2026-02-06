using System;
using System.Collections.Generic;

namespace PIPECAD.Infrastructure.Persistence.Entities;

public partial class LineList
{
    public Guid Id { get; set; }

    public Guid ProjectId { get; set; }

    public decimal LineSize { get; set; }

    public string ServiceCode { get; set; } = null!;

    public string? Area { get; set; }

    public string? SeqNo { get; set; }

    public string PipeClass { get; set; } = null!;

    public string? Insulation { get; set; }

    public string? Tracing { get; set; }

    public string? Material { get; set; }

    public string? Pid { get; set; }

    public string? FromLocation { get; set; }

    public string? ToLocation { get; set; }

    public string? ServiceDescription { get; set; }

    public decimal? ServiceDensity { get; set; }

    public decimal? OperatingPressure { get; set; }

    public decimal? DesignPressure { get; set; }

    public decimal? OperatingTemp { get; set; }

    public string? Revision { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public Guid CreatedBy { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual Project Project { get; set; } = null!;
}
