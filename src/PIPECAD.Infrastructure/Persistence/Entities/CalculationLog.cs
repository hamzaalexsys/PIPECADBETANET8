using System;
using System.Collections.Generic;

namespace PIPECAD.Infrastructure.Persistence.Entities;

public partial class CalculationLog
{
    public Guid Id { get; set; }

    public Guid ProjectId { get; set; }

    public string ToolId { get; set; } = null!;

    public Guid UserId { get; set; }

    public DateTime ExecutedAt { get; set; }

    public string? InputParams { get; set; }

    public string? OutputFileUrl { get; set; }

    public string Status { get; set; } = null!;

    public string? ErrorMessage { get; set; }

    public int? Duration { get; set; }

    public virtual Project Project { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
