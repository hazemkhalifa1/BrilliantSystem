using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Projects.Commands;

namespace BrilliantSystem.Application.Features.SalesDatas.Commands.AddSalesDataFiles
{
    public sealed class AddSalesDataFilesCommand : ICommand<bool>
    {
        public Guid SalesDataId { get; set; }
        public List<ProjectFileInput> Files { get; set; } = new();
    }
}
