namespace PIPECAD.Domain.Enums;

/// <summary>
/// Project-specific roles for team members
/// </summary>
public enum ProjectRole
{
    DESIGNER = 0,
    ENGINEER = 1,
    PROJECT_LEAD = 2
}

public static class ProjectRoleExtensions
{
    public static string ToRoleString(this ProjectRole role)
    {
        return role.ToString();
    }

    public static ProjectRole FromString(string role)
    {
        return Enum.TryParse<ProjectRole>(role, ignoreCase: true, out var result)
            ? result
            : ProjectRole.DESIGNER;
    }
}
