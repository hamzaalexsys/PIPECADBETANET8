using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PIPECAD.Application.Common.Exceptions;
using PIPECAD.Application.Common.Interfaces;
using PIPECAD.Application.Users.DTOs;

namespace PIPECAD.Application.Users.Commands;

/// <summary>
/// Command to update a user's details
/// </summary>
public record UpdateUserCommand : IRequest<UserDto>
{
    public Guid Id { get; init; }
    public string? Name { get; init; }
    public bool? IsActive { get; init; }
}

public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("User ID is required");

        RuleFor(x => x.Name)
            .MaximumLength(256).WithMessage("Name must not exceed 256 characters")
            .When(x => x.Name != null);
    }
}

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, UserDto>
{
    private readonly IApplicationDbContext _context;

    public UpdateUserCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<UserDto> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == request.Id, cancellationToken);

        if (user == null)
        {
            throw new NotFoundException("User", request.Id);
        }

        if (request.Name != null)
        {
            user.Name = request.Name;
        }

        if (request.IsActive.HasValue)
        {
            user.IsActive = request.IsActive.Value;
        }

        user.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return new UserDto
        {
            Id = user.Id,
            Email = user.Email,
            Name = user.Name,
            Role = user.Role,
            IsSuperUser = user.IsSuperUser,
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt,
            UpdatedAt = user.UpdatedAt,
            LastLoginAt = user.LastLoginAt
        };
    }
}
