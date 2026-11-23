using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Domain.Common
{
    /// <summary>
    /// Business rules for the monthly exit-permit allowance.
    /// Each employee gets <see cref="MonthlyLimitHours"/> hours per payroll month,
    /// and the payroll month runs from the 25th of a month to the 24th of the next.
    /// </summary>
    public static class ExitPermitPolicy
    {
        public const double MonthlyLimitHours = 4;

        /// <summary>
        /// Returns the payroll month (25th .. 24th) that contains <paramref name="date"/>.
        /// </summary>
        public static (DateOnly Start, DateOnly End) GetCycle(DateOnly date)
        {
            var anchor = new DateOnly(date.Year, date.Month, 25);
            var start = date.Day >= 25 ? anchor : anchor.AddMonths(-1);
            return (start, start.AddMonths(1).AddDays(-1));
        }

        /// <summary>
        /// A permit is out of limit when the hours used in its cycle plus its own
        /// hours exceed the monthly allowance.
        /// </summary>
        public static ExitPermitStatus GetStatus(double hoursUsedInCycle, double permitHours)
            => hoursUsedInCycle + permitHours > MonthlyLimitHours
                ? ExitPermitStatus.Out_Limit
                : ExitPermitStatus.IN_Limit;
    }
}
