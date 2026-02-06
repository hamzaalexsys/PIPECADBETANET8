using MediatR;
using Microsoft.EntityFrameworkCore;
using PIPECAD.Application.Common.Exceptions;
using PIPECAD.Application.Common.Interfaces;
using PIPECAD.Application.Projects.DTOs;
using PIPECAD.Domain.Interfaces;

namespace PIPECAD.Application.Projects.Commands;

/// <summary>
/// Command to upload a file to a project (Admin, HoD, Project Lead, and Engineer)
/// </summary>
public record UploadFileCommand : IRequest<ProjectFileDto>
{
    public Guid ProjectId { get; init; }
    public string FileName { get; init; } = string.Empty;
    public string ContentType { get; init; } = string.Empty;
    public Stream FileStream { get; init; } = null!;
    public long FileSize { get; init; }
}

public class UploadFileCommandHandler : IRequestHandler<UploadFileCommand, ProjectFileDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IBlobStorageService _blobStorageService;
    private readonly ICurrentUserService _currentUserService;
    private const string ContainerName = "pipecad-files";

    public UploadFileCommandHandler(
        IApplicationDbContext context,
        IBlobStorageService blobStorageService,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _blobStorageService = blobStorageService;
        _currentUserService = currentUserService;
    }

    public async Task<ProjectFileDto> Handle(UploadFileCommand request, CancellationToken cancellationToken)
    {
        // Verify project exists
        var project = await _context.Projects
            .FirstOrDefaultAsync(p => p.Id == request.ProjectId, cancellationToken);

        if (project == null)
        {
            throw new NotFoundException("Project", request.ProjectId);
        }

        var userId = _currentUserService.UserId 
            ?? throw new UnauthorizedException("User not authenticated");

        // Generate unique blob name
        var fileExtension = Path.GetExtension(request.FileName);
        var blobName = $"{request.ProjectId}/{Guid.NewGuid()}{fileExtension}";

        // Upload to blob storage
        var blobUrl = await _blobStorageService.UploadAsync(
            ContainerName,
            blobName,
            request.FileStream,
            request.ContentType,
            cancellationToken);

        // Determine version (check if file with same name exists)
        var existingFile = await _context.ProjectFiles
            .Where(f => f.ProjectId == request.ProjectId && f.FileName == request.FileName && !f.IsDeleted)
            .OrderByDescending(f => f.Version)
            .FirstOrDefaultAsync(cancellationToken);

        var version = existingFile != null ? existingFile.Version + 1 : 1;

        // Create file record
        var projectFile = new ProjectFileEntity
        {
            Id = Guid.NewGuid(),
            ProjectId = request.ProjectId,
            FileName = request.FileName,
            FileType = request.ContentType,
            BlobUrl = blobUrl,
            BlobName = blobName,
            FileSize = request.FileSize,
            UploadedBy = userId,
            UploadDate = DateTime.UtcNow,
            Version = version,
            IsDeleted = false
        };

        _context.ProjectFiles.Add(projectFile);
        await _context.SaveChangesAsync(cancellationToken);

        var uploader = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

        return new ProjectFileDto
        {
            Id = projectFile.Id,
            FileName = projectFile.FileName,
            FileType = projectFile.FileType,
            BlobUrl = projectFile.BlobUrl,
            FileSize = projectFile.FileSize,
            UploadedBy = projectFile.UploadedBy,
            UploadedByName = uploader?.Name,
            UploadDate = projectFile.UploadDate,
            Version = projectFile.Version
        };
    }
}
