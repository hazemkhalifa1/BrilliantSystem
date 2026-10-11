using BrilliantSystem.Domain.Entities;

namespace BrilliantSystem.Domain.Interfaces;

public interface IUnitOfWork : IAsyncDisposable
{

    Task<int> CompleteAsync(CancellationToken cancellationToken);

    Task<IAppTransaction> StartTransactionAsync(CancellationToken cancellationToken);
    IGenericRepository<TEntity> Repository<TEntity>() where TEntity : BaseEntity;
}
