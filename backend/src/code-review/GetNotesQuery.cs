using Sokigo.Notes.Application.MaintenanceNotes.Models;
using MediatR;

namespace Sokigo.Notes.Application.MaintenanceNotes.Queries;

// FIX: Extracted from GetNotesHandler.cs — one class per file
public record GetNotesQuery(string? StatusFilter) : IRequest<IReadOnlyList<NoteModel>>;
