using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PIPECAD.Application.Common.Exceptions;
using PIPECAD.Application.Common.Interfaces;
using PIPECAD.Application.Users.DTOs;
using PIPECAD.Domain.Enums;

namespace PIPECAD.Application.Users.Commands;

/// <summary>
/// Command to assign a role to a user (Admin only)
/// </summary>
public record AssignRoleCommand : IRequest<UserDto>
{
    public Guid UserId { get; init; }
    public string Role { get; init; } = string.Empty;
    public bool? IsSuperUser { get; init; }
}

public class AssignRoleCommandValidator : AbstractValidator<AssignRoleCommand>
{
    private readonly string[] _validRoles = { "ADMIN", "HOD", "PROJECT_LEAD", "ENGINEER", "DESIGNER" };

    public AssignRoleCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("User ID is required");

        RuleFor(x => x.Role)
            .NotEmpty().WithMessage("Role is required")
            .Must(role => _validRoles.Contains(role.ToUpperInvariant()))
            .WithMessage($"Role must be one of: {string.Join(", ", _validRoles)}");
    }
}

public class AssignRoleCommandHandler : IRequestHandler<AssignRoleCommand, UserDto>
{
    private readonly IApplicationDbContext _context;

    public AssignRoleCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<UserDto> Handle(AssignRoleCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);

        if (user == null)
        {
            throw new NotFoundException("User", request.UserId);
        }

        // Parse and validate the role
        var newRole = UserRoleExtensions.FromString(request.Role);
        user.Role = newRole.ToString();

        if (request.IsSuperUser.HasValue)
        {
            user.IsSuperUser = request.IsSuperUser.Value;
        }

        user.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return new UserDto
        {
            Id = user.Id,
            Email = user.Email,
            Name = user.Name,
            Role = user.Role,
            IsSuperUser = user.IsSuperUser,
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt,
            UpdatedAt = user.UpdatedAt,
            LastLoginAt = user.LastLoginAt
        };
    }
}
