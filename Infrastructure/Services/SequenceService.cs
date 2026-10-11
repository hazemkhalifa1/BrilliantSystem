using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using BrilliantSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Infrastructure.Services
{
    public class SequenceService : ISequenceService
    {
        private readonly AppDbContext _db;

        public SequenceService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<int> NextAsync(string key, CancellationToken cancellationToken = default)
        {
            var updated = await _db.Sequences
                .Where(s => s.Key == key)
                .ExecuteUpdateAsync(
                    set => set.SetProperty(s => s.CurrentValue, s => s.CurrentValue + 1),
                    cancellationToken);

            if (updated == 0)
            {
                _db.Sequences.Add(new Sequence { Key = key, CurrentValue = 1 });
                await _db.SaveChangesAsync(cancellationToken);
                return 1;
            }

            return await _db.Sequences
                .Where(s => s.Key == key)
                .Select(s => s.CurrentValue)
                .FirstAsync(cancellationToken);
        }
    }
}