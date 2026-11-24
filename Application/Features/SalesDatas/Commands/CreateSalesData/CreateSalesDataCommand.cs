using BrilliantSystem.Application.Common;
using BrilliantSystem.Domain.Entities;

namespace BrilliantSystem.Application.Features.SalesDatas.Commands.CreateSalesData
{
    public record CreateSalesDataCommand : ICommand<bool>
    {
        public Guid CreatedById { get; set; }
        public string Location { get; set; } = null!;
        public string FactoryType { get; set; } = null!;
        public string FactoryName { get; set; } = null!;
        public string FactoryStatus { get; set; } = null!;
        public string AdminName { get; set; } = null!;
        public string AdminPhoneNum { get; set; } = null!;
        public string AdminJob { get; set; } = null!;
        public string Question { get; set; } = null!;

        public static SalesData ToEntity(CreateSalesDataCommand command)
            => new SalesData
            {
                CreatedById = command.CreatedById,
                Location = command.Location,
                FactoryName = command.FactoryName,
                FactoryStatus = command.FactoryStatus,
                FactoryType = command.FactoryType,
                AdminJob = command.AdminJob,
                AdminName = command.AdminName,
                AdminPhoneNum = command.AdminPhoneNum,
                Question = command.Question
            };
    }
}
