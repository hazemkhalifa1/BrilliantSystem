using BrilliantSystem.Application.Common;
using BrilliantSystem.Domain.Entities;
using Microsoft.AspNetCore.Http;

namespace BrilliantSystem.Application.Features.EmployeeContractRenews.Commands.CreateContractRenew
{
    public record CreateContractRenewCommand : ICommand<bool>
    {
        public Guid EmployeeId { get; set; }
        public DateOnly RenewDate { get; set; }
        public IFormFile? RenewContractFile { get; set; }

        public ContractRenew ToEntity()
        {
            return new ContractRenew
            {
                EmployeeId = EmployeeId,
                RenewDate = RenewDate,
            };
        }
    }
}
