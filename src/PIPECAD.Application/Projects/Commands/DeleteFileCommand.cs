using MediatR;
using Microsoft.EntityFrameworkCore;
using PIPECAD.Application.Common.Exceptions;
using PIPECAD.Application.Common.Interfaces;
using PIPECAD.Application.Common.Models;
using PIPECAD.Domain.Interfaces;

namespace PIPECAD.Application.Projects.Commands;

/// <summary>
/// Command to delete a file from a project (Admin, HoD, and Project Lead)
/// Soft delete - marks file as deleted
/// </summary>
public record DeleteFileCommand(Guid ProjectId, Guid FileId) : IRequest<Result>;

public class DeleteFileCommandHandler : IRequestHandler<DeleteFileCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public DeleteFileCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result> Handle(DeleteFileCommand request, CancellationToken cancellationToken)
    {
        // Verify project exists
        var projectExists = await _context.Projects
            .AnyAsync(p => p.Id == request.ProjectId, cancellationToken);

        if (!projectExists)
        {
            throw new NotFoundException("Project", request.ProjectId);
        }

        // Find the file
        var file = await _context.ProjectFiles
            .FirstOrDefaultAsync(f => f.Id == request.FileId && f.ProjectId == request.ProjectId && !f.IsDeleted, cancellationToken);

        if (file == null)
        {
            throw new NotFoundException("File", request.FileId);
        }

        var userId = _currentUserService.UserId 
            ?? throw new UnauthorizedException("User not authenticated");

        // Soft delete
        file.IsDeleted = true;
        file.DeletedAt = DateTime.UtcNow;
        file.DeletedBy = userId;

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
