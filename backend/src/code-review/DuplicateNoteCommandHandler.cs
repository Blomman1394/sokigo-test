using Sokigo.Notes.Application.Exceptions;
using Sokigo.Notes.Application.MaintenanceNotes.Models;
using Sokigo.Notes.Domain.Entities;
using Sokigo.Notes.Domain.Infrastructure;
using Sokigo.Notes.Infrastructure;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Sokigo.Notes.Application.MaintenanceNotes.Commands;

public class DuplicateNoteCommandHandler : IRequestHandler<DuplicateNoteCommand, NoteModel>
{
    readonly IMaintenanceNoteRepository m_Repository;
    readonly IUnitOfWork m_UnitOfWork;
    readonly ILogger<DuplicateNoteCommandHandler> m_Logger;

    public DuplicateNoteCommandHandler(
        IMaintenanceNoteRepository repository,
        IUnitOfWork unitOfWork,
        ILogger<DuplicateNoteCommandHandler> logger)
    {
        m_Repository = repository;
        m_UnitOfWork = unitOfWork;
        m_Logger = logger;
    }

    public async Task<NoteModel> Handle(DuplicateNoteCommand request, CancellationToken cancellationToken)
    {
        m_Logger.LogInformation("Duplicating {EntityType} with source id {SourceId}", nameof(MaintenanceNote), request.SourceId);

        var source = await m_Repository.GetByIdAsync(request.SourceId, cancellationToken);
        if (source is null)
            throw new NotFoundException($"Note with id {request.SourceId} not found");

        m_UnitOfWork.BeginTransaction();

        try
        {
            var duplicate = new MaintenanceNote
            {
                Id = Guid.NewGuid(),
                Title = source.Title,
                Description = source.Description,
                Status = source.Status,
                CreatedAt = DateTime.UtcNow,
            };

            var added = await m_Repository.AddNoteAsync(duplicate, cancellationToken);
            m_UnitOfWork.SaveAndCommit();

            m_Logger.LogInformation("Duplicated {EntityType} {SourceId} as {NewId}", nameof(MaintenanceNote), request.SourceId, added.Id);
            return new NoteModel(added.Id, added.Title, added.Description, added.Status, added.CreatedAt);
        }
        catch (Exception ex)
        {
            m_UnitOfWork.Rollback();
            m_Logger.LogError(ex, "Failed to duplicate {EntityType} {SourceId}", nameof(MaintenanceNote), request.SourceId);
            throw new CreateObjectException("Failed to duplicate note", ex);
        }
    }
}
