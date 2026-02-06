using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PIPECAD.Application.Projects.Commands;
using PIPECAD.Application.Projects.DTOs;
using PIPECAD.Application.Projects.Queries;
using PIPECAD.Domain.Enums;
using PIPECAD.Domain.Interfaces;

namespace PIPECAD.API.Controllers;

/// <summary>
/// Project management controller
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProjectsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger<ProjectsController> _logger;

    public ProjectsController(
        IMediator mediator,
        ICurrentUserService currentUserService,
        ILogger<ProjectsController> logger)
    {
        _mediator = mediator;
        _currentUserService = currentUserService;
        _logger = logger;
    }

    /// <summary>
    /// Get all projects (filtered by user membership for non-admin users)
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<ProjectListItemDto>>> GetAll(
        [FromQuery] string? status = null,
        CancellationToken cancellationToken = default)
    {
        var currentUserRole = _currentUserService.Role;
        var currentUserId = _currentUserService.UserId;

        // Admins and HoDs can see all projects, others only their assigned projects
        var query = new GetAllProjectsQuery
        {
            Status = status,
            UserId = currentUserRole?.CanCreateProject() == true ? null : currentUserId
        };

        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Get project by ID
    /// </summary>
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProjectDto>> GetById(Guid id, CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new GetProjectByIdQuery(id), cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Create a new project (Admin and HoD only)
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<ProjectDto>> Create(
        [FromBody] CreateProjectDto request,
        CancellationToken cancellationToken = default)
    {
        // Check permission
        var currentUserRole = _currentUserService.Role;
        if (currentUserRole == null || !currentUserRole.Value.CanCreateProject())
        {
            return Forbid();
        }

        var command = new CreateProjectCommand
        {
            ProjectCode = request.ProjectCode,
            ProjectName = request.ProjectName,
            Client = request.Client,
            Location = request.Location,
            Country = request.Country,
            Description = request.Description,
            ProjectStartDate = request.ProjectStartDate,
            ProjectDuration = request.ProjectDuration
        };

        var result = await _mediator.Send(command, cancellationToken);
        
        _logger.LogInformation("Project created: {ProjectCode} by user {UserId}", 
            result.ProjectCode, _currentUserService.UserId);

        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>
    /// Update project details (Admin, HoD, and Project Lead only)
    /// Note: Project Code and Name cannot be modified
    /// </summary>
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ProjectDto>> Update(
        Guid id,
        [FromBody] UpdateProjectDto request,
        CancellationToken cancellationToken = default)
    {
        // Check permission
        var currentUserRole = _currentUserService.Role;
        if (currentUserRole == null || !currentUserRole.Value.CanModifyProjectDetails())
        {
            return Forbid();
        }

        var command = new UpdateProjectCommand
        {
            Id = id,
            Client = request.Client,
            Location = request.Location,
            Country = request.Country,
            Description = request.Description,
            Status = request.Status,
            ProjectStartDate = request.ProjectStartDate,
            ProjectDuration = request.ProjectDuration
        };

        var result = await _mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Assign a member to the project (Admin, HoD, and Project Lead only)
    /// </summary>
    [HttpPost("{id:guid}/members")]
    public async Task<ActionResult<ProjectMemberDto>> AssignMember(
        Guid id,
        [FromBody] AssignMemberDto request,
        CancellationToken cancellationToken = default)
    {
        // Check permission
        var currentUserRole = _currentUserService.Role;
        if (currentUserRole == null || !currentUserRole.Value.CanAssignMembers())
        {
            return Forbid();
        }

        var command = new AssignMemberCommand
        {
            ProjectId = id,
            UserId = request.UserId,
            ProjectRole = request.ProjectRole
        };

        var result = await _mediator.Send(command, cancellationToken);
        
        _logger.LogInformation("Member {UserId} assigned to project {ProjectId} with role {Role}",
            request.UserId, id, request.ProjectRole);

        return CreatedAtAction(nameof(GetById), new { id = id }, result);
    }

    /// <summary>
    /// Remove a member from the project (Admin, HoD, and Project Lead only)
    /// </summary>
    [HttpDelete("{id:guid}/members/{userId:guid}")]
    public async Task<ActionResult> RemoveMember(
        Guid id,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        // Check permission
        var currentUserRole = _currentUserService.Role;
        if (currentUserRole == null || !currentUserRole.Value.CanAssignMembers())
        {
            return Forbid();
        }

        var result = await _mediator.Send(new RemoveMemberCommand(id, userId), cancellationToken);
        
        if (result.Succeeded)
        {
            _logger.LogInformation("Member {UserId} removed from project {ProjectId}", userId, id);
            return NoContent();
        }

        return BadRequest(result.Errors);
    }

    /// <summary>
    /// Get all files for a project
    /// </summary>
    [HttpGet("{id:guid}/files")]
    public async Task<ActionResult<List<ProjectFileDto>>> GetFiles(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new GetProjectFilesQuery(id), cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Upload a file to the project (Admin, HoD, Project Lead, and Engineer)
    /// </summary>
    [HttpPost("{id:guid}/files")]
    public async Task<ActionResult<ProjectFileDto>> UploadFile(
        Guid id,
        IFormFile file,
        CancellationToken cancellationToken = default)
    {
        // Check permission
        var currentUserRole = _currentUserService.Role;
        if (currentUserRole == null || !currentUserRole.Value.CanUploadFiles())
        {
            return Forbid();
        }

        if (file == null || file.Length == 0)
        {
            return BadRequest(new { Message = "No file provided" });
        }

        using var stream = file.OpenReadStream();
        
        var command = new UploadFileCommand
        {
            ProjectId = id,
            FileName = file.FileName,
            ContentType = file.ContentType,
            FileStream = stream,
            FileSize = file.Length
        };

        var result = await _mediator.Send(command, cancellationToken);
        
        _logger.LogInformation("File {FileName} uploaded to project {ProjectId} by user {UserId}",
            file.FileName, id, _currentUserService.UserId);

        return CreatedAtAction(nameof(GetFiles), new { id = id }, result);
    }

    /// <summary>
    /// Delete a file from the project (Admin, HoD, and Project Lead only)
    /// </summary>
    [HttpDelete("{id:guid}/files/{fileId:guid}")]
    public async Task<ActionResult> DeleteFile(
        Guid id,
        Guid fileId,
        CancellationToken cancellationToken = default)
    {
        // Check permission
        var currentUserRole = _currentUserService.Role;
        if (currentUserRole == null || !currentUserRole.Value.CanDeleteFiles())
        {
            return Forbid();
        }

        var result = await _mediator.Send(new DeleteFileCommand(id, fileId), cancellationToken);
        
        if (result.Succeeded)
        {
            _logger.LogInformation("File {FileId} deleted from project {ProjectId}", fileId, id);
            return NoContent();
        }

        return BadRequest(result.Errors);
    }
}
