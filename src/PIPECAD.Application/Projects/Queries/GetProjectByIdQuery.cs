using MediatR;
using Microsoft.EntityFrameworkCore;
using PIPECAD.Application.Common.Exceptions;
using PIPECAD.Application.Common.Interfaces;
using PIPECAD.Application.Projects.DTOs;

namespace PIPECAD.Application.Projects.Queries;

/// <summary>
/// Query to get a project by ID with members
/// </summary>
public record GetProjectByIdQuery(Guid Id) : IRequest<ProjectDto>;

public class GetProjectByIdQueryHandler : IRequestHandler<GetProjectByIdQuery, ProjectDto>
{
    private readonly IApplicationDbContext _context;

    public GetProjectByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ProjectDto> Handle(GetProjectByIdQuery request, CancellationToken cancellationToken)
    {
        var project = await _context.Projects
            .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

        if (project == null)
        {
            throw new NotFoundException("Project", request.Id);
        }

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
