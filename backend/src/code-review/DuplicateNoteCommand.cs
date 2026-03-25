using Sokigo.Notes.Application.MaintenanceNotes.Models;
using MediatR;

namespace Sokigo.Notes.Application.MaintenanceNotes.Commands;

// FIX: New command for the refactored DuplicateNote logic (moved out of controller)
public record DuplicateNoteCommand(Guid SourceId) : IRequest<NoteModel>;
