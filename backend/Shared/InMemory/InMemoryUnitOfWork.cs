using Sokigo.Notes.Infrastructure;

namespace Sokigo.Notes.Shared.InMemory;

public class InMemoryUnitOfWork : IUnitOfWork
{
    public void BeginTransaction() { }
    public void SaveAndCommit() { }
    public void Rollback() { }
}
