using System;
using System.Collections.Generic;

namespace PIPECAD.Infrastructure.Persistence.Entities;

public partial class Project
{
    public Guid Id { get; set; }

    public string ProjectCode { get; set; } = null!;

    public string ProjectName { get; set; } = null!;

    public string Client { get; set; } = null!;

    public string Location { get; set; } = null!;

    public string Country { get; set; } = null!;

    public string? ProjectComplexity { get; set; }

    public DateOnly? ProjectStartDate { get; set; }

    public int? ProjectDuration { get; set; }

    public string Status { get; set; } = null!;

    public string? Description { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<CalculationLog> CalculationLogs { get; set; } = new List<CalculationLog>();

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual ICollection<LineList> LineLists { get; set; } = new List<LineList>();

    public virtual ICollection<ProjectFile> ProjectFiles { get; set; } = new List<ProjectFile>();

    public virtual ICollection<ProjectMember> ProjectMembers { get; set; } = new List<ProjectMember>();
}
