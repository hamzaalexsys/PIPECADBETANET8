using System;
using System.Collections.Generic;

namespace PIPECAD.Infrastructure.Persistence.Entities;

public partial class ProjectMember
{
    public Guid Id { get; set; }

    public Guid ProjectId { get; set; }

    public Guid UserId { get; set; }

    public string ProjectRole { get; set; } = null!;

    public DateTime AssignedDate { get; set; }

    public Guid AssignedBy { get; set; }

    public bool IsActive { get; set; }

    public virtual User AssignedByNavigation { get; set; } = null!;

    public virtual Project Project { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
