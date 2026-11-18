using BrilliantSystem.Application.Common;
using Microsoft.AspNetCore.Http;
using BrilliantSystem.Domain.Entities;

namespace BrilliantSystem.Application.Features.EmployeeContractRenews.Commands.UpdateContractRenew
{
    public record UpdateContractRenewCommand : ICommand<bool>
    {
        public Guid Id { get; set; }
        public Guid EmployeeId { get; set; }
        public DateOnly RenewDate { get; set; }
        public IFormFile? RenewContractFile { get; set; }

        public void ApplyTo(ContractRenew entity)
        {
            entity.EmployeeId = EmployeeId;
            entity.RenewDate = RenewDate;
        }
    }
}
