using BrilliantSystem.Web.Components.Shared;
using BrilliantSystem.Web.Models;
using BrilliantSystem.Web.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace BrilliantSystem.Web.Components.Pages.PurchaseOrder
{
    public partial class PurchaseOrders
    {

        protected override void OnInitialized() => Loc.OnLanguageChanged += StateHasChanged;

        public StatusBar status = default!;

        [Inject] private CustomAuthStateProvider AuthState { get; set; } = default!;

        private List<PurchaseOrderDto> items = new();
        private bool loading = true;
        private string search = string.Empty;
        private int page = 1;
        private bool hasNext;
        private int pageSize = 20;

        private bool finishOpen;
        private PurchaseOrderDto? finishTarget;

        private bool CanView => AuthState.CurrentUser.Has("Purchasing.Orders.View");
        private bool CanCreate => AuthState.CurrentUser.Has("Purchasing.Orders.Create");
        private bool CanUpdate => AuthState.CurrentUser.Has("Purchasing.Orders.Update");

        private string StatusLabel(int value) => value switch
        {
            0 => Loc.T("poOrder.statusPlanned"),
            1 => Loc.T("poOrder.statusInProgress"),
            2 => Loc.T("poOrder.statusCompleted"),
            3 => Loc.T("poOrder.statusCancelled"),
            _ => value.ToString()
        };

        private string TypeLabel(int value) => value switch
        {
            1 => Loc.T("poOrder.typeWarehouse"),
            2 => Loc.T("poOrder.typeAdministrative"),
            _ => value.ToString()
        };

        private static string StatusCss(int value) => value switch
        {
            0 => "blue",
            1 => "amber",
            2 => "blue",
            3 => "black",
            _ => "black"
        };

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (!firstRender) return;
            await Load();
        }

        private void CreateNew() => Nav.NavigateTo("/purchasing/orders/new");

        private void ViewDetails(PurchaseOrderDto o) => Nav.NavigateTo($"/purchasing/orders/{o.Id}");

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

        private void AskFinish(PurchaseOrderDto o)
        {
            finishTarget = o;
            finishOpen = true;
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
            var id = finishTarget.Id;
            finishOpen = false;
            finishTarget = null;
            try
            {
                var ok = await Api.FinishAsync(id);
                if (ok) { status.Success(Loc.T("poOrder.finished")); await Load(); }
                else status.Error(Loc.T("poOrder.finishFailed"));
            }
            catch (ApiException ex) { status.Error(ex.Message); }
            StateHasChanged();
        }

        private async Task Cancel(PurchaseOrderDto o)
        {
            var confirmed = await JS.InvokeAsync<bool>("confirm", Loc.T("poOrder.cancelConfirm"));
            if (!confirmed) return;
            try
            {
                var ok = await Api.CancelAsync(o.Id);
                if (ok) { status.Success(Loc.T("poOrder.cancelled")); await Load(); }
                else status.Error(Loc.T("poOrder.cancelFailed"));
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
