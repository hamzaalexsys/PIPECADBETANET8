using System;
using System.Collections.Generic;

namespace PIPECAD.Infrastructure.Persistence.Entities;

public partial class User
{
    public Guid Id { get; set; }

    public string AzureAdObjectId { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string Role { get; set; } = null!;

    public bool IsSuperUser { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public DateTime? LastLoginAt { get; set; }

    public virtual ICollection<CalculationLog> CalculationLogs { get; set; } = new List<CalculationLog>();

    public virtual ICollection<LineList> LineLists { get; set; } = new List<LineList>();

    public virtual ICollection<ProjectFile> ProjectFileDeletedByNavigations { get; set; } = new List<ProjectFile>();

    public virtual ICollection<ProjectFile> ProjectFileUploadedByNavigations { get; set; } = new List<ProjectFile>();

    public virtual ICollection<ProjectMember> ProjectMemberAssignedByNavigations { get; set; } = new List<ProjectMember>();

    public virtual ICollection<ProjectMember> ProjectMemberUsers { get; set; } = new List<ProjectMember>();

    public virtual ICollection<Project> Projects { get; set; } = new List<Project>();
}
