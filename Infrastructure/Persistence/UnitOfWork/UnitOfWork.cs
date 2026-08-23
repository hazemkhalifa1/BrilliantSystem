using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using BrilliantSystem.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore.Storage;

namespace BrilliantSystem.Infrastructure.Persistence.UnitOfWork;

/// <summary>
/// EF Core implementation of <see cref="IUnitOfWork"/>.
///
/// The dictionary of cached repositories guarantees that within a single
/// Unit of Work every call to <see cref="Repository{TEntity}"/> for the same
/// entity type returns the <em>same</em> instance, all backed by the same
/// DbContext — so all changes commit atomically in <see cref="Complete"/>.
/// </summary>
public sealed class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    /// <summary>Cached repositories keyed by entity type name.</summary>
    private Dictionary<string, object>? _repositories;

    public UnitOfWork(AppDbContext context) => _context = context;

    /// <summary>
    /// Persists every pending change made through the repositories in a
    /// single SaveChanges call (one transaction).
    /// </summary>

    public Task<IDbContextTransaction> StartTransactionAsync(CancellationToken cancellationToken)
    {
        return _context.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task<int> CompleteAsync(CancellationToken cancellationToken)
        => await _context.SaveChangesAsync(cancellationToken);

    /// <summary>
    /// Returns a cached repository instance for <typeparamref name="TEntity"/>,
    /// creating and caching it on first access.
    /// </summary>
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

    /// <summary>Releases the underlying DbContext.</summary>
    public async ValueTask DisposeAsync()
    {
        await _context.DisposeAsync();
        GC.SuppressFinalize(this);
    }
}
