namespace BrilliantSystem.Web.Models;

/// <summary>
/// Payload for POST api/LeaveRequest/create. The API ignores EmployeeId and
/// resolves it from the JWT, so it is intentionally not part of this DTO.
/// </summary>
public class CreateLeaveRequestDto
{
    public DateOnly LeaveDate { get; set; }
    public int Reason { get; set; }
    public int Days { get; set; }
    public string Notes { get; set; } = string.Empty;
}

/// <summary>Payload for POST api/LeaveRequest/cancel.</summary>
public class CancelLeaveRequestDto
{
    public Guid RequestId { get; set; }
}