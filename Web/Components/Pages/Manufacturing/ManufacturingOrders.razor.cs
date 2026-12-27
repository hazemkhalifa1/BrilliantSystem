using BrilliantSystem.Web.Components.Shared;
using BrilliantSystem.Web.Models;
using BrilliantSystem.Web.Services;
using Microsoft.AspNetCore.Components;

namespace BrilliantSystem.Web.Components.Pages.Manufacturing
{
    public partial class ManufacturingOrders
    {
        protected override void OnInitialized() => Loc.OnLanguageChanged += StateHasChanged;

        public StatusBar status = default!;

        [Inject] private CustomAuthStateProvider AuthState { get; set; } = default!;

        private List<WarehouseNameDto> warehouses = new();
        private List<ManufacturingOrderDto> items = new();
        private bool loading = true;
        private string search = string.Empty;
        private int page = 1;
        private bool hasNext;
        private int pageSize = 20;

        private bool finishOpen;
        private string warehouseIdString = string.Empty;
        private ManufacturingOrderDto? finishTarget;

        private bool CanView => AuthState.CurrentUser.Has("Manufacturing.Orders.View");
        private bool CanCreate => AuthState.CurrentUser.Has("Manufacturing.Orders.Create");
        private bool CanUpdate => AuthState.CurrentUser.Has("Manufacturing.Orders.Update");

        private string StatusLabel(int value) => value switch
        {
            0 => Loc.T("moOrder.statusPlanned"),
            1 => Loc.T("moOrder.statusInProduction"),
            2 => Loc.T("moOrder.statusCompleted"),
            3 => Loc.T("moOrder.statusCancelled"),
            _ => value.ToString()
        };

        private static string StatusCss(int value) => value switch
        {
            0 => "blue",
            1 => "amber",
            2 => "amber",
            3 => "black",
            _ => "black"
        };

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (!firstRender) return;

            await Load();
        }

        private void Open(Guid id) => Nav.NavigateTo($"/manufacturing/orders/{id}");

        private void CreateNew() => Nav.NavigateTo("/manufacturing/orders/new");

        private async Task Load()
        {
            loading = true;
            try
            {
                var paged = await Api.GetAllAsync(search, page, pageSize);
                items = paged?.Items ?? new();
                hasNext = paged?.HasNext ?? false;
            }
            catch (ApiException ex) when (ex.StatusCode == 403)
            {
                items = new();
            }
            catch (ApiException ex) { status.Error(ex.Message); }
            finally { loading = false; StateHasChanged(); }
        }

        private async Task AskFinish(ManufacturingOrderDto o)
        {
            finishTarget = o;
            warehouseIdString = string.Empty;
            finishOpen = true;
            StateHasChanged();

            if (warehouses.Count > 0) return;

            try { warehouses = await Warehouses.GetNamesAsync() ?? new(); }
            catch (ApiException ex) when (ex.StatusCode == 403)
            {
                warehouses = new();
                status.Error(Loc.T("moOrder.noWarehouseAccess"));
            }
            catch (ApiException ex) { status.Error(ex.Message); }
            StateHasChanged();
        }

        private void CloseFinish()
        {
            finishOpen = false;
            finishTarget = null;
            StateHasChanged();
        }

        private async Task DoFinish()
        {
            if (finishTarget is null) return;
            if (!Guid.TryParse(warehouseIdString, out var warehouseId) || warehouseId == Guid.Empty)
            {
                status.Error(Loc.T("moOrder.warehouseRequired"));
                return;
            }

            var orderId = finishTarget.Id;
            finishOpen = false;
            finishTarget = null;
            try
            {
                var ok = await Api.FinishAsync(orderId, warehouseId);
                if (ok) { status.Success(Loc.T("moOrder.finished")); await Load(); }
                else status.Error(Loc.T("moOrder.finishFailed"));
            }
            catch (ApiException ex) { status.Error(ex.Message); }
            StateHasChanged();
        }

        private async Task GoToPage(int p) { page = p; await Load(); }

        private async Task OnPageSizeChanged(int size) { pageSize = size; page = 1; await Load(); }

        private Timer? debounce;
        private void OnSearchInput(ChangeEventArgs ev)
        {
            search = ev.Value?.ToString() ?? string.Empty;
            debounce?.Dispose();
            debounce = new Timer(async _ => { page = 1; await InvokeAsync(Load); }, null, 400, Timeout.Infinite);
        }
    }
}