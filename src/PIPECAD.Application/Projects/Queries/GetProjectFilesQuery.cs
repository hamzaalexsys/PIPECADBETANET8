using MediatR;
using Microsoft.EntityFrameworkCore;
using PIPECAD.Application.Common.Exceptions;
using PIPECAD.Application.Common.Interfaces;
using PIPECAD.Application.Projects.DTOs;

namespace PIPECAD.Application.Projects.Queries;

/// <summary>
/// Query to get all files for a project
/// </summary>
public record GetProjectFilesQuery(Guid ProjectId) : IRequest<List<ProjectFileDto>>;

public class GetProjectFilesQueryHandler : IRequestHandler<GetProjectFilesQuery, List<ProjectFileDto>>
{
    private readonly IApplicationDbContext _context;

    public GetProjectFilesQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<ProjectFileDto>> Handle(GetProjectFilesQuery request, CancellationToken cancellationToken)
    {
        var projectExists = await _context.Projects.AnyAsync(p => p.Id == request.ProjectId, cancellationToken);
        if (!projectExists)
        {
            throw new NotFoundException("Project", request.ProjectId);
        }

        var files = await _context.ProjectFiles
            .Where(f => f.ProjectId == request.ProjectId && !f.IsDeleted)
            .Join(_context.Users, f => f.UploadedBy, u => u.Id, (f, u) => new ProjectFileDto
            {
                Id = f.Id,
                FileName = f.FileName,
                FileType = f.FileType,
                BlobUrl = f.BlobUrl,
                FileSize = f.FileSize,
                UploadedBy = f.UploadedBy,
                UploadedByName = u.Name,
                UploadDate = f.UploadDate,
                Version = f.Version
            })
            .OrderByDescending(f => f.UploadDate)
            .ToListAsync(cancellationToken);

        return files;
    }
}
