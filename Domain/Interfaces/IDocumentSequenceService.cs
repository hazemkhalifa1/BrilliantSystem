namespace BrilliantSystem.Domain.Interfaces
{
    public interface IDocumentSequenceService
    {
        public Task<int> GetNextDocumentNumberAsync(CancellationToken cancellationToken = default);
    }
}
