using BrilliantSystem.Web.Services;

namespace BrilliantSystem.Web.Models;

/// <summary>
/// Composite DTO returned by GET api/LeaveRequest/{requestId}.
/// Mirrors Application.Features.LeaveRecordRequests.Dtos.LeaveRecordRequestDto.
/// Used by the type-based RequestDetails page: when RequestType == LeaveRequest (0),
/// the UI fetches this instead of the generic RequestDto + workflow tables.
/// For other RequestTypes add sibling DTOs/endpoints following the same pattern.
/// </summary>
public class LeaveRecordRequestDetailsDto
{
    public RequestDto RequestDto { get; set; } = null!;
    public LeaveRecordDto LeaveRecordDto { get; set; } = null!;
}
