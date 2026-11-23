using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BrilliantSystem.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class BackfillExitPermitStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Payroll months run from the 25th of a month to the 24th of the next
            // one. Recompute every existing permit as the running total of that
            // employee's hours inside the permit's own payroll month: 1 = still
            // within the 4-hour allowance, 2 = the permit goes over it.
            migrationBuilder.Sql(@"
;WITH PermitCycle AS (
    SELECT
        Id,
        EmployeeId,
        ExitPermitDate,
        CreatedAt,
        Houers,
        CASE
            WHEN DAY(ExitPermitDate) >= 25
                THEN DATEFROMPARTS(YEAR(ExitPermitDate), MONTH(ExitPermitDate), 25)
            ELSE DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(ExitPermitDate), MONTH(ExitPermitDate), 25))
        END AS CycleStart
    FROM ExitPermit
),
RunningHours AS (
    SELECT
        Id,
        SUM(Houers) OVER (
            PARTITION BY EmployeeId, CycleStart
            ORDER BY ExitPermitDate, CreatedAt, Id
            ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW
        ) AS HoursToDate
    FROM PermitCycle
)
UPDATE ep
SET Status = CASE WHEN rh.HoursToDate > 4 THEN 2 ELSE 1 END
FROM ExitPermit ep
INNER JOIN RunningHours rh ON rh.Id = ep.Id;
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Data-only migration; the previous values (all zero) carry no meaning.
        }
    }
}
