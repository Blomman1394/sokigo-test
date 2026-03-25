using Sokigo.Notes.Application.MaintenanceNotes.Models;
using Sokigo.Notes.Domain.Entities;
using Sokigo.Notes.Domain.Infrastructure;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Sokigo.Notes.Application.MaintenanceNotes.Queries;

// FIX: Query record was in the same file as the handler — moved to GetNotesQuery.cs

public class GetNotesHandler : IRequestHandler<GetNotesQuery, IReadOnlyList<NoteModel>>
{
    readonly IMaintenanceNoteRepository m_Repository;
    readonly ILogger<GetNotesHandler> m_Logger;

    public GetNotesHandler(IMaintenanceNoteRepository repository, ILogger<GetNotesHandler> logger)
    {
        m_Repository = repository;
        m_Logger = logger;
    }

    public async Task<IReadOnlyList<NoteModel>> Handle(GetNotesQuery request, CancellationToken cancellationToken)
    {
        m_Logger.LogInformation("Fetching maintenance notes with filter {StatusFilter}", request.StatusFilter);

        // FIX: Was using .Result which blocks the thread — changed to await
        var notes = await m_Repository.GetAllAsync(
            request.StatusFilter != null
                ? n => n.Status == request.StatusFilter
                : null,
            cancellationToken);

        // FIX: Missing logging after the operation
        m_Logger.LogInformation("Fetched {Count} {EntityType}", notes.Count, nameof(MaintenanceNote));

        return notes
            .Select(n => new NoteModel(n.Id, n.Title, n.Description, n.Status, n.CreatedAt))
            .ToList();
    }
}
