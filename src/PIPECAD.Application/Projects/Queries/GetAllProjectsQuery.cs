using MediatR;
using Microsoft.EntityFrameworkCore;
using PIPECAD.Application.Common.Interfaces;
using PIPECAD.Application.Projects.DTOs;

namespace PIPECAD.Application.Projects.Queries;

/// <summary>
/// Query to get all projects
/// </summary>
public record GetAllProjectsQuery : IRequest<List<ProjectListItemDto>>
{
    public string? Status { get; init; }
    public Guid? UserId { get; init; } // Filter by member
}

public class GetAllProjectsQueryHandler : IRequestHandler<GetAllProjectsQuery, List<ProjectListItemDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllProjectsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<ProjectListItemDto>> Handle(GetAllProjectsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Projects.AsQueryable();

        if (!string.IsNullOrEmpty(request.Status))
        {
            query = query.Where(p => p.Status == request.Status);
        }

        if (request.UserId.HasValue)
        {
            var userProjectIds = await _context.ProjectMembers
                .Where(pm => pm.UserId == request.UserId.Value && pm.IsActive)
                .Select(pm => pm.ProjectId)
                .ToListAsync(cancellationToken);

            query = query.Where(p => userProjectIds.Contains(p.Id) || p.CreatedBy == request.UserId.Value);
        }

        return await query
            .OrderByDescending(p => p.CreatedDate)
            .Select(p => new ProjectListItemDto
            {
                Id = p.Id,
                ProjectCode = p.ProjectCode,
                ProjectName = p.ProjectName,
                Client = p.Client,
                Country = p.Country,
                Status = p.Status,
                CreatedDate = p.CreatedDate
            })
            .ToListAsync(cancellationToken);
    }
}
