using Sokigo.Notes.Application.MaintenanceNotes.Commands;
using Sokigo.Notes.Application.MaintenanceNotes.Dto;
using Sokigo.Notes.WebApi;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Sokigo.Notes.WebApi.Controllers;

[ApiController]
[Route("api/maintenance-notes")]
[Authorize(Policy = Permissions.Planner)]
public class MaintenanceNotesController : MediatRController
{
    [HttpPost]
    public async Task<IActionResult> CreateNote([FromBody] CreateNoteDto dto, CancellationToken ct)
    {
        var result = await Mediator.Send(new CreateNoteCommand(dto), ct);
        return CreatedAtAction(nameof(CreateNote), null, result);
    }
}
