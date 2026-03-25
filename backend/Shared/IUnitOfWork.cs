namespace Sokigo.Notes.Infrastructure;

public interface IUnitOfWork
{
    void BeginTransaction();
    void SaveAndCommit();
    void Rollback();
}
