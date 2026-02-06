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
/// Command to create a new project (Admin and HoD only)
/// </summary>
public record CreateProjectCommand : IRequest<ProjectDto>
{
    public string ProjectCode { get; init; } = string.Empty;
    public string ProjectName { get; init; } = string.Empty;
    public string Client { get; init; } = string.Empty;
    public string Location { get; init; } = string.Empty;
    public string Country { get; init; } = string.Empty;
    public string? Description { get; init; }
    public DateOnly? ProjectStartDate { get; init; }
    public int? ProjectDuration { get; init; }
}

public class CreateProjectCommandValidator : AbstractValidator<CreateProjectCommand>
{
    public CreateProjectCommandValidator()
    {
        RuleFor(x => x.ProjectCode)
            .NotEmpty().WithMessage("Project code is required")
            .MaximumLength(50).WithMessage("Project code must not exceed 50 characters");

        RuleFor(x => x.ProjectName)
            .NotEmpty().WithMessage("Project name is required")
            .MaximumLength(256).WithMessage("Project name must not exceed 256 characters");

        RuleFor(x => x.Client)
            .NotEmpty().WithMessage("Client is required")
            .MaximumLength(256).WithMessage("Client must not exceed 256 characters");

        RuleFor(x => x.Location)
            .NotEmpty().WithMessage("Location is required")
            .MaximumLength(256).WithMessage("Location must not exceed 256 characters");

        RuleFor(x => x.Country)
            .NotEmpty().WithMessage("Country is required")
            .MaximumLength(100).WithMessage("Country must not exceed 100 characters");
    }
}

public class CreateProjectCommandHandler : IRequestHandler<CreateProjectCommand, ProjectDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public CreateProjectCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ProjectDto> Handle(CreateProjectCommand request, CancellationToken cancellationToken)
    {
        // Check if project code already exists
        var codeExists = await _context.Projects
            .AnyAsync(p => p.ProjectCode == request.ProjectCode, cancellationToken);

        if (codeExists)
        {
            throw new InvalidOperationException($"Project with code '{request.ProjectCode}' already exists");
        }

        var userId = _currentUserService.UserId 
            ?? throw new UnauthorizedException("User not authenticated");

        var project = new ProjectEntity
        {
            Id = Guid.NewGuid(),
            ProjectCode = request.ProjectCode,
            ProjectName = request.ProjectName,
            Client = request.Client,
            Location = request.Location,
            Country = request.Country,
            Description = request.Description,
            ProjectStartDate = request.ProjectStartDate,
            ProjectDuration = request.ProjectDuration,
            Status = ProjectStatus.Active.ToString(),
            CreatedBy = userId,
            CreatedDate = DateTime.UtcNow
        };

        _context.Projects.Add(project);
        await _context.SaveChangesAsync(cancellationToken);

        var creator = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

        return new ProjectDto
        {
            Id = project.Id,
            ProjectCode = project.ProjectCode,
            ProjectName = project.ProjectName,
            Client = project.Client,
            Location = project.Location,
            Country = project.Country,
            Description = project.Description,
            ProjectStartDate = project.ProjectStartDate,
            ProjectDuration = project.ProjectDuration,
            Status = project.Status,
            CreatedBy = project.CreatedBy,
            CreatedByName = creator?.Name,
            CreatedDate = project.CreatedDate,
            Members = new List<ProjectMemberDto>()
        };
    }
}
