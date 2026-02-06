using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using PIPECAD.Domain.Enums;
using PIPECAD.Domain.Interfaces;

namespace PIPECAD.Infrastructure.Services;

/// <summary>
/// Service to get current authenticated user information from HTTP context
/// </summary>
public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid? UserId
    {
        get
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirstValue("UserId");
            return Guid.TryParse(userIdClaim, out var userId) ? userId : null;
        }
    }

    public string? AzureAdObjectId => 
        _httpContextAccessor.HttpContext?.User?.FindFirstValue("http://schemas.microsoft.com/identity/claims/objectidentifier") ??
        _httpContextAccessor.HttpContext?.User?.FindFirstValue("oid");

    public string? Email => 
        _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Email) ??
        _httpContextAccessor.HttpContext?.User?.FindFirstValue("preferred_username");

    public string? Name => 
        _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Name) ??
        _httpContextAccessor.HttpContext?.User?.FindFirstValue("name");

    public UserRole? Role
    {
        get
        {
            var roleClaim = _httpContextAccessor.HttpContext?.User?.FindFirstValue("Role") ??
                           _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Role);
            return roleClaim != null ? UserRoleExtensions.FromString(roleClaim) : null;
        }
    }

    public bool IsSuperUser
    {
        get
        {
            var superUserClaim = _httpContextAccessor.HttpContext?.User?.FindFirstValue("IsSuperUser");
            return bool.TryParse(superUserClaim, out var isSuperUser) && isSuperUser;
        }
    }

    public bool IsAuthenticated => 
        _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;
}
