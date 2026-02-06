using System;
using System.Collections.Generic;

namespace PIPECAD.Infrastructure.Persistence.Entities;

public partial class PipingClass
{
    public Guid Id { get; set; }

    public string Code { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string PipeMaterial { get; set; } = null!;

    public string? Grade { get; set; }

    public string Rating { get; set; } = null!;

    public string Schedule { get; set; } = null!;

    public decimal SizeMin { get; set; }

    public decimal SizeMax { get; set; }

    public string? Type { get; set; }

    public string? EndConnection { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
