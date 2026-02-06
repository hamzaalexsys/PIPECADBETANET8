using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PIPECAD.Application.Common.Exceptions;
using PIPECAD.Application.Common.Interfaces;
using PIPECAD.Application.Projects.DTOs;
using PIPECAD.Domain.Enums;
using PIPECAD.Domain.Interfaces;

namespace PIPECAD.Application.Projects.Commands;

/// <summary>
/// Command to assign a member to a project (Admin, HoD, and Project Lead only)
/// </summary>
public record AssignMemberCommand : IRequest<ProjectMemberDto>
{
    public Guid ProjectId { get; init; }
    public Guid UserId { get; init; }
    public string ProjectRole { get; init; } = string.Empty;
}

public class AssignMemberCommandValidator : AbstractValidator<AssignMemberCommand>
{
    private readonly string[] _validRoles = { "PROJECT_LEAD", "ENGINEER", "DESIGNER" };

    public AssignMemberCommandValidator()
    {
        RuleFor(x => x.ProjectId)
            .NotEmpty().WithMessage("Project ID is required");

        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("User ID is required");

        RuleFor(x => x.ProjectRole)
            .NotEmpty().WithMessage("Project role is required")
            .Must(role => _validRoles.Contains(role.ToUpperInvariant()))
            .WithMessage($"Project role must be one of: {string.Join(", ", _validRoles)}");
    }
}

public class AssignMemberCommandHandler : IRequestHandler<AssignMemberCommand, ProjectMemberDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public AssignMemberCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ProjectMemberDto> Handle(AssignMemberCommand request, CancellationToken cancellationToken)
    {
        // Verify project exists
        var projectExists = await _context.Projects
            .AnyAsync(p => p.Id == request.ProjectId, cancellationToken);

        if (!projectExists)
        {
            throw new NotFoundException("Project", request.ProjectId);
        }

        // Verify user exists
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);

        if (user == null)
        {
            throw new NotFoundException("User", request.UserId);
        }

        // Check if member already exists
        var existingMember = await _context.ProjectMembers
            .FirstOrDefaultAsync(pm => pm.ProjectId == request.ProjectId && pm.UserId == request.UserId, cancellationToken);

        var currentUserId = _currentUserService.UserId 
            ?? throw new UnauthorizedException("User not authenticated");

        if (existingMember != null)
        {
            // Update existing member
            existingMember.ProjectRole = request.ProjectRole.ToUpperInvariant();
            existingMember.IsActive = true;
            existingMember.AssignedDate = DateTime.UtcNow;
            existingMember.AssignedBy = currentUserId;
        }
        else
        {
            // Create new member
            existingMember = new ProjectMemberEntity
            {
                Id = Guid.NewGuid(),
                ProjectId = request.ProjectId,
                UserId = request.UserId,
                ProjectRole = request.ProjectRole.ToUpperInvariant(),
                AssignedDate = DateTime.UtcNow,
                AssignedBy = currentUserId,
                IsActive = true
            };

            _context.ProjectMembers.Add(existingMember);
        }

        await _context.SaveChangesAsync(cancellationToken);

        return new ProjectMemberDto
        {
            Id = existingMember.Id,
            UserId = user.Id,
            UserName = user.Name,
            UserEmail = user.Email,
            ProjectRole = existingMember.ProjectRole,
            AssignedDate = existingMember.AssignedDate,
            IsActive = existingMember.IsActive
        };
    }
}
