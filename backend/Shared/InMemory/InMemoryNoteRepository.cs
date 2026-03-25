using System.Linq.Expressions;
using Sokigo.Notes.Domain.Entities;
using Sokigo.Notes.Domain.Infrastructure;

namespace Sokigo.Notes.Shared.InMemory;

public class InMemoryNoteRepository : IMaintenanceNoteRepository
{
    static readonly List<MaintenanceNote> s_Notes =
    [
        new() { Id = Guid.NewGuid(), Title = "Inspect pump station 3", Description = "Annual pressure check", Status = "open", CreatedAt = DateTime.UtcNow.AddDays(-30) },
        new() { Id = Guid.NewGuid(), Title = "Replace valve on line B7", Description = null, Status = "resolved", CreatedAt = DateTime.UtcNow.AddDays(-15) },
        new() { Id = Guid.NewGuid(), Title = "Check sewer overflow sensor", Description = "Alert triggered twice last week", Status = "open", CreatedAt = DateTime.UtcNow.AddDays(-3) },
    ];

    public Task<IReadOnlyList<MaintenanceNote>> GetAllAsync(
        Expression<Func<MaintenanceNote, bool>>? filter,
        CancellationToken cancellationToken)
    {
        var result = filter == null
            ? s_Notes
            : s_Notes.Where(filter.Compile()).ToList();

        return Task.FromResult<IReadOnlyList<MaintenanceNote>>(result);
    }

    public Task<MaintenanceNote?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return Task.FromResult(s_Notes.FirstOrDefault(n => n.Id == id));
    }

    public Task<MaintenanceNote> AddNoteAsync(MaintenanceNote note, CancellationToken cancellationToken)
    {
        s_Notes.Add(note);
        return Task.FromResult(note);
    }

    public Task RemoveAsync(Guid id, CancellationToken cancellationToken)
    {
        s_Notes.RemoveAll(n => n.Id == id);
        return Task.CompletedTask;
    }
}
