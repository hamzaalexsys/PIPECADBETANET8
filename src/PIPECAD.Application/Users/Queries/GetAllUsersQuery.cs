using MediatR;
using Microsoft.EntityFrameworkCore;
using PIPECAD.Application.Common.Interfaces;
using PIPECAD.Application.Users.DTOs;

namespace PIPECAD.Application.Users.Queries;

/// <summary>
/// Query to get all users
/// </summary>
public record GetAllUsersQuery : IRequest<List<UserListItemDto>>
{
    public string? Role { get; init; }
    public bool? IsActive { get; init; }
}

public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, List<UserListItemDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllUsersQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<UserListItemDto>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Users.AsQueryable();

        if (!string.IsNullOrEmpty(request.Role))
        {
            query = query.Where(u => u.Role == request.Role);
        }

        if (request.IsActive.HasValue)
        {
            query = query.Where(u => u.IsActive == request.IsActive.Value);
        }

        return await query
            .OrderBy(u => u.Name)
            .Select(u => new UserListItemDto
            {
                Id = u.Id,
                Email = u.Email,
                Name = u.Name,
                Role = u.Role,
                IsActive = u.IsActive
            })
            .ToListAsync(cancellationToken);
    }
}
