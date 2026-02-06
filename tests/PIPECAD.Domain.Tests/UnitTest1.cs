using PIPECAD.Domain.Enums;
using FluentAssertions;

namespace PIPECAD.Domain.Tests;

/// <summary>
/// Phase 1 Domain Tests - User Role Permissions
/// </summary>
public class UserRoleTests
{
    [Fact]
    public void AdminRole_ShouldHaveAllPermissions()
    {
        // Arrange
        var role = UserRole.ADMIN;

        // Assert
        role.CanCreateProject().Should().BeTrue();
        role.CanViewProject().Should().BeTrue();
        role.CanModifyProjectDetails().Should().BeTrue();
        role.CanUploadFiles().Should().BeTrue();
        role.CanDeleteFiles().Should().BeTrue();
        role.CanAssignMembers().Should().BeTrue();
        role.CanManageUsers().Should().BeTrue();
        role.CanManageReferentialData().Should().BeTrue();
    }

    [Fact]
    public void HoDRole_ShouldHaveProjectCreationPermissions()
    {
        // Arrange
        var role = UserRole.HOD;

        // Assert
        role.CanCreateProject().Should().BeTrue();
        role.CanViewProject().Should().BeTrue();
        role.CanModifyProjectDetails().Should().BeTrue();
        role.CanUploadFiles().Should().BeTrue();
        role.CanDeleteFiles().Should().BeTrue();
        role.CanAssignMembers().Should().BeTrue();
        role.CanManageUsers().Should().BeFalse();
        role.CanManageReferentialData().Should().BeFalse();
    }

    [Fact]
    public void ProjectLeadRole_ShouldHaveProjectManagementPermissions()
    {
        // Arrange
        var role = UserRole.PROJECT_LEAD;

        // Assert
        role.CanCreateProject().Should().BeFalse();
        role.CanViewProject().Should().BeTrue();
        role.CanModifyProjectDetails().Should().BeTrue();
        role.CanUploadFiles().Should().BeTrue();
        role.CanDeleteFiles().Should().BeTrue();
        role.CanAssignMembers().Should().BeTrue();
        role.CanManageUsers().Should().BeFalse();
        role.CanManageReferentialData().Should().BeFalse();
    }

    [Fact]
    public void EngineerRole_ShouldHaveFileUploadPermissions()
    {
        // Arrange
        var role = UserRole.ENGINEER;

        // Assert
        role.CanCreateProject().Should().BeFalse();
        role.CanViewProject().Should().BeTrue();
        role.CanModifyProjectDetails().Should().BeFalse();
        role.CanUploadFiles().Should().BeTrue();
        role.CanDeleteFiles().Should().BeFalse();
        role.CanAssignMembers().Should().BeFalse();
        role.CanManageUsers().Should().BeFalse();
        role.CanManageReferentialData().Should().BeFalse();
    }

    [Fact]
    public void DesignerRole_ShouldHaveReadOnlyPermissions()
    {
        // Arrange
        var role = UserRole.DESIGNER;

        // Assert
        role.CanCreateProject().Should().BeFalse();
        role.CanViewProject().Should().BeTrue();
        role.CanModifyProjectDetails().Should().BeFalse();
        role.CanUploadFiles().Should().BeFalse();
        role.CanDeleteFiles().Should().BeFalse();
        role.CanAssignMembers().Should().BeFalse();
        role.CanManageUsers().Should().BeFalse();
        role.CanManageReferentialData().Should().BeFalse();
    }

    [Theory]
    [InlineData("ADMIN", UserRole.ADMIN)]
    [InlineData("admin", UserRole.ADMIN)]
    [InlineData("HOD", UserRole.HOD)]
    [InlineData("hod", UserRole.HOD)]
    [InlineData("PROJECT_LEAD", UserRole.PROJECT_LEAD)]
    [InlineData("ENGINEER", UserRole.ENGINEER)]
    [InlineData("DESIGNER", UserRole.DESIGNER)]
    [InlineData("invalid", UserRole.DESIGNER)] // Default to DESIGNER for invalid roles
    public void FromString_ShouldParseRolesCorrectly(string roleString, UserRole expectedRole)
    {
        // Act
        var result = UserRoleExtensions.FromString(roleString);

        // Assert
        result.Should().Be(expectedRole);
    }

    [Fact]
    public void ToRoleString_ShouldReturnCorrectString()
    {
        // Assert
        UserRole.ADMIN.ToRoleString().Should().Be("ADMIN");
        UserRole.HOD.ToRoleString().Should().Be("HOD");
        UserRole.PROJECT_LEAD.ToRoleString().Should().Be("PROJECT_LEAD");
        UserRole.ENGINEER.ToRoleString().Should().Be("ENGINEER");
        UserRole.DESIGNER.ToRoleString().Should().Be("DESIGNER");
    }
}

/// <summary>
/// Phase 1 Domain Tests - Project Status
/// </summary>
public class ProjectStatusTests
{
    [Theory]
    [InlineData("Active", ProjectStatus.Active)]
    [InlineData("active", ProjectStatus.Active)]
    [InlineData("Completed", ProjectStatus.Completed)]
    [InlineData("Archived", ProjectStatus.Archived)]
    [InlineData("invalid", ProjectStatus.Active)] // Default to Active for invalid status
    public void FromString_ShouldParseStatusCorrectly(string statusString, ProjectStatus expectedStatus)
    {
        // Act
        var result = ProjectStatusExtensions.FromString(statusString);

        // Assert
        result.Should().Be(expectedStatus);
    }

    [Fact]
    public void ToStatusString_ShouldReturnCorrectString()
    {
        // Assert
        ProjectStatus.Active.ToStatusString().Should().Be("Active");
        ProjectStatus.Completed.ToStatusString().Should().Be("Completed");
        ProjectStatus.Archived.ToStatusString().Should().Be("Archived");
    }
}

/// <summary>
/// Phase 1 Domain Tests - Project Role
/// </summary>
public class ProjectRoleTests
{
    [Theory]
    [InlineData("PROJECT_LEAD", ProjectRole.PROJECT_LEAD)]
    [InlineData("ENGINEER", ProjectRole.ENGINEER)]
    [InlineData("DESIGNER", ProjectRole.DESIGNER)]
    [InlineData("invalid", ProjectRole.DESIGNER)] // Default to DESIGNER for invalid roles
    public void FromString_ShouldParseRolesCorrectly(string roleString, ProjectRole expectedRole)
    {
        // Act
        var result = ProjectRoleExtensions.FromString(roleString);

        // Assert
        result.Should().Be(expectedRole);
    }
}
