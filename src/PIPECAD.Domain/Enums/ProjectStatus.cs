namespace PIPECAD.Domain.Enums;

/// <summary>
/// Project status enumeration
/// </summary>
public enum ProjectStatus
{
    Active = 0,
    Completed = 1,
    Archived = 2
}

public static class ProjectStatusExtensions
{
    public static string ToStatusString(this ProjectStatus status)
    {
        return status.ToString();
    }

    public static ProjectStatus FromString(string status)
    {
        return Enum.TryParse<ProjectStatus>(status, ignoreCase: true, out var result)
            ? result
            : ProjectStatus.Active;
    }
}
