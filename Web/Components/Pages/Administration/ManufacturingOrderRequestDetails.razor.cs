using BrilliantSystem.Web.Components.Shared;
using BrilliantSystem.Web.Models;
using BrilliantSystem.Web.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;

namespace BrilliantSystem.Web.Components.Pages.Administration
{
    public partial class ManufacturingOrderRequestDetails
    {

        protected override void OnInitialized() => Loc.OnLanguageChanged += StateHasChanged;

        public StatusBar status = default!;

        [Parameter] public Guid Id { get; set; }

        private ManufacturingOrderRequestDetailsDto? details;
        private bool loading = true;
        private bool acting;
        private string comment = string.Empty;
        private IBrowserFile? attachmentFile;

        private bool CanView => AuthState.CurrentUser?.HasClaim("permission", "Requests.View") ?? false;

        private WorkflowInstanceDto? Instance => details?.RequestDto.WorkflowInstance;

        private string WorkflowName => Instance?.WorkflowName ?? string.Empty;

        private List<WorkflowInstanceStepDto> Steps
            => Instance?.Steps.OrderBy(s => s.Order).ToList() ?? new();

        private bool IsPending => details?.RequestDto.Status == 0;

        private string displayTitle
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(details?.RequestDto.RequestedByName))
                    return details!.RequestDto.RequestedByName.ToUpperInvariant();
                return Loc.T("moRequest.defaultTitle");
            }
        }

        private string StatusLabel(int value) => value switch
        {
            0 => Loc.T("moRequest.statusInProgress"),
            1 => Loc.T("moRequest.statusApproved"),
            2 => Loc.T("moRequest.statusRejected"),
            3 => Loc.T("moRequest.statusCancelled"),
            _ => value.ToString()
        };

        private string MoStatusLabel(int value) => value switch
        {
            0 => Loc.T("moOrder.statusPlanned"),
            1 => Loc.T("moOrder.statusInProduction"),
            2 => Loc.T("moOrder.statusCompleted"),
            3 => Loc.T("moOrder.statusCancelled"),
            _ => value.ToString()
        };

        private static string MoStatusCss(int value) => value switch
        {
            0 => "blue",
            1 => "amber",
            2 => "amber",
            3 => "black",
            _ => "black"
        };

        private string StepLabel(int value) => value switch
        {
            0 => Loc.T("moRequest.stepWaiting"),
            1 => Loc.T("moRequest.stepInProgress"),
            2 => Loc.T("moRequest.statusApproved"),
            3 => Loc.T("moRequest.statusRejected"),
            4 => Loc.T("moRequest.statusCancelled"),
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
            0 => Loc.T("moRequest.targetUser"),
            1 => Loc.T("moRequest.targetDepartment"),
            2 => Loc.T("moRequest.targetRole"),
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
                details = await Api.GetManufacturingOrderRequestAsync(Id);
            }
            catch (ApiException ex) { status.Error(ex.Message); }
            finally { loading = false; StateHasChanged(); }
        }

        private async Task OnAccept()
        {
            if (acting) return;
            acting = true;
            try
            {
                if (!await UploadAttachmentAsync()) return;

                // Manufacturing-specific endpoint: it also moves the order to
                // InProduction and deducts the BOM component stock.
                var ok = await Api.AcceptManufacturingOrderRequestAsync(Id, comment);
                if (ok)
                {
                    status.Success(Loc.T("moRequest.acceptedSuccess"));
                    comment = string.Empty;
                    attachmentFile = null;
                    Nav.NavigateTo("/administration/requests", forceLoad: false);
                    return;
                }
                else status.Error(Loc.T("moRequest.acceptFailed"));
            }
            catch (ApiException ex) { status.Error(ex.Message); }
            finally { acting = false; StateHasChanged(); }
        }

        private void OnAttachmentSelected(IBrowserFile? file) => attachmentFile = file;

        private async Task<bool> UploadAttachmentAsync()
        {
            if (attachmentFile is null) return true;

            var url = await Api.UploadAttachmentAsync(Id, attachmentFile);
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
                var ok = await Api.RejectManufacturingOrderRequestAsync(Id, comment);
                if (ok)
                {
                    status.Success(Loc.T("moRequest.rejectedSuccess"));
                    comment = string.Empty;
                    await Load();
                }
                else status.Error(Loc.T("moRequest.rejectFailed"));
            }
            catch (ApiException ex) { status.Error(ex.Message); }
            finally { acting = false; StateHasChanged(); }
        }

        private void GoBack() => Nav.NavigateTo("/administration/requests");

    }
}
