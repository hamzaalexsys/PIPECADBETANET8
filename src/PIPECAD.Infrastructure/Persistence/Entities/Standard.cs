using System;
using System.Collections.Generic;

namespace PIPECAD.Infrastructure.Persistence.Entities;

public partial class Standard
{
    public Guid Id { get; set; }

    public string StandardId { get; set; } = null!;

    public string StandardName { get; set; } = null!;

    public string? Version { get; set; }

    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
