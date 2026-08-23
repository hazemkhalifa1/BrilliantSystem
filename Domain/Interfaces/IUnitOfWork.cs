using BrilliantSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore.Storage;

namespace BrilliantSystem.Domain.Interfaces;

public interface IUnitOfWork : IAsyncDisposable
{

    Task<int> CompleteAsync(CancellationToken cancellationToken);

    public Task<IDbContextTransaction> StartTransactionAsync(CancellationToken cancellationToken);

    IGenericRepository<TEntity> Repository<TEntity>() where TEntity : BaseEntity;
}
