/*
 * تم تعطيل وحدة العهد (Advances) مؤقتاً — كود أصلي محفوظ للتفعيل لاحقاً
 */
using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Advances.Dtos;

namespace BrilliantSystem.Application.Features.Advances.Query.GetAdvancyById
{
    public record GetAdvanceByIdQuery(Guid Id) : IQuery<AdvanceDto>;
}

