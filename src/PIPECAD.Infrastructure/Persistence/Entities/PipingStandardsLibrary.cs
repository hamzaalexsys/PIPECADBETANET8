using System;
using System.Collections.Generic;

namespace PIPECAD.Infrastructure.Persistence.Entities;

public partial class PipingStandardsLibrary
{
    public Guid Id { get; set; }

    public string Title { get; set; } = null!;

    public string? StandardLevel { get; set; }

    public string? Description { get; set; }

    public string? MainCategory { get; set; }

    public string? SubCategory { get; set; }

    public string? Keywords { get; set; }

    public string? File { get; set; }

    public string? BlobUrl { get; set; }

    public string? Version { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
