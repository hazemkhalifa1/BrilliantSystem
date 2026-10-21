/*
 * تم تعطيل وحدة العهد (Advances) مؤقتاً — كود أصلي محفوظ للتفعيل لاحقاً
 */
using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Advances.Dtos;

namespace BrilliantSystem.Application.Features.Advances.Query.GetAllAdvancies
{
    public class GetAllAdvanciesQuery : IQuery<List<AdvanceDto>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string Search { get; set; } = null!;
    }
}

