using BrilliantSystem.Web.Components.Shared;
using BrilliantSystem.Web.Models;
using BrilliantSystem.Web.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;

namespace BrilliantSystem.Web.Components.Pages.Administration
{
    public partial class AddOrderRequestDetails
    {

        protected override void OnInitialized() => Loc.OnLanguageChanged += StateHasChanged;

        public StatusBar status = default!;
        public ConfirmDialog confirm = default!;

        [Parameter] public Guid Id { get; set; }

        private AddOrderDto? order;
        private bool loading = true;
        private bool acting;
        private readonly List<WarehouseNameDto> warehouseOptions = new();
        private readonly HashSet<AddOrderItemDto> invalidWarehouseItems = new();
        private string comment = string.Empty;
        private IBrowserFile? attachmentFile;

        private bool CanView => AuthState.CurrentUser?.HasClaim("permission", "Requests.View") ?? false;

        private WorkflowInstanceDto? Instance => requestDto?.WorkflowInstance;

        private RequestDto? requestDto;

        private int StatusValue => requestDto?.Status ?? order?.Status ?? 0;

        private string RequesterName => requestDto?.RequestedByName ?? order?.RequestedByName ?? string.Empty;

        private string WorkflowName => Instance?.WorkflowName ?? string.Empty;

        private List<WorkflowInstanceStepDto> Steps
            => Instance?.Steps.OrderBy(s => s.Order).ToList() ?? new();

        private bool IsPending => StatusValue == 0;

        private string displayTitle
        {
            get
            {
                var name = RequesterName;
                if (!string.IsNullOrWhiteSpace(name))
                    return name.ToUpperInvariant();
                return Loc.T("aoRequest.defaultTitle");
            }
        }

        private static string Fmt(decimal? value) => value.HasValue ? value.Value.ToString("N2") : "—";

        private string WarehouseNameOf(AddOrderItemDto it)
        {
            if (it.WarehouseId != Guid.Empty)
            {
                var match = warehouseOptions.FirstOrDefault(w => w.Id == it.WarehouseId);
                if (match is not null) return match.Name;
            }
            return string.IsNullOrWhiteSpace(it.WarehouseName) ? "—" : it.WarehouseName;
        }

        private bool HasWarehouseError(AddOrderItemDto it) => invalidWarehouseItems.Contains(it);

        private bool ValidateWarehouses()
        {
            invalidWarehouseItems.Clear();
            var items = order?.AddOrderItemDtos ?? new List<AddOrderItemDto>();
            foreach (var it in items)
            {
                if (it.WarehouseId == Guid.Empty)
                    invalidWarehouseItems.Add(it);
            }
            return invalidWarehouseItems.Count == 0;
        }

        private void OnWarehouseChanged(AddOrderItemDto it, ChangeEventArgs ev)
        {
            it.WarehouseId = Guid.TryParse(ev.Value?.ToString(), out var id) ? id : Guid.Empty;
            if (it.WarehouseId != Guid.Empty)
                invalidWarehouseItems.Remove(it);
        }

        private async Task Reload()
        {
            await Load();
        }

        private string StatusLabel(int value) => value switch
        {
            0 => Loc.T("aoRequest.statusInProgress"),
            1 => Loc.T("aoRequest.statusApproved"),
            2 => Loc.T("aoRequest.statusRejected"),
            3 => Loc.T("aoRequest.statusCancelled"),
            _ => value.ToString()
        };

        private string StepLabel(int value) => value switch
        {
            0 => Loc.T("aoRequest.stepWaiting"),
            1 => Loc.T("aoRequest.stepInProgress"),
            2 => Loc.T("aoRequest.statusApproved"),
            3 => Loc.T("aoRequest.statusRejected"),
            4 => Loc.T("aoRequest.statusCancelled"),
            _ => value.ToString()
        };

        private static string StepCss(int value) => value switch
        {
            0 => "black",
            1 => "amber",
            2 => "blue",
            3 => "red",
            4 => "black",
            _ => "black"
        };

        private string TargetLabel(int value) => value switch
        {
            0 => Loc.T("aoRequest.targetUser"),
            1 => Loc.T("aoRequest.targetDepartment"),
            2 => Loc.T("aoRequest.targetRole"),
            _ => value.ToString()
        };

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (!firstRender) return;
            await Load();
        }

        private async Task Load()
        {
            loading = true;
            try
            {
                invalidWarehouseItems.Clear();
                var warehouses = await Warehouses.GetNamesAsync();
                warehouseOptions.Clear();
                warehouseOptions.AddRange(warehouses ?? new());
                order = await Orders.GetByRequestIdAsync(Id);
                requestDto = order is null ? null : await Api.GetByIdAsync(order.RequestId);
            }
            catch (ApiException ex) { status.Error(ex.Message); }
            finally { loading = false; StateHasChanged(); }
        }

        private async Task OnAccept()
        {
            if (acting) return;

            if (!ValidateWarehouses())
            {
                status.Error(Loc.T("aoEdit.warehouseRequired"));
                StateHasChanged();
                return;
            }

            acting = true;
            try
            {
                if (!await UploadAttachmentAsync()) return;

                // Try accept with the current edited prices without confirmation
                var items = order?.AddOrderItemDtos ?? new List<AddOrderItemDto>();
                try
                {
                    var ok = await Api.AcceptAddOrderRequestAsync(order!.RequestId, items, confirmPriceChanges: false, comment: comment);
                    if (ok)
                    {
                        status.Success(Loc.T("aoRequest.acceptedSuccess"));
                        attachmentFile = null;
                        Nav.NavigateTo("/administration/requests", forceLoad: false);
                        return;
                    }
                    else status.Error(Loc.T("aoRequest.acceptFailed"));
                }
                catch (ApiException ex) when (ex.StatusCode == 409 && ex.Message.Contains("price", StringComparison.OrdinalIgnoreCase))
                {
                    // price changes detected on server; ask user to confirm
                    acting = false; // allow user to interact with confirm dialog
                    confirm.Show(Loc.T("common.confirm"), ex.Message, async () =>
                    {
                        if (acting) return; // already processing
                        acting = true;
                        try
                        {
                            var ok2 = await Api.AcceptAddOrderRequestAsync(order!.RequestId, items, confirmPriceChanges: true, comment: comment);
                            if (ok2)
                            {
                                status.Success(Loc.T("aoRequest.acceptedSuccess"));
                                Nav.NavigateTo("/administration/requests", forceLoad: false);
                                return;
                            }
                            else status.Error(Loc.T("aoRequest.acceptFailed"));
                        }
                        catch (ApiException aex) { status.Error(aex.Message); }
                        finally { acting = false; StateHasChanged(); }
                    });
                }
            }
            catch (ApiException ex) { status.Error(ex.Message); }
            finally { acting = false; StateHasChanged(); }
        }

        private void OnAttachmentSelected(IBrowserFile? file) => attachmentFile = file;

        private async Task<bool> UploadAttachmentAsync()
        {
            if (attachmentFile is null) return true;
            if (order is null) return true;

            var url = await Api.UploadAttachmentAsync(order.RequestId, attachmentFile);
            if (string.IsNullOrWhiteSpace(url))
            {
                status.Error(Loc.T("requestActions.uploadFailed"));
                return false;
            }

            attachmentFile = null;
            return true;
        }

        private async Task Print()
            => await JS.InvokeVoidAsync("brilliant.printDocument", $"{Loc.T("requestActions.printTitle")} // {displayTitle} // Brilliant System");

        private async Task OnReject()
        {
            if (acting) return;
            acting = true;
            try
            {
                var ok = await Orders.RejectAsync(order!.RequestId, comment);
                if (ok)
                {
                    status.Success(Loc.T("aoRequest.rejectedSuccess"));
                    await Load();
                }
                else status.Error(Loc.T("aoRequest.rejectFailed"));
            }
            catch (ApiException ex) { status.Error(ex.Message); }
            finally { acting = false; StateHasChanged(); }
        }

        private void GoBack() => Nav.NavigateTo("/inventory/addorders");

    }
}