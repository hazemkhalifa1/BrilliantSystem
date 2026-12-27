using BrilliantSystem.Web.Components.Shared;
using BrilliantSystem.Web.Models;
using BrilliantSystem.Web.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace BrilliantSystem.Web.Components.Pages.Products
{
    public partial class ProductDetails
    {
        protected override void OnInitialized() => Loc.OnLanguageChanged += StateHasChanged;

        [Parameter] public Guid Id { get; set; }

        public StatusBar status = default!;
        private ProductCard? card;
        private bool loading = true;
        private bool exporting = false;

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (!firstRender) return;
            try
            {
                card = await Api.GetCardAsync(Id);
            }
            catch (ApiException ex) { status.Error(ex.Message); }
            finally { loading = false; StateHasChanged(); }
        }

        private void GoBack() => Nav.NavigateTo("/products");

        private async Task ExportExcel()
        {
            try
            {
                exporting = true;
                StateHasChanged();
                var bytes = await Api.ExportAsync(Id);
                var base64 = Convert.ToBase64String(bytes);
                var safeCode = card?.InternalCode?.Replace(" ", "_") ?? Id.ToString("N");
                var fileName = $"Product_{safeCode}_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
                await JS.InvokeVoidAsync("brilliant.downloadFile", fileName, base64, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
            }
            catch (ApiException ex)
            {
                status.Error(ex.Message);
            }
            catch (Exception ex)
            {
                status.Error(ex.Message);
            }
            finally
            {
                exporting = false;
                StateHasChanged();
            }
        }

        private bool CanView => Easy("Inventory.Products.View");
        private bool CanViewPrice => Easy("Inventory.Products.ViewPrice");
        private bool Easy(string p) => AuthState.CurrentUser?.HasClaim("permission", p) ?? false;

    }
}
