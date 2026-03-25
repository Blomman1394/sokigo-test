using Sokigo.Notes.Application.Exceptions;
using Sokigo.Notes.Application.MaintenanceNotes.Models;
using Sokigo.Notes.Domain.Entities;
using Sokigo.Notes.Domain.Infrastructure;
using Sokigo.Notes.Infrastructure;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Sokigo.Notes.Application.MaintenanceNotes.Commands;

public class CreateNoteCommandHandler : IRequestHandler<CreateNoteCommand, NoteModel>
{
    readonly IMaintenanceNoteRepository m_Repository;
    readonly IUnitOfWork m_UnitOfWork;
    readonly ILogger<CreateNoteCommandHandler> m_Logger;

    public CreateNoteCommandHandler(
        IMaintenanceNoteRepository repository,
        IUnitOfWork unitOfWork,
        ILogger<CreateNoteCommandHandler> logger)
    {
        m_Repository = repository;
        m_UnitOfWork = unitOfWork;
        m_Logger = logger;
    }

    public async Task<NoteModel> Handle(CreateNoteCommand request, CancellationToken cancellationToken)
    {
        m_Logger.LogInformation("Creating {EntityType}", nameof(MaintenanceNote));

        m_UnitOfWork.BeginTransaction();

        try
        {
            var note = new MaintenanceNote
            {
                Id = Guid.NewGuid(),
                Title = request.Dto.Title,
                Description = request.Dto.Description,
                Status = request.Dto.Status,
                CreatedAt = DateTime.UtcNow,
            };

            var added = await m_Repository.AddNoteAsync(note, cancellationToken);
            m_UnitOfWork.SaveAndCommit();

            m_Logger.LogInformation("Created {EntityType} with id {Id}", nameof(MaintenanceNote), added.Id);
            return new NoteModel(added.Id, added.Title, added.Description, added.Status, added.CreatedAt);
        }
        catch (Exception ex)
        {
            m_UnitOfWork.Rollback();
            m_Logger.LogError(ex, "Failed to create {EntityType}", nameof(MaintenanceNote));
            throw new CreateObjectException("Failed to create maintenance note", ex);
        }
    }
}
