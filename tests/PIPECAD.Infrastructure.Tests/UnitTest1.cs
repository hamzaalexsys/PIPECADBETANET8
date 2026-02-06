using Microsoft.EntityFrameworkCore;
using PIPECAD.Infrastructure.Persistence;
using PIPECAD.Infrastructure.Persistence.Entities;
using PIPECAD.Infrastructure.Repositories;
using PIPECAD.Application.Common.Interfaces;
using FluentAssertions;

namespace PIPECAD.Infrastructure.Tests;

/// <summary>
/// Phase 1 Infrastructure Tests - Repository Tests
/// </summary>
public class RepositoryTests : IDisposable
{
    private readonly PipecadDbContext _context;
    private readonly Repository<UserEntity> _userRepository;

    public RepositoryTests()
    {
        var options = new DbContextOptionsBuilder<PipecadDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new PipecadDbContext(options);
        _userRepository = new Repository<UserEntity>(_context);
    }

    [Fact]
    public async Task AddAsync_ShouldAddEntity()
    {
        // Arrange
        var user = new UserEntity
        {
            Id = Guid.NewGuid(),
            AzureAdObjectId = "test-object-id",
            Email = "test@example.com",
            Name = "Test User",
            Role = "DESIGNER",
            IsSuperUser = false,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        // Act
        var result = await _userRepository.AddAsync(user);
        await _context.SaveChangesAsync();

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(user.Id);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnEntity_WhenExists()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new UserEntity
        {
            Id = userId,
            AzureAdObjectId = "test-object-id-2",
            Email = "test2@example.com",
            Name = "Test User 2",
            Role = "ENGINEER",
            IsSuperUser = false,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        // Act
        var result = await _userRepository.GetByIdAsync(userId);

        // Assert
        result.Should().NotBeNull();
        result!.Email.Should().Be("test2@example.com");
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenNotExists()
    {
        // Act
        var result = await _userRepository.GetByIdAsync(Guid.NewGuid());

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task FindAsync_ShouldReturnMatchingEntities()
    {
        // Arrange
        var users = new[]
        {
            new UserEntity { Id = Guid.NewGuid(), AzureAdObjectId = "obj1", Email = "admin@test.com", Name = "Admin", Role = "ADMIN", IsActive = true, CreatedAt = DateTime.UtcNow },
            new UserEntity { Id = Guid.NewGuid(), AzureAdObjectId = "obj2", Email = "user1@test.com", Name = "User 1", Role = "DESIGNER", IsActive = true, CreatedAt = DateTime.UtcNow },
            new UserEntity { Id = Guid.NewGuid(), AzureAdObjectId = "obj3", Email = "user2@test.com", Name = "User 2", Role = "DESIGNER", IsActive = true, CreatedAt = DateTime.UtcNow }
        };

        _context.Users.AddRange(users);
        await _context.SaveChangesAsync();

        // Act
        var result = await _userRepository.FindAsync(u => u.Role == "DESIGNER");

        // Assert
        result.Should().HaveCount(2);
        result.All(u => u.Role == "DESIGNER").Should().BeTrue();
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateEntity()
    {
        // Arrange
        var user = new UserEntity
        {
            Id = Guid.NewGuid(),
            AzureAdObjectId = "update-test",
            Email = "update@test.com",
            Name = "Original Name",
            Role = "DESIGNER",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        // Act
        user.Name = "Updated Name";
        user.Role = "ENGINEER";
        await _userRepository.UpdateAsync(user);
        await _context.SaveChangesAsync();

        // Assert
        var updated = await _context.Users.FindAsync(user.Id);
        updated!.Name.Should().Be("Updated Name");
        updated.Role.Should().Be("ENGINEER");
    }

    [Fact]
    public async Task DeleteAsync_ShouldRemoveEntity()
    {
        // Arrange
        var user = new UserEntity
        {
            Id = Guid.NewGuid(),
            AzureAdObjectId = "delete-test",
            Email = "delete@test.com",
            Name = "Delete Me",
            Role = "DESIGNER",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        // Act
        await _userRepository.DeleteAsync(user);
        await _context.SaveChangesAsync();

        // Assert
        var deleted = await _context.Users.FindAsync(user.Id);
        deleted.Should().BeNull();
    }

    [Fact]
    public async Task CountAsync_ShouldReturnCorrectCount()
    {
        // Arrange
        var users = new[]
        {
            new UserEntity { Id = Guid.NewGuid(), AzureAdObjectId = "count1", Email = "count1@test.com", Name = "Count 1", Role = "ADMIN", IsActive = true, CreatedAt = DateTime.UtcNow },
            new UserEntity { Id = Guid.NewGuid(), AzureAdObjectId = "count2", Email = "count2@test.com", Name = "Count 2", Role = "DESIGNER", IsActive = true, CreatedAt = DateTime.UtcNow },
            new UserEntity { Id = Guid.NewGuid(), AzureAdObjectId = "count3", Email = "count3@test.com", Name = "Count 3", Role = "DESIGNER", IsActive = false, CreatedAt = DateTime.UtcNow }
        };

        _context.Users.AddRange(users);
        await _context.SaveChangesAsync();

        // Act
        var totalCount = await _userRepository.CountAsync();
        var activeDesignerCount = await _userRepository.CountAsync(u => u.Role == "DESIGNER" && u.IsActive);

        // Assert
        totalCount.Should().Be(3);
        activeDesignerCount.Should().Be(1);
    }

    [Fact]
    public async Task AnyAsync_ShouldReturnCorrectResult()
    {
        // Arrange
        var user = new UserEntity
        {
            Id = Guid.NewGuid(),
            AzureAdObjectId = "any-test",
            Email = "any@test.com",
            Name = "Any Test",
            Role = "ADMIN",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        // Act & Assert
        (await _userRepository.AnyAsync(u => u.Role == "ADMIN")).Should().BeTrue();
        (await _userRepository.AnyAsync(u => u.Role == "HOD")).Should().BeFalse();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}

/// <summary>
/// Phase 1 Infrastructure Tests - Unit of Work Tests
/// </summary>
public class UnitOfWorkTests : IDisposable
{
    private readonly PipecadDbContext _context;
    private readonly UnitOfWork _unitOfWork;

    public UnitOfWorkTests()
    {
        var options = new DbContextOptionsBuilder<PipecadDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new PipecadDbContext(options);
        _unitOfWork = new UnitOfWork(_context);
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldPersistChanges()
    {
        // Arrange
        var user = new UserEntity
        {
            Id = Guid.NewGuid(),
            AzureAdObjectId = "uow-test",
            Email = "uow@test.com",
            Name = "UoW Test",
            Role = "DESIGNER",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);

        // Act
        var result = await _unitOfWork.SaveChangesAsync();

        // Assert
        result.Should().Be(1);
    }

    public void Dispose()
    {
        _unitOfWork.Dispose();
    }
}
