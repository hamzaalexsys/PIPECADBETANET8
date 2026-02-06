using MediatR;
using Microsoft.Extensions.Logging;
using PIPECAD.Domain.Interfaces;

namespace PIPECAD.Application.Common.Behaviours;

/// <summary>
/// MediatR pipeline behavior for logging
/// </summary>
public class LoggingBehaviour<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ILogger<LoggingBehaviour<TRequest, TResponse>> _logger;
    private readonly ICurrentUserService _currentUserService;

    public LoggingBehaviour(
        ILogger<LoggingBehaviour<TRequest, TResponse>> logger,
        ICurrentUserService currentUserService)
    {
        _logger = logger;
        _currentUserService = currentUserService;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        var userId = _currentUserService.UserId?.ToString() ?? "Anonymous";
        var userName = _currentUserService.Name ?? "Anonymous";

        _logger.LogInformation("PIPECAD Request: {Name} {@UserId} {@UserName} {@Request}",
            requestName, userId, userName, request);

        var response = await next();

        _logger.LogInformation("PIPECAD Response: {Name} {@UserId} completed",
            requestName, userId);

        return response;
    }
}
