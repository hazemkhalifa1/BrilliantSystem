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
            var Current = await _db.Sequences
                .Where(s => s.Key == key)
                .FirstOrDefaultAsync(cancellationToken);

            if (Current == null)
            {
                _db.Sequences.Add(new Sequence { Key = key, CurrentValue = 1 });
                return 1;
            }
            else if (Current.CurrentValue == 0)
            {
                Current.CurrentValue = 1;
            }

            var result = Current.CurrentValue;

            Current.CurrentValue++;

            return result;
        }
    }
}