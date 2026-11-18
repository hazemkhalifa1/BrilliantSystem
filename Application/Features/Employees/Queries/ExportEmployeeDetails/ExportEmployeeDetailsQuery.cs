using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Employees.Queries.ExportEmployeeDetails;

namespace BrilliantSystem.Application.Features.Employees.Queries.ExportEmployeeDetails
{
    /// <summary>
    /// Collects the full details-page snapshot of one employee for the Excel
    /// export: employee info, leave records, exit permits and daily logs —
    /// all constrained to the optional [From..To] period.
    /// </summary>
    public record ExportEmployeeDetailsQuery(Guid Id, DateOnly? From, DateOnly? To) : IQuery<EmployeeDetailsExportDto>;
}
