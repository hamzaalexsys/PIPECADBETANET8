using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PIPECAD.Application.Users.Commands;
using PIPECAD.Application.Users.DTOs;
using PIPECAD.Application.Users.Queries;
using PIPECAD.Domain.Enums;
using PIPECAD.Domain.Interfaces;

namespace PIPECAD.API.Controllers;

/// <summary>
/// User management controller
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger<UsersController> _logger;

    public UsersController(
        IMediator mediator,
        ICurrentUserService currentUserService,
        ILogger<UsersController> logger)
    {
        _mediator = mediator;
        _currentUserService = currentUserService;
        _logger = logger;
    }

    /// <summary>
    /// Get all users (Admin only)
    /// </summary>
    /// <param name="role">Filter by role</param>
    /// <param name="isActive">Filter by active status</param>
    [HttpGet]
    public async Task<ActionResult<List<UserListItemDto>>> GetAll(
        [FromQuery] string? role = null,
        [FromQuery] bool? isActive = null,
        CancellationToken cancellationToken = default)
    {
        // Check if current user is Admin
        var currentUserRole = _currentUserService.Role;
        if (currentUserRole == null || !currentUserRole.Value.CanManageUsers())
        {
            return Forbid();
        }

        var query = new GetAllUsersQuery
        {
            Role = role,
            IsActive = isActive
        };

        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Get user by ID
    /// </summary>
    /// <param name="id">User ID</param>
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<UserDto>> GetById(Guid id, CancellationToken cancellationToken = default)
    {
        // Users can view their own profile, Admins can view any
        var currentUserId = _currentUserService.UserId;
        var currentUserRole = _currentUserService.Role;

        if (currentUserId != id && (currentUserRole == null || !currentUserRole.Value.CanManageUsers()))
        {
            return Forbid();
        }

        var result = await _mediator.Send(new GetUserByIdQuery(id), cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Update user details
    /// </summary>
    /// <param name="id">User ID</param>
    /// <param name="request">Update data</param>
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<UserDto>> Update(
        Guid id,
        [FromBody] UpdateUserDto request,
        CancellationToken cancellationToken = default)
    {
        // Users can update their own profile (except IsActive), Admins can update any
        var currentUserId = _currentUserService.UserId;
        var currentUserRole = _currentUserService.Role;

        if (currentUserId != id && (currentUserRole == null || !currentUserRole.Value.CanManageUsers()))
        {
            return Forbid();
        }

        // Non-admins cannot change IsActive
        if (currentUserRole == null || !currentUserRole.Value.CanManageUsers())
        {
            request.IsActive = null;
        }

        var command = new UpdateUserCommand
        {
            Id = id,
            Name = request.Name,
            IsActive = request.IsActive
        };

        var result = await _mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Assign role to user (Admin only)
    /// </summary>
    /// <param name="id">User ID</param>
    /// <param name="request">Role assignment data</param>
    [HttpPut("{id:guid}/role")]
    public async Task<ActionResult<UserDto>> AssignRole(
        Guid id,
        [FromBody] AssignRoleDto request,
        CancellationToken cancellationToken = default)
    {
        // Only Admins can assign roles
        var currentUserRole = _currentUserService.Role;
        if (currentUserRole == null || !currentUserRole.Value.CanManageUsers())
        {
            return Forbid();
        }

        var command = new AssignRoleCommand
        {
            UserId = id,
            Role = request.Role,
            IsSuperUser = request.IsSuperUser
        };

        var result = await _mediator.Send(command, cancellationToken);
        
        _logger.LogInformation("Role assigned to user {UserId}: {Role} (SuperUser: {IsSuperUser})",
            id, request.Role, request.IsSuperUser);
        
        return Ok(result);
    }

    /// <summary>
    /// Deactivate user (Admin only)
    /// </summary>
    /// <param name="id">User ID</param>
    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Deactivate(Guid id, CancellationToken cancellationToken = default)
    {
        // Only Admins can deactivate users
        var currentUserRole = _currentUserService.Role;
        if (currentUserRole == null || !currentUserRole.Value.CanManageUsers())
        {
            return Forbid();
        }

        // Prevent self-deactivation
        if (_currentUserService.UserId == id)
        {
            return BadRequest(new { Message = "You cannot deactivate your own account" });
        }

        var result = await _mediator.Send(new DeactivateUserCommand(id), cancellationToken);
        
        if (result.Succeeded)
        {
            _logger.LogInformation("User {UserId} deactivated by admin", id);
            return NoContent();
        }

        return BadRequest(result.Errors);
    }
}
