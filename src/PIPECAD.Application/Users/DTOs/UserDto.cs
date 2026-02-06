namespace PIPECAD.Application.Users.DTOs;

/// <summary>
/// User data transfer object
/// </summary>
public class UserDto
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool IsSuperUser { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? LastLoginAt { get; set; }
}

/// <summary>
/// User list item DTO (lighter version for lists)
/// </summary>
public class UserListItemDto
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

/// <summary>
/// DTO for updating user details
/// </summary>
public class UpdateUserDto
{
    public string? Name { get; set; }
    public bool? IsActive { get; set; }
}

/// <summary>
/// DTO for assigning role to user
/// </summary>
public class AssignRoleDto
{
    public string Role { get; set; } = string.Empty;
    public bool? IsSuperUser { get; set; }
}
