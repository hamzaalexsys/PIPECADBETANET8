namespace PIPECAD.Application.Projects.DTOs;

/// <summary>
/// Project data transfer object
/// </summary>
public class ProjectDto
{
    public Guid Id { get; set; }
    public string ProjectCode { get; set; } = string.Empty;
    public string ProjectName { get; set; } = string.Empty;
    public string Client { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string? ProjectComplexity { get; set; }
    public DateOnly? ProjectStartDate { get; set; }
    public int? ProjectDuration { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid CreatedBy { get; set; }
    public string? CreatedByName { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public List<ProjectMemberDto> Members { get; set; } = new();
}

/// <summary>
/// Project list item DTO (lighter version for lists)
/// </summary>
public class ProjectListItemDto
{
    public Guid Id { get; set; }
    public string ProjectCode { get; set; } = string.Empty;
    public string ProjectName { get; set; } = string.Empty;
    public string Client { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
}

/// <summary>
/// Project member DTO
/// </summary>
public class ProjectMemberDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string UserEmail { get; set; } = string.Empty;
    public string ProjectRole { get; set; } = string.Empty;
    public DateTime AssignedDate { get; set; }
    public bool IsActive { get; set; }
}

/// <summary>
/// Project file DTO
/// </summary>
public class ProjectFileDto
{
    public Guid Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FileType { get; set; } = string.Empty;
    public string BlobUrl { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public Guid UploadedBy { get; set; }
    public string? UploadedByName { get; set; }
    public DateTime UploadDate { get; set; }
    public int Version { get; set; }
}

/// <summary>
/// DTO for creating a project
/// </summary>
public class CreateProjectDto
{
    public string ProjectCode { get; set; } = string.Empty;
    public string ProjectName { get; set; } = string.Empty;
    public string Client { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateOnly? ProjectStartDate { get; set; }
    public int? ProjectDuration { get; set; }
}

/// <summary>
/// DTO for updating a project
/// </summary>
public class UpdateProjectDto
{
    public string? Client { get; set; }
    public string? Location { get; set; }
    public string? Country { get; set; }
    public string? Description { get; set; }
    public string? Status { get; set; }
    public DateOnly? ProjectStartDate { get; set; }
    public int? ProjectDuration { get; set; }
}

/// <summary>
/// DTO for assigning a member to a project
/// </summary>
public class AssignMemberDto
{
    public Guid UserId { get; set; }
    public string ProjectRole { get; set; } = string.Empty;
}
