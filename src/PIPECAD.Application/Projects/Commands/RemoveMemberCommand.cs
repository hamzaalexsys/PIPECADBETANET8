using MediatR;
using Microsoft.EntityFrameworkCore;
using PIPECAD.Application.Common.Exceptions;
using PIPECAD.Application.Common.Interfaces;
using PIPECAD.Application.Common.Models;

namespace PIPECAD.Application.Projects.Commands;

/// <summary>
/// Command to remove a member from a project (Admin, HoD, and Project Lead)
/// </summary>
public record RemoveMemberCommand(Guid ProjectId, Guid UserId) : IRequest<Result>;

public class RemoveMemberCommandHandler : IRequestHandler<RemoveMemberCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public RemoveMemberCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(RemoveMemberCommand request, CancellationToken cancellationToken)
    {
        // Verify project exists
        var projectExists = await _context.Projects
            .AnyAsync(p => p.Id == request.ProjectId, cancellationToken);

        if (!projectExists)
        {
            throw new NotFoundException("Project", request.ProjectId);
        }

        // Find the member
        var member = await _context.ProjectMembers
            .FirstOrDefaultAsync(pm => pm.ProjectId == request.ProjectId && pm.UserId == request.UserId && pm.IsActive, cancellationToken);

        if (member == null)
        {
            throw new NotFoundException("Project member", request.UserId);
        }

        // Soft delete - just mark as inactive
        member.IsActive = false;

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
