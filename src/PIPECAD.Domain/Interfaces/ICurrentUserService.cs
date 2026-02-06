using PIPECAD.Domain.Enums;

namespace PIPECAD.Domain.Interfaces;

/// <summary>
/// Service to get current authenticated user information
/// </summary>
public interface ICurrentUserService
{
    /// <summary>
    /// Current user's ID
    /// </summary>
    Guid? UserId { get; }

    /// <summary>
    /// Current user's Azure AD Object ID
    /// </summary>
    string? AzureAdObjectId { get; }

    /// <summary>
    /// Current user's email
    /// </summary>
    string? Email { get; }

    /// <summary>
    /// Current user's name
    /// </summary>
    string? Name { get; }

    /// <summary>
    /// Current user's role
    /// </summary>
    UserRole? Role { get; }

    /// <summary>
    /// Whether the current user is a super user
    /// </summary>
    bool IsSuperUser { get; }

    /// <summary>
    /// Whether there is an authenticated user
    /// </summary>
    bool IsAuthenticated { get; }
}
