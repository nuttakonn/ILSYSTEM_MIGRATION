using System.Data;

namespace BuildingBlocks.Data;

public interface IUnitOfWork : IDisposable
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}

public interface IDb2TransactionScope : IDisposable
{
    IDbTransaction Transaction { get; }
    void Commit();
    void Rollback();
}

public interface IDbConnectionFactory
{
    IDbConnection CreateConnection();
}
