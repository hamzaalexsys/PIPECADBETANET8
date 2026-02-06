using System;
using System.Collections.Generic;

namespace PIPECAD.Infrastructure.Persistence.Entities;

public partial class GlobalVariable
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public string Value { get; set; } = null!;

    public string? Unit { get; set; }

    public string? Description { get; set; }

    public string? UsedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
