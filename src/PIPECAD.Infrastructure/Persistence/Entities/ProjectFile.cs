using System;
using System.Collections.Generic;

namespace PIPECAD.Infrastructure.Persistence.Entities;

public partial class ProjectFile
{
    public Guid Id { get; set; }

    public Guid ProjectId { get; set; }

    public string FileName { get; set; } = null!;

    public string FileType { get; set; } = null!;

    public string BlobUrl { get; set; } = null!;

    public string BlobName { get; set; } = null!;

    public long FileSize { get; set; }

    public Guid UploadedBy { get; set; }

    public DateTime UploadDate { get; set; }

    public int Version { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime? DeletedAt { get; set; }

    public Guid? DeletedBy { get; set; }

    public virtual User? DeletedByNavigation { get; set; }

    public virtual Project Project { get; set; } = null!;

    public virtual User UploadedByNavigation { get; set; } = null!;
}
