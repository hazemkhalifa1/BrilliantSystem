using BrilliantSystem.Web.Models;

namespace BrilliantSystem.Web.Services;

public class BOQRequestService(ApiClient api)
{
    /// <summary>
    /// Submits a BOQ request for an existing sales-data record by calling the
    /// backend CreateBOQRequest feature. The employee is resolved server-side.
    /// </summary>
    public Task<bool?> CreateAsync(Guid salesDataId, string? description = null, CancellationToken ct = default)
        => api.PostAsync<object, bool?>(
            "BOQRequest/create",
            new { SalesDataId = salesDataId, Description = description },
            ct);

    /// <summary>
    /// Loads the composite BOQ request (workflow request + sales data) through
    /// the existing GetRequestById query.
    /// Route: GET api/BOQRequest/{requestId}
    /// </summary>
    public Task<BOQRequestDetailsDto?> GetByIdAsync(Guid requestId, CancellationToken ct = default)
        => api.GetAsync<BOQRequestDetailsDto>($"BOQRequest/{requestId}", ct);
}
