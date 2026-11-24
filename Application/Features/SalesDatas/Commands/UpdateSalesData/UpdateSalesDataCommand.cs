using BrilliantSystem.Application.Common;
using BrilliantSystem.Domain.Entities;

namespace BrilliantSystem.Application.Features.SalesDatas.Commands.UpdateSalesData
{
    public record UpdateSalesDataCommand : ICommand<bool>
    {
        public Guid Id { get; set; }
        public string Location { get; set; } = null!;
        public string FactoryType { get; set; } = null!;
        public string FactoryName { get; set; } = null!;
        public string FactoryStatus { get; set; } = null!;
        public string AdminName { get; set; } = null!;
        public string AdminPhoneNum { get; set; } = null!;
        public string AdminJob { get; set; } = null!;
        public string Question { get; set; } = null!;

        public static void ToEntity(UpdateSalesDataCommand command, ref SalesData oldEntity)
        {
            oldEntity.Location = command.Location;
            oldEntity.FactoryName = command.FactoryName;
            oldEntity.FactoryStatus = command.FactoryStatus;
            oldEntity.FactoryType = command.FactoryType;
            oldEntity.AdminJob = command.AdminJob;
            oldEntity.AdminName = command.AdminName;
            oldEntity.AdminPhoneNum = command.AdminPhoneNum;
            oldEntity.Question = command.Question;
        }
    }
}
