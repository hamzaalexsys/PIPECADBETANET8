using Microsoft.EntityFrameworkCore;
using PIPECAD.Application.Common.Interfaces;
using PIPECAD.Infrastructure.Persistence.Entities;

namespace PIPECAD.Infrastructure.Persistence;

/// <summary>
/// Adapter that implements IApplicationDbContext using PipecadDbContext
/// Maps between Application entities and Infrastructure entities
/// </summary>
public class ApplicationDbContextAdapter : IApplicationDbContext
{
    private readonly PipecadDbContext _context;

    public ApplicationDbContextAdapter(PipecadDbContext context)
    {
        _context = context;
    }

    // User Management - Map User to UserEntity
    public DbSet<UserEntity> Users => _context.Set<UserEntity>();

    // Project Management
    public DbSet<ProjectEntity> Projects => _context.Set<ProjectEntity>();
    public DbSet<ProjectMemberEntity> ProjectMembers => _context.Set<ProjectMemberEntity>();
    public DbSet<ProjectFileEntity> ProjectFiles => _context.Set<ProjectFileEntity>();

    // Engineering
    public DbSet<LineListEntity> LineLists => _context.Set<LineListEntity>();
    public DbSet<CalculationLogEntity> CalculationLogs => _context.Set<CalculationLogEntity>();

    // Referential Data
    public DbSet<PipeMaterialEntity> PipeMaterials => _context.Set<PipeMaterialEntity>();
    public DbSet<ServiceEntity> Services => _context.Set<ServiceEntity>();
    public DbSet<PipingClassEntity> PipingClasses => _context.Set<PipingClassEntity>();
    public DbSet<PipeDimensionEntity> PipeDimensions => _context.Set<PipeDimensionEntity>();
    public DbSet<ASMEStressEntity> ASMEStresses => _context.Set<ASMEStressEntity>();
    public DbSet<QualityFactorEntity> QualityFactors => _context.Set<QualityFactorEntity>();
    public DbSet<ValveTagEntity> ValveTags => _context.Set<ValveTagEntity>();
    public DbSet<StandardEntity> Standards => _context.Set<StandardEntity>();
    public DbSet<GlobalVariableEntity> GlobalVariables => _context.Set<GlobalVariableEntity>();
    public DbSet<PipingStandardsLibraryEntity> PipingStandardsLibraries => _context.Set<PipingStandardsLibraryEntity>();

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}
