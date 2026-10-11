using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using BrilliantSystem.Infrastructure.Persistence.Repositories;

namespace BrilliantSystem.Infrastructure.Persistence.UnitOfWork;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    private Dictionary<string, object>? _repositories;

    public UnitOfWork(AppDbContext context) => _context = context;

    // UnitOfWork.cs
    public async Task<IAppTransaction> StartTransactionAsync(CancellationToken cancellationToken)
    {
        var current = _context.Database.CurrentTransaction;
        if (current != null)
            return new AppTransaction(current, owner: false);

        var tx = await _context.Database.BeginTransactionAsync(cancellationToken);
        return new AppTransaction(tx, owner: true);
    }

    public async Task<int> CompleteAsync(CancellationToken cancellationToken)
        => await _context.SaveChangesAsync(cancellationToken);

    public IGenericRepository<TEntity> Repository<TEntity>() where TEntity : BaseEntity
    {
        _repositories ??= new Dictionary<string, object>();

        var typeName = typeof(TEntity).Name;

        if (!_repositories.TryGetValue(typeName, out var repository))
        {
            repository = new GenericRepository<TEntity>(_context);
            _repositories[typeName] = repository;
        }

        return (IGenericRepository<TEntity>)repository;
    }

    public async ValueTask DisposeAsync()
    {
        await _context.DisposeAsync();
        GC.SuppressFinalize(this);
    }
}
