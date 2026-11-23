using BrilliantSystem.Domain.Entities;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.Shifts.Dtos
{
    public class ShiftDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public TimeOnly Start { get; set; }
        public TimeOnly End { get; set; }
        public int LateGracePeriod { get; set; }
        public int EarlyGracePeriod { get; set; }
        public List<ShiftPolicyDto> ShiftPolicyiesDto { get; set; } = new List<ShiftPolicyDto>();
        public List<ExceptionDayDto> ExceptionDaysDto { get; set; } = new List<ExceptionDayDto>();

        public static Expression<Func<Shift, ShiftDto>> ToDto =>

            s => new ShiftDto
            {
                Id = s.Id,
                Name = s.Name,
                Start = s.Start,
                End = s.End,
                LateGracePeriod = s.LateGracePeriod,
                EarlyGracePeriod = s.EarlyGracePeriod,
                ShiftPolicyiesDto = s.ShiftPolicyies.Select(sp => new ShiftPolicyDto
                {
                    Id = sp.Id,
                    PeriodInMinutes = sp.PeriodInMinutes,
                    StartedFrom = sp.StartedFrom,
                    ValueInMinutes = sp.ValueInMinutes
                }).ToList(),
                ExceptionDaysDto = s.ExceptionDays.Select(ed => new ExceptionDayDto
                {
                    Id = ed.Id,
                    End = ed.End,
                    Day = ed.Day,
                    DayType = ed.DayType
                }).ToList()
            };

    }
}
