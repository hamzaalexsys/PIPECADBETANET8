namespace PIPECAD.Domain.Enums;

/// <summary>
/// User roles for the PIPECAD application
/// </summary>
public enum UserRole
{
    /// <summary>
    /// Read-only access to project data and files
    /// </summary>
    DESIGNER = 0,

    /// <summary>
    /// Upload/modify files, execute tools, view project data
    /// </summary>
    ENGINEER = 1,

    /// <summary>
    /// Modify project details (except name/code), manage project files, full tool access
    /// </summary>
    PROJECT_LEAD = 2,

    /// <summary>
    /// Create projects, full project access, assign project members
    /// </summary>
    HOD = 3,

    /// <summary>
    /// Full platform access, user management, referential data management, assign HoD role
    /// </summary>
    ADMIN = 4
}

public static class UserRoleExtensions
{
    public static string ToRoleString(this UserRole role)
    {
        return role.ToString();
    }

    public static UserRole FromString(string role)
    {
        return Enum.TryParse<UserRole>(role, ignoreCase: true, out var result) 
            ? result 
            : UserRole.DESIGNER;
    }

    public static bool CanCreateProject(this UserRole role)
    {
        return role == UserRole.ADMIN || role == UserRole.HOD;
    }

    public static bool CanViewProject(this UserRole role)
    {
        return true; // All roles can view if they are a member
    }

    public static bool CanModifyProjectDetails(this UserRole role)
    {
        return role == UserRole.ADMIN || role == UserRole.HOD || role == UserRole.PROJECT_LEAD;
    }

    public static bool CanUploadFiles(this UserRole role)
    {
        return role == UserRole.ADMIN || role == UserRole.HOD || 
               role == UserRole.PROJECT_LEAD || role == UserRole.ENGINEER;
    }

    public static bool CanDeleteFiles(this UserRole role)
    {
        return role == UserRole.ADMIN || role == UserRole.HOD || role == UserRole.PROJECT_LEAD;
    }

    public static bool CanAssignMembers(this UserRole role)
    {
        return role == UserRole.ADMIN || role == UserRole.HOD || role == UserRole.PROJECT_LEAD;
    }

    public static bool CanManageUsers(this UserRole role)
    {
        return role == UserRole.ADMIN;
    }

    public static bool CanManageReferentialData(this UserRole role)
    {
        return role == UserRole.ADMIN;
    }
}
