namespace Sokigo.Notes.Application.MaintenanceNotes.Models;

public record NoteModel(
    Guid Id,
    string Title,
    string? Description,
    string Status,
    DateTime CreatedAt);
