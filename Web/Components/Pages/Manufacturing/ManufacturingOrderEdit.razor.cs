using BrilliantSystem.Web.Components.Shared;
using BrilliantSystem.Web.Models;
using BrilliantSystem.Web.Services;
using Microsoft.AspNetCore.Components;

namespace BrilliantSystem.Web.Components.Pages.Manufacturing
{
    public partial class ManufacturingOrderEdit
    {
        protected override void OnInitialized() => Loc.OnLanguageChanged += StateHasChanged;

        [Parameter] public Guid? Id { get; set; }

        public StatusBar status = default!;

        private bool loading = true;
        private bool isEdit;
        private string bomListIdString = string.Empty;
        private int quantity = 1;
        private DateOnly? plannedDate;
        private string notes = string.Empty;
        private string productName = string.Empty;

        private List<BomListNames> bomOptions = new();

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (!firstRender) return;
            try { bomOptions = (await Boms.GetNamesAsync() ?? new()); }
            catch (ApiException ex) { status.Error(ex.Message); }

            if (Id is not null && Id != Guid.Empty)
            {
                isEdit = true;
                try
                {
                    var order = await Api.GetByIdAsync(Id.Value);
                    if (order is not null)
                    {
                        productName = order.ProductName;
                        bomListIdString = order.BOMListId == Guid.Empty ? string.Empty : order.BOMListId.ToString();
                        quantity = order.Quantity;
                        plannedDate = order.PlannedDate;
                        notes = order.Notes;
                    }
                }
                catch (ApiException ex) { status.Error(ex.Message); }
            }

            loading = false;
            StateHasChanged();
        }

        private async Task Save()
        {
            if (!CanSave)
            {
                status.Error(Loc.T("common.noAccess"));
                return;
            }

            try
            {
                if (!Guid.TryParse(bomListIdString, out var bomListId)) throw new ApiException(Loc.T("moEdit.bomListRequired"));
                if (quantity <= 0) throw new ApiException(Loc.T("moEdit.qtyMustBePositive"));

                var req = new ManufacturingOrderSaveRequest { BOMListId = bomListId, Quantity = quantity, PlannedDate = plannedDate, Notes = notes };

                if (isEdit && Id is not null)
                    await Api.UpdateAsync(Id.Value, req);
                else
                    await Api.CreateWithRequestAsync(req);

                status.Success(Loc.T("moEdit.saved"));
                Nav.NavigateTo("/manufacturing/orders");
            }
            catch (ApiException ex) { status.Error(ex.Message); }
        }

        private void Back() => Nav.NavigateTo("/manufacturing/orders");

        [Inject] private CustomAuthStateProvider AuthState { get; set; } = default!;

        private bool CanSave => isEdit && Id is not null
            ? AuthState.CurrentUser.Has("Manufacturing.Orders.Update")
            : AuthState.CurrentUser.Has("Manufacturing.Orders.Create");

    }
}
