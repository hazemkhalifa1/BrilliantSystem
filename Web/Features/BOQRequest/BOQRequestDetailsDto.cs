using BrilliantSystem.Web.Services;

namespace BrilliantSystem.Web.Models;

/// <summary>
/// Composite DTO returned by GET api/BOQRequest/{requestId}.
/// Mirrors Application.Features.BOQRequests.Dtos.BOQRequestDto.
/// Used by the BOQ Request Details page to show the workflow request
/// together with the sales-data record it was raised for.
/// </summary>
public class BOQRequestDetailsDto
{
    public RequestDto Request { get; set; } = null!;
    public SalesDataDto SalesData { get; set; } = null!;
}
