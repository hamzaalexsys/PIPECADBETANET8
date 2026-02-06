using MediatR;
using Microsoft.EntityFrameworkCore;
using PIPECAD.Application.Common.Exceptions;
using PIPECAD.Application.Common.Interfaces;
using PIPECAD.Application.Common.Models;

namespace PIPECAD.Application.Users.Commands;

/// <summary>
/// Command to deactivate a user (Admin only)
/// </summary>
public record DeactivateUserCommand(Guid UserId) : IRequest<Result>;

public class DeactivateUserCommandHandler : IRequestHandler<DeactivateUserCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public DeactivateUserCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(DeactivateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);

        if (user == null)
        {
            throw new NotFoundException("User", request.UserId);
        }

        user.IsActive = false;
        user.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
