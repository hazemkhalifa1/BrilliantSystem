using BrilliantSystem.Domain.Interfaces;
using BrilliantSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Infrastructure.Services
{
    public class DocumentSequenceService : IDocumentSequenceService
    {
        private readonly AppDbContext _db;

        public DocumentSequenceService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<int> GetNextDocumentNumberAsync(CancellationToken cancellationToken = default)
        {
            var documentSequence = await _db.DocumentSequences
                .Where(d => d.Id == 1)
                .FirstOrDefaultAsync(cancellationToken);

            documentSequence.LastDocNum += 1;

            await _db.SaveChangesAsync(cancellationToken);

            return documentSequence.LastDocNum;
        }
    }
}
