using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PIPECAD.Application.Common.Exceptions;
using PIPECAD.Application.Common.Interfaces;
using PIPECAD.Application.Projects.DTOs;
using PIPECAD.Domain.Enums;

namespace PIPECAD.Application.Projects.Commands;

/// <summary>
/// Command to update a project (Admin, HoD, and Project Lead only)
/// Note: Project Code and Name cannot be modified
/// </summary>
public record UpdateProjectCommand : IRequest<ProjectDto>
{
    public Guid Id { get; init; }
    public string? Client { get; init; }
    public string? Location { get; init; }
    public string? Country { get; init; }
    public string? Description { get; init; }
    public string? Status { get; init; }
    public DateOnly? ProjectStartDate { get; init; }
    public int? ProjectDuration { get; init; }
}

public class UpdateProjectCommandValidator : AbstractValidator<UpdateProjectCommand>
{
    private readonly string[] _validStatuses = { "Active", "Completed", "Archived" };

    public UpdateProjectCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Project ID is required");

        RuleFor(x => x.Client)
            .MaximumLength(256).WithMessage("Client must not exceed 256 characters")
            .When(x => x.Client != null);

        RuleFor(x => x.Location)
            .MaximumLength(256).WithMessage("Location must not exceed 256 characters")
            .When(x => x.Location != null);

        RuleFor(x => x.Country)
            .MaximumLength(100).WithMessage("Country must not exceed 100 characters")
            .When(x => x.Country != null);

        RuleFor(x => x.Status)
            .Must(status => _validStatuses.Contains(status))
            .WithMessage($"Status must be one of: {string.Join(", ", _validStatuses)}")
            .When(x => x.Status != null);
    }
}

public class UpdateProjectCommandHandler : IRequestHandler<UpdateProjectCommand, ProjectDto>
{
    private readonly IApplicationDbContext _context;

    public UpdateProjectCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ProjectDto> Handle(UpdateProjectCommand request, CancellationToken cancellationToken)
    {
        var project = await _context.Projects
            .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

        if (project == null)
        {
            throw new NotFoundException("Project", request.Id);
        }

        // Update only provided fields (Project Code and Name cannot be modified)
        if (request.Client != null)
            project.Client = request.Client;
        if (request.Location != null)
            project.Location = request.Location;
        if (request.Country != null)
            project.Country = request.Country;
        if (request.Description != null)
            project.Description = request.Description;
        if (request.Status != null)
            project.Status = request.Status;
        if (request.ProjectStartDate.HasValue)
            project.ProjectStartDate = request.ProjectStartDate;
        if (request.ProjectDuration.HasValue)
            project.ProjectDuration = request.ProjectDuration;

        project.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        var creator = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == project.CreatedBy, cancellationToken);

        var members = await _context.ProjectMembers
            .Where(pm => pm.ProjectId == request.Id && pm.IsActive)
            .Join(_context.Users, pm => pm.UserId, u => u.Id, (pm, u) => new ProjectMemberDto
            {
                Id = pm.Id,
                UserId = pm.UserId,
                UserName = u.Name,
                UserEmail = u.Email,
                ProjectRole = pm.ProjectRole,
                AssignedDate = pm.AssignedDate,
                IsActive = pm.IsActive
            })
            .ToListAsync(cancellationToken);

        return new ProjectDto
        {
            Id = project.Id,
            ProjectCode = project.ProjectCode,
            ProjectName = project.ProjectName,
            Client = project.Client,
            Location = project.Location,
            Country = project.Country,
            ProjectComplexity = project.ProjectComplexity,
            ProjectStartDate = project.ProjectStartDate,
            ProjectDuration = project.ProjectDuration,
            Status = project.Status,
            Description = project.Description,
            CreatedBy = project.CreatedBy,
            CreatedByName = creator?.Name,
            CreatedDate = project.CreatedDate,
            UpdatedAt = project.UpdatedAt,
            Members = members
        };
    }
}
