using BrilliantSystem.Web.Models;

namespace BrilliantSystem.Web.Services;

public class AddOrderService(ApiClient api)
{
    /// <summary>
    /// Submits an Add Order for approval (creates the Request + the AddOrder).
    /// Route: POST api/AddOrderRequest/create -> AddOrderRequestController.Create
    /// </summary>
    public Task<bool> CreateWithRequestAsync(AddOrderSaveRequest req, CancellationToken ct = default)
        => api.PostAsync<AddOrderSaveRequest, bool>("AddOrderRequest/create", req, ct);
}