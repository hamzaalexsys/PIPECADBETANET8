using Microsoft.EntityFrameworkCore;

namespace PIPECAD.Application.Common.Interfaces;

/// <summary>
/// Application database context interface - defines all DbSets needed by the application
/// </summary>
public interface IApplicationDbContext
{
    // User Management
    DbSet<UserEntity> Users { get; }
    
    // Project Management
    DbSet<ProjectEntity> Projects { get; }
    DbSet<ProjectMemberEntity> ProjectMembers { get; }
    DbSet<ProjectFileEntity> ProjectFiles { get; }
    
    // Engineering
    DbSet<LineListEntity> LineLists { get; }
    DbSet<CalculationLogEntity> CalculationLogs { get; }
    
    // Referential Data
    DbSet<PipeMaterialEntity> PipeMaterials { get; }
    DbSet<ServiceEntity> Services { get; }
    DbSet<PipingClassEntity> PipingClasses { get; }
    DbSet<PipeDimensionEntity> PipeDimensions { get; }
    DbSet<ASMEStressEntity> ASMEStresses { get; }
    DbSet<QualityFactorEntity> QualityFactors { get; }
    DbSet<ValveTagEntity> ValveTags { get; }
    DbSet<StandardEntity> Standards { get; }
    DbSet<GlobalVariableEntity> GlobalVariables { get; }
    DbSet<PipingStandardsLibraryEntity> PipingStandardsLibraries { get; }
    
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

// Entity interfaces/base classes for the Application layer
// These are minimal definitions that will be implemented in Infrastructure

public class UserEntity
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
}

public class ProjectEntity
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
}

public class ProjectMemberEntity
{
    public Guid Id { get; set; }
    public Guid ProjectId { get; set; }
    public Guid UserId { get; set; }
    public string ProjectRole { get; set; } = null!;
    public DateTime AssignedDate { get; set; }
    public Guid AssignedBy { get; set; }
    public bool IsActive { get; set; }
}

public class ProjectFileEntity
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
}

public class LineListEntity
{
    public Guid Id { get; set; }
    public Guid ProjectId { get; set; }
    public decimal LineSize { get; set; }
    public string ServiceCode { get; set; } = null!;
    public string? Area { get; set; }
    public string? SeqNo { get; set; }
    public string PipeClass { get; set; } = null!;
    public string? Insulation { get; set; }
    public string? Tracing { get; set; }
    public string? Material { get; set; }
    public string? Pid { get; set; }
    public string? FromLocation { get; set; }
    public string? ToLocation { get; set; }
    public string? ServiceDescription { get; set; }
    public decimal? ServiceDensity { get; set; }
    public decimal? OperatingPressure { get; set; }
    public decimal? DesignPressure { get; set; }
    public decimal? OperatingTemp { get; set; }
    public string? Revision { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public Guid CreatedBy { get; set; }
}

public class CalculationLogEntity
{
    public Guid Id { get; set; }
    public Guid ProjectId { get; set; }
    public string ToolId { get; set; } = null!;
    public Guid UserId { get; set; }
    public DateTime ExecutedAt { get; set; }
    public string? InputParams { get; set; }
    public string? OutputFileUrl { get; set; }
    public string Status { get; set; } = null!;
    public string? ErrorMessage { get; set; }
    public int? Duration { get; set; }
}

public class PipeMaterialEntity
{
    public Guid Id { get; set; }
    public string Code { get; set; } = null!;
    public string Specification { get; set; } = null!;
    public string? Grade { get; set; }
    public string Type { get; set; } = null!;
    public decimal Density { get; set; }
    public decimal? YieldStrength { get; set; }
    public decimal? AlphaPerC { get; set; }
    public string? StandardId { get; set; }
    public string? MaterialType { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class ServiceEntity
{
    public Guid Id { get; set; }
    public string ServiceCode { get; set; } = null!;
    public string Description { get; set; } = null!;
    public decimal Density { get; set; }
    public string Toxicity { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class PipingClassEntity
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

public class PipeDimensionEntity
{
    public Guid Id { get; set; }
    public decimal Size { get; set; }
    public decimal Dn { get; set; }
    public decimal? DnImp { get; set; }
    public decimal Od { get; set; }
    public string? ThicknessBySchedule { get; set; }
    public string? StandardId { get; set; }
    public string? MaterialType { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class ASMEStressEntity
{
    public Guid Id { get; set; }
    public string Specification { get; set; } = null!;
    public string Grade { get; set; } = null!;
    public decimal TemperatureF { get; set; }
    public decimal AllowableStress { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class QualityFactorEntity
{
    public Guid Id { get; set; }
    public string Specification { get; set; } = null!;
    public string Type { get; set; } = null!;
    public string? Description { get; set; }
    public decimal EFactor { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class ValveTagEntity
{
    public Guid Id { get; set; }
    public string PipeClass { get; set; } = null!;
    public decimal SizeMin { get; set; }
    public decimal SizeMax { get; set; }
    public string Type { get; set; } = null!;
    public string? Use { get; set; }
    public string ValveTag { get; set; } = null!;
    public string? EndConnection { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class StandardEntity
{
    public Guid Id { get; set; }
    public string StandardId { get; set; } = null!;
    public string StandardName { get; set; } = null!;
    public string? Version { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class GlobalVariableEntity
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

public class PipingStandardsLibraryEntity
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
