namespace BrilliantSystem.Domain.Interfaces
{
    public interface ISequenceService
    {
        /// <summary>Shared document-number counter (Advances, CashTransactions, JournalEntries...).</summary>
        public const string Doc = "Doc";
        public const string Offer = "Offer";
        public const string Project = "Project";
        public const string Advance = "Advance";
        public const string AddOrder = "AddOrder";
        public const string ReleaseOrder = "ReleaseOrder";
        public const string ManufacturingOrder = "ManufacturingOrder";
        public const string PurchaseOrder = "PurchaseOrder";

        /// <summary>
        /// Atomically allocates the next number for <paramref name="key"/>.
        /// Thread/concurrency safe: the underlying row is locked by the
        /// UPDATE itself, so two parallel callers can never get the same value.
        /// </summary>
        Task<int> NextAsync(string key, CancellationToken cancellationToken = default);
    }
}