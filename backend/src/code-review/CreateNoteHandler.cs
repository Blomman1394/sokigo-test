using Sokigo.Notes.Application.Exceptions;
using Sokigo.Notes.Application.MaintenanceNotes.Dto;
using Sokigo.Notes.Application.MaintenanceNotes.Models;
using Sokigo.Notes.Domain.Entities;
using Sokigo.Notes.Domain.Infrastructure;
using Sokigo.Notes.Infrastructure;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Sokigo.Notes.Application.MaintenanceNotes.Commands;

// FIX: Command record was in the same file as the handler — moved to its own file (CreateNoteCommand.cs)

public class CreateNoteHandler : IRequestHandler<CreateNoteCommand, NoteModel>
{
    readonly IMaintenanceNoteRepository m_Repository;
    readonly IUnitOfWork m_UnitOfWork;
    // FIX: ILogger was missing — needed for structured logging
    readonly ILogger<CreateNoteHandler> m_Logger;

    // FIX: Added ILogger dependency
    public CreateNoteHandler(IMaintenanceNoteRepository repository, IUnitOfWork unitOfWork, ILogger<CreateNoteHandler> logger)
    {
        m_Repository = repository;
        m_UnitOfWork = unitOfWork;
        m_Logger = logger;
    }

    public async Task<NoteModel> Handle(CreateNoteCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;

        // FIX: Added logging before the operation
        m_Logger.LogInformation("Creating {EntityType}", nameof(MaintenanceNote));

        var note = new MaintenanceNote
        {
            Id = Guid.NewGuid(),
            Title = dto.Title,
            Description = dto.Description,
            Status = dto.Status,
            CreatedAt = DateTime.UtcNow,
        };

        // FIX: Original had no try/catch, no rollback, and BeginTransaction was outside the pattern.
        // Also threw plain Exception instead of CreateObjectException.
        m_UnitOfWork.BeginTransaction();

        try
        {
            // FIX: CancellationToken was missing from the call
            var added = await m_Repository.AddNoteAsync(note, cancellationToken);

            m_UnitOfWork.SaveAndCommit();

            // FIX: Added logging after successful operation
            m_Logger.LogInformation("Created {EntityType} with id {Id}", nameof(MaintenanceNote), added.Id);

            return new NoteModel(added.Id, added.Title, added.Description, added.Status, added.CreatedAt);
        }
        catch (Exception ex)
        {
            // FIX: No rollback on failure — added it
            m_UnitOfWork.Rollback();
            m_Logger.LogError(ex, "Failed to create {EntityType}", nameof(MaintenanceNote));
            // FIX: Was throwing plain Exception — should be a domain exception
            throw new CreateObjectException("Failed to create note", ex);
        }
    }
}
