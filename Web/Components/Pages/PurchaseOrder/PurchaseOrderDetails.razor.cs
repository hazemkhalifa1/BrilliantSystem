using BrilliantSystem.Web.Components.Shared;
using BrilliantSystem.Web.Models;
using BrilliantSystem.Web.Services;
using Microsoft.AspNetCore.Components;

namespace BrilliantSystem.Web.Components.Pages.PurchaseOrder
{
    public partial class PurchaseOrderDetails
    {

        protected override void OnInitialized() => Loc.OnLanguageChanged += StateHasChanged;

        public StatusBar status = default!;

        [Parameter] public Guid Id { get; set; }

        private PurchaseOrderDto? order;
        private bool loading = true;

        private bool CanView => AuthState.CurrentUser?.HasClaim("permission", "Purchasing.Orders.View") ?? false;

        private string orderNum => order is null ? string.Empty : "#" + order.PurchaseOrderNum.ToString("D4");

        private decimal grandTotal => order?.Items.Sum(i => i.Quantity * (i.Price ?? 0m)) ?? 0m;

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
        private void Open(Guid id) => Nav.NavigateTo($"/administration/purchaserequest/{id}");

        private async Task Load()
        {
            loading = true;
            try
            {
                order = await Api.GetByIdAsync(Id);
            }
            catch (ApiException ex) when (ex.StatusCode == 403)
            {
                order = null;
            }
            catch (ApiException ex)
            {
                order = null;
                status.Error(ex.Message);
            }
            finally { loading = false; StateHasChanged(); }
        }

        private void GoBack() => Nav.NavigateTo("/purchasing/orders");

    }
}
