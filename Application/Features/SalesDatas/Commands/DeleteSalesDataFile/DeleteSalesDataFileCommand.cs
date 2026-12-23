using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.SalesDatas.Commands.DeleteSalesDataFile
{
    /// <summary>
    /// Removes a single attachment from a sales data record. Returns the stored
    /// relative path so the API layer can delete the physical file from disk.
    /// </summary>
    public sealed class DeleteSalesDataFileCommand : ICommand<string>
    {
        public Guid SalesDataId { get; set; }
        public int FileId { get; set; }
    }
}
