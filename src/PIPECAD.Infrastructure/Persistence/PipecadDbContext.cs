using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using PIPECAD.Application.Common.Interfaces;
using PIPECAD.Infrastructure.Persistence.Entities;

namespace PIPECAD.Infrastructure.Persistence;

public partial class PipecadDbContext : DbContext, IApplicationDbContext
{
    public PipecadDbContext(DbContextOptions<PipecadDbContext> options)
        : base(options)
    {
    }

    // IApplicationDbContext implementation - expose Application entities only
    public DbSet<UserEntity> Users => Set<UserEntity>();
    public DbSet<ProjectEntity> Projects => Set<ProjectEntity>();
    public DbSet<ProjectMemberEntity> ProjectMembers => Set<ProjectMemberEntity>();
    public DbSet<ProjectFileEntity> ProjectFiles => Set<ProjectFileEntity>();
    public DbSet<LineListEntity> LineLists => Set<LineListEntity>();
    public DbSet<CalculationLogEntity> CalculationLogs => Set<CalculationLogEntity>();
    public DbSet<PipeMaterialEntity> PipeMaterials => Set<PipeMaterialEntity>();
    public DbSet<ServiceEntity> Services => Set<ServiceEntity>();
    public DbSet<PipingClassEntity> PipingClasses => Set<PipingClassEntity>();
    public DbSet<PipeDimensionEntity> PipeDimensions => Set<PipeDimensionEntity>();
    public DbSet<ASMEStressEntity> ASMEStresses => Set<ASMEStressEntity>();
    public DbSet<QualityFactorEntity> QualityFactors => Set<QualityFactorEntity>();
    public DbSet<ValveTagEntity> ValveTags => Set<ValveTagEntity>();
    public DbSet<StandardEntity> Standards => Set<StandardEntity>();
    public DbSet<GlobalVariableEntity> GlobalVariables => Set<GlobalVariableEntity>();
    public DbSet<PipingStandardsLibraryEntity> PipingStandardsLibraries => Set<PipingStandardsLibraryEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Map UserEntity to Users table
        modelBuilder.Entity<UserEntity>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.AzureAdObjectId).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Email).HasMaxLength(256).IsRequired();
            entity.Property(e => e.Name).HasMaxLength(256).IsRequired();
            entity.Property(e => e.Role).HasMaxLength(50).HasDefaultValue("DESIGNER");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasIndex(e => e.AzureAdObjectId).IsUnique();
            entity.HasIndex(e => e.Role);
        });

        // Map ProjectEntity to Projects table
        modelBuilder.Entity<ProjectEntity>(entity =>
        {
            entity.ToTable("Projects");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.ProjectCode).HasMaxLength(50).IsRequired();
            entity.Property(e => e.ProjectName).HasMaxLength(256).IsRequired();
            entity.Property(e => e.Client).HasMaxLength(256).IsRequired();
            entity.Property(e => e.Location).HasMaxLength(256).IsRequired();
            entity.Property(e => e.Country).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Status).HasMaxLength(50).HasDefaultValue("Active");
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getutcdate())");
            entity.HasIndex(e => e.ProjectCode).IsUnique();
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.CreatedBy);
        });

        // Map ProjectMemberEntity to ProjectMembers table
        modelBuilder.Entity<ProjectMemberEntity>(entity =>
        {
            entity.ToTable("ProjectMembers");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.ProjectRole).HasMaxLength(50).IsRequired();
            entity.Property(e => e.AssignedDate).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.HasIndex(e => new { e.ProjectId, e.UserId }).IsUnique();
            entity.HasIndex(e => e.ProjectId);
            entity.HasIndex(e => e.UserId);
        });

        // Map ProjectFileEntity to ProjectFiles table
        modelBuilder.Entity<ProjectFileEntity>(entity =>
        {
            entity.ToTable("ProjectFiles");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.FileName).HasMaxLength(500).IsRequired();
            entity.Property(e => e.FileType).HasMaxLength(100).IsRequired();
            entity.Property(e => e.BlobUrl).HasMaxLength(2000).IsRequired();
            entity.Property(e => e.BlobName).HasMaxLength(500).IsRequired();
            entity.Property(e => e.UploadDate).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.Version).HasDefaultValue(1);
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
            entity.HasIndex(e => e.ProjectId);
            entity.HasIndex(e => e.UploadedBy);
        });

        // Map LineListEntity to LineLists table
        modelBuilder.Entity<LineListEntity>(entity =>
        {
            entity.ToTable("LineLists");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.LineSize).HasColumnType("decimal(10, 4)");
            entity.Property(e => e.ServiceCode).HasMaxLength(50).IsRequired();
            entity.Property(e => e.PipeClass).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Pid).HasColumnName("PID").HasMaxLength(100);
            entity.Property(e => e.Area).HasMaxLength(100);
            entity.Property(e => e.SeqNo).HasMaxLength(50);
            entity.Property(e => e.FromLocation).HasMaxLength(256);
            entity.Property(e => e.ToLocation).HasMaxLength(256);
            entity.Property(e => e.ServiceDescription).HasMaxLength(500);
            entity.Property(e => e.ServiceDensity).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.OperatingPressure).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.DesignPressure).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.OperatingTemp).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.HasIndex(e => e.ProjectId);
            entity.HasIndex(e => e.ServiceCode);
            entity.HasIndex(e => e.PipeClass);
        });

        // Map CalculationLogEntity to CalculationLogs table
        modelBuilder.Entity<CalculationLogEntity>(entity =>
        {
            entity.ToTable("CalculationLogs");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.ToolId).HasMaxLength(100).IsRequired();
            entity.Property(e => e.ExecutedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.OutputFileUrl).HasMaxLength(2000);
            entity.Property(e => e.Status).HasMaxLength(50).HasDefaultValue("Completed");
            entity.HasIndex(e => e.ProjectId);
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.ToolId);
            entity.HasIndex(e => e.ExecutedAt);
        });

        // Map PipeMaterialEntity to PipeMaterials table
        modelBuilder.Entity<PipeMaterialEntity>(entity =>
        {
            entity.ToTable("PipeMaterials");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.Code).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Specification).HasMaxLength(256).IsRequired();
            entity.Property(e => e.Grade).HasMaxLength(50);
            entity.Property(e => e.Type).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Density).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.YieldStrength).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.AlphaPerC).HasColumnType("decimal(18, 8)");
            entity.Property(e => e.StandardId).HasMaxLength(50);
            entity.Property(e => e.MaterialType).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.HasIndex(e => e.Code);
            entity.HasIndex(e => e.Specification);
        });

        // Map ServiceEntity to Services table
        modelBuilder.Entity<ServiceEntity>(entity =>
        {
            entity.ToTable("Services");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.ServiceCode).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(500).IsRequired();
            entity.Property(e => e.Density).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.Toxicity).HasMaxLength(50).HasDefaultValue("Non-Toxic");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.HasIndex(e => e.ServiceCode).IsUnique();
        });

        // Map PipingClassEntity to PipingClasses table
        modelBuilder.Entity<PipingClassEntity>(entity =>
        {
            entity.ToTable("PipingClasses");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.Code).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(500).IsRequired();
            entity.Property(e => e.PipeMaterial).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Grade).HasMaxLength(50);
            entity.Property(e => e.Rating).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Schedule).HasMaxLength(50).IsRequired();
            entity.Property(e => e.SizeMin).HasColumnType("decimal(10, 4)");
            entity.Property(e => e.SizeMax).HasColumnType("decimal(10, 4)");
            entity.Property(e => e.Type).HasMaxLength(100);
            entity.Property(e => e.EndConnection).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.HasIndex(e => e.Code).IsUnique();
            entity.HasIndex(e => e.PipeMaterial);
        });

        // Map PipeDimensionEntity to PipeDimensions table
        modelBuilder.Entity<PipeDimensionEntity>(entity =>
        {
            entity.ToTable("PipeDimensions");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.Size).HasColumnType("decimal(10, 4)");
            entity.Property(e => e.Dn).HasColumnName("DN").HasColumnType("decimal(10, 4)");
            entity.Property(e => e.DnImp).HasColumnName("DNImp").HasColumnType("decimal(10, 4)");
            entity.Property(e => e.Od).HasColumnName("OD").HasColumnType("decimal(18, 6)");
            entity.Property(e => e.StandardId).HasMaxLength(50);
            entity.Property(e => e.MaterialType).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.HasIndex(e => e.Size);
            entity.HasIndex(e => e.Dn);
        });

        // Map ASMEStressEntity to ASMEStress table
        modelBuilder.Entity<ASMEStressEntity>(entity =>
        {
            entity.ToTable("ASMEStress");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.Specification).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Grade).HasMaxLength(50).IsRequired();
            entity.Property(e => e.TemperatureF).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.AllowableStress).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.HasIndex(e => e.Specification);
            entity.HasIndex(e => e.Grade);
            entity.HasIndex(e => e.TemperatureF);
        });

        // Map QualityFactorEntity to QualityFactors table
        modelBuilder.Entity<QualityFactorEntity>(entity =>
        {
            entity.ToTable("QualityFactors");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.Specification).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Type).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.EFactor).HasColumnName("EFactor").HasColumnType("decimal(10, 4)");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.HasIndex(e => e.Specification);
            entity.HasIndex(e => e.Type);
        });

        // Map ValveTagEntity to ValveTags table
        modelBuilder.Entity<ValveTagEntity>(entity =>
        {
            entity.ToTable("ValveTags");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.PipeClass).HasMaxLength(50).IsRequired();
            entity.Property(e => e.SizeMin).HasColumnType("decimal(10, 4)");
            entity.Property(e => e.SizeMax).HasColumnType("decimal(10, 4)");
            entity.Property(e => e.Type).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Use).HasMaxLength(256);
            entity.Property(e => e.ValveTag).HasColumnName("ValveTag").HasMaxLength(100).IsRequired();
            entity.Property(e => e.EndConnection).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.HasIndex(e => e.PipeClass);
            entity.HasIndex(e => e.ValveTag);
        });

        // Map StandardEntity to Standards table
        modelBuilder.Entity<StandardEntity>(entity =>
        {
            entity.ToTable("Standards");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.StandardId).HasColumnName("StandardId").HasMaxLength(50).IsRequired();
            entity.Property(e => e.StandardName).HasMaxLength(256).IsRequired();
            entity.Property(e => e.Version).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.HasIndex(e => e.StandardId).IsUnique();
        });

        // Map GlobalVariableEntity to GlobalVariables table
        modelBuilder.Entity<GlobalVariableEntity>(entity =>
        {
            entity.ToTable("GlobalVariables");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Unit).HasMaxLength(50);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.HasIndex(e => e.Name).IsUnique();
        });

        // Map PipingStandardsLibraryEntity to PipingStandardsLibrary table
        modelBuilder.Entity<PipingStandardsLibraryEntity>(entity =>
        {
            entity.ToTable("PipingStandardsLibrary");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.Title).HasMaxLength(500).IsRequired();
            entity.Property(e => e.StandardLevel).HasMaxLength(100);
            entity.Property(e => e.MainCategory).HasMaxLength(200);
            entity.Property(e => e.SubCategory).HasMaxLength(200);
            entity.Property(e => e.File).HasMaxLength(500);
            entity.Property(e => e.BlobUrl).HasMaxLength(2000);
            entity.Property(e => e.Version).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.HasIndex(e => e.Title);
            entity.HasIndex(e => e.MainCategory);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
