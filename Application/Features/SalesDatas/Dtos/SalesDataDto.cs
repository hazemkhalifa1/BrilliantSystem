using BrilliantSystem.Domain.Entities;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.SalesDatas.Dtos
{
    public class SalesDataDto
    {
        public Guid Id { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string FactoryType { get; set; } = string.Empty;
        public string FactoryName { get; set; } = string.Empty;
        public string FactoryStatus { get; set; } = string.Empty;
        public string AdminName { get; set; } = string.Empty;
        public string AdminPhoneNum { get; set; } = string.Empty;
        public string AdminJob { get; set; } = string.Empty;
        public string Question { get; set; } = string.Empty;
        public Guid? RequestId { get; set; }

        public static Expression<Func<SalesData, SalesDataDto>> ToDto =>
             s => new SalesDataDto
             {
                 Id = s.Id,
                 CreatedBy = s.CreatedBy.FullName,
                 Location = s.Location,
                 FactoryType = s.FactoryType,
                 FactoryName = s.FactoryName,
                 FactoryStatus = s.FactoryStatus,
                 AdminName = s.AdminName,
                 AdminPhoneNum = s.AdminPhoneNum,
                 AdminJob = s.AdminJob,
                 Question = s.Question,
                 RequestId = s.RequestId
             };
    }
}
