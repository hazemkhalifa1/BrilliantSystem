using BrilliantSystem.Domain.Entities;
using System.Linq.Expressions;

namespace BrilliantSystem.Domain.Interfaces;

/// <summary>
/// Standard CRUD operations over a single entity type.
/// Implementations are provided by the Infrastructure layer via EF Core.
/// </summary>
/// <typeparam name="TEntity">An entity that derives from <see cref="BaseEntity"/>.</typeparam>
public interface IGenericRepository<TEntity> where TEntity : BaseEntity
{
    /// <summary>Finds an entity by its primary key.</summary>
    Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Returns all entities, tracked-free.</summary>
    Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Returns all entities matching a predicate, tracked-free.</summary>
    Task<IReadOnlyList<TEntity>> GetAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default);

    /// <summary>Returns the first (or default) entity matching a predicate.</summary>
    Task<TEntity?> SingleOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default);

    /// <summary>Returns true when at least one entity matches the predicate.</summary>
    Task<bool> ExistsAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default);

    /// <summary>
    /// Exposes a queryable so callers can compose advanced LINQ (Include, OrderBy, projections).
    /// The result is tracked, allowing subsequent updates to be persisted via the Unit of Work.
    /// </summary>
    IQueryable<TEntity> Query(Expression<Func<TEntity, bool>>? predicate = null);

    /// <summary>Stages a new entity for insertion. Persisted on UnitOfWork.Complete().</summary>
    Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);

    /// <summary>Marks an entity as modified. Persisted on UnitOfWork.Complete().</summary>
    void Update(TEntity entity);

    /// <summary>Marks an entity as deleted. Persisted on UnitOfWork.Complete().</summary>
    void Delete(TEntity entity);

    Task<int> GetCountAsync(Expression<Func<TEntity, bool>>? expression = null, CancellationToken cancellationToken = default);

}
