using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PIPECAD.Application.Common.Interfaces;
using PIPECAD.Domain.Enums;
using PIPECAD.Domain.Interfaces;

namespace PIPECAD.API.Controllers;

/// <summary>
/// Authentication controller for user login and profile management
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        IApplicationDbContext context,
        ICurrentUserService currentUserService,
        ILogger<AuthController> logger)
    {
        _context = context;
        _currentUserService = currentUserService;
        _logger = logger;
    }

    /// <summary>
    /// Get current user profile or create if first login
    /// </summary>
    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<UserProfileDto>> GetCurrentUser(CancellationToken cancellationToken)
    {
        var azureAdObjectId = _currentUserService.AzureAdObjectId;
        var email = _currentUserService.Email;
        var name = _currentUserService.Name;

        if (string.IsNullOrEmpty(azureAdObjectId))
        {
            _logger.LogWarning("Azure AD Object ID not found in claims");
            return Unauthorized(new { Message = "Invalid token: Azure AD Object ID not found" });
        }

        // Find or create user
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.AzureAdObjectId == azureAdObjectId, cancellationToken);

        if (user == null)
        {
            // Create new user on first login
            user = new UserEntity
            {
                Id = Guid.NewGuid(),
                AzureAdObjectId = azureAdObjectId,
                Email = email ?? $"{azureAdObjectId}@unknown.com",
                Name = name ?? "Unknown User",
                Role = UserRole.DESIGNER.ToString(),
                IsSuperUser = false,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                LastLoginAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("New user created: {Email} with ID {UserId}", user.Email, user.Id);
        }
        else
        {
            // Update last login
            user.LastLoginAt = DateTime.UtcNow;
            if (!string.IsNullOrEmpty(email) && user.Email != email)
            {
                user.Email = email;
            }
            if (!string.IsNullOrEmpty(name) && user.Name != name)
            {
                user.Name = name;
            }
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("User logged in: {Email} with ID {UserId}", user.Email, user.Id);
        }

        return Ok(new UserProfileDto
        {
            Id = user.Id,
            Email = user.Email,
            Name = user.Name,
            Role = user.Role,
            IsSuperUser = user.IsSuperUser,
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt,
            LastLoginAt = user.LastLoginAt
        });
    }

    /// <summary>
    /// Check if user is authenticated (for testing)
    /// </summary>
    [HttpGet("check")]
    [Authorize]
    public ActionResult<object> CheckAuth()
    {
        return Ok(new
        {
            IsAuthenticated = _currentUserService.IsAuthenticated,
            AzureAdObjectId = _currentUserService.AzureAdObjectId,
            Email = _currentUserService.Email,
            Name = _currentUserService.Name
        });
    }
}

public class UserProfileDto
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool IsSuperUser { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? LastLoginAt { get; set; }
}
