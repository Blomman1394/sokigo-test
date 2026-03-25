using System.Linq.Expressions;
using Sokigo.Notes.Domain.Entities;

namespace Sokigo.Notes.Domain.Infrastructure;

public interface IMaintenanceNoteRepository
{
    Task<IReadOnlyList<MaintenanceNote>> GetAllAsync(
        Expression<Func<MaintenanceNote, bool>>? filter,
        CancellationToken cancellationToken);

    Task<MaintenanceNote?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<MaintenanceNote> AddNoteAsync(MaintenanceNote note, CancellationToken cancellationToken);

    Task RemoveAsync(Guid id, CancellationToken cancellationToken);
}
