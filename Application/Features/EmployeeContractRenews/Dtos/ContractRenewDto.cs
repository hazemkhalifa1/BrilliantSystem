using BrilliantSystem.Domain.Entities;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.EmployeeContractRenews.Dtos
{
    public class ContractRenewDto
    {
        public Guid Id { get; set; }
        public Guid EmployeeId { get; set; }
        public DateOnly RenewDate { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string RenewContractFilePath { get; set; } = string.Empty;

        public static Expression<Func<ContractRenew, ContractRenewDto>> ToDto =>
            contractRenew => new ContractRenewDto
            {
                Id = contractRenew.Id,
                EmployeeId = contractRenew.EmployeeId,
                RenewDate = contractRenew.RenewDate,
                EmployeeName = contractRenew.Employee.Name,
                RenewContractFilePath = contractRenew.FilePath ?? string.Empty
            };
    }
}
