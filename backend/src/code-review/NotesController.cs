using Sokigo.Notes.Application.MaintenanceNotes.Commands;
using Sokigo.Notes.Application.MaintenanceNotes.Dto;
using Sokigo.Notes.Application.MaintenanceNotes.Queries;
using Sokigo.Notes.WebApi;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Sokigo.Notes.WebApi.Controllers;

[ApiController]
[Route("api/maintenance-notes")]
public class NotesController : MediatRController
{
    // FIX: POST had no [Authorize] at all — added policy-based auth
    [Authorize(Policy = Permissions.Planner)]
    [HttpPost]
    public async Task<IActionResult> CreateNote([FromBody] CreateNoteDto dto, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new CreateNoteCommand(dto), cancellationToken);
        return Ok(result);
    }

    // FIX: Was using [Authorize(Roles = "Planner")] — changed to policy-based with Viewer permission
    // since reading notes shouldn't require Planner access
    [Authorize(Policy = Permissions.Viewer)]
    [HttpGet]
    public async Task<IActionResult> GetNotes([FromQuery] string? status, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetNotesQuery(status), cancellationToken);
        return Ok(result);
    }

    // FIX: Had business logic directly in the controller — fetching source note, building DTO,
    // copying fields. Moved all of that to a DuplicateNoteCommandHandler instead.
    // FIX: Also changed from [Authorize(Roles = "Planner")] to policy-based
    [Authorize(Policy = Permissions.Planner)]
    [HttpPost("duplicate")]
    public async Task<IActionResult> DuplicateNote([FromQuery] Guid sourceId, CancellationToken cancellationToken)
    {
        // FIX: Removed all business logic — controller just delegates to the handler now
        var result = await Mediator.Send(new DuplicateNoteCommand(sourceId), cancellationToken);
        return Ok(result);
    }
}
