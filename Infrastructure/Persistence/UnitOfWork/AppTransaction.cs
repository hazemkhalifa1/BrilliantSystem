using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore.Storage;

namespace BrilliantSystem.Infrastructure.Persistence.UnitOfWork
{
    public class AppTransaction : IAppTransaction
    {
        private readonly IDbContextTransaction _transaction;
        private readonly bool _owner;

        public AppTransaction(IDbContextTransaction transaction, bool owner)
        {
            _transaction = transaction;
            _owner = owner;
        }

        public Task CommitAsync(CancellationToken ct = default)
            => _owner ? _transaction.CommitAsync(ct) : Task.CompletedTask;

        public Task RollbackAsync(CancellationToken ct = default)
            => _owner ? _transaction.RollbackAsync(ct) : Task.CompletedTask;

        public async ValueTask DisposeAsync()
        {
            if (_owner)
                await _transaction.DisposeAsync();
        }
    }
}
