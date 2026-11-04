using BrilliantSystem.Web.Models;

namespace BrilliantSystem.Web.Services
{
    public class ShiftService(ApiClient api)
    {
        public Task<PagedDto<ShiftDto>?> GetAllAsync(string? search = null, int page = 1, int pageSize = 100, CancellationToken ct = default)
                => api.GetAsync<PagedDto<ShiftDto>>($"Shift?{new PagedQuery(search, page, pageSize).ToQueryString()}", ct);

        public Task<ShiftDto?> CreateAsync(ShiftSaveRequest request, CancellationToken ct = default)
            => api.PostAsync<ShiftSaveRequest, ShiftDto>("Shift", request, ct);

        public Task<List<ShiftName>?> GetShiftNamesAsync(CancellationToken ct = default)
            => api.GetAsync<List<ShiftName>>("Shift/names", ct);

        public Task<ShiftDto?> UpdateAsync(Guid id, ShiftSaveRequest request, CancellationToken ct = default)
            => api.PutAsync<ShiftSaveRequest, ShiftDto>($"Shift/{id}", request, ct);

        public Task DeleteAsync(Guid id, CancellationToken ct = default)
            => api.DeleteAsync($"Shift/{id}", ct);

        private sealed record NameRequest(string Name);

    }
}
