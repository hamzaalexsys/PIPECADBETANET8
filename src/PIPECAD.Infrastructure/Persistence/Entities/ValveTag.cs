using System;
using System.Collections.Generic;

namespace PIPECAD.Infrastructure.Persistence.Entities;

public partial class ValveTag
{
    public Guid Id { get; set; }

    public string PipeClass { get; set; } = null!;

    public decimal SizeMin { get; set; }

    public decimal SizeMax { get; set; }

    public string Type { get; set; } = null!;

    public string? Use { get; set; }

    public string ValveTag1 { get; set; } = null!;

    public string? EndConnection { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
