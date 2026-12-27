using BrilliantSystem.Web.Components.Shared;
using BrilliantSystem.Web.Models;
using BrilliantSystem.Web.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;

namespace BrilliantSystem.Web.Components.Pages.Administration
{
    public partial class LeaveRequestDetails
    {

        protected override void OnInitialized() => Loc.OnLanguageChanged += StateHasChanged;

        public StatusBar status = default!;

        [Parameter] public Guid Id { get; set; }

        private LeaveRecordRequestDetailsDto? details;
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
                if (details?.LeaveRecordDto.EmployeeName is { Length: > 0 } name) return name.ToUpperInvariant();
                if (!string.IsNullOrEmpty(details?.RequestDto.RequestedByName)) return details!.RequestDto.RequestedByName.ToUpperInvariant();
                return Loc.T("leaveRequest.defaultTitle");
            }
        }

        private static string Leave(string? value) => string.IsNullOrWhiteSpace(value) ? "—" : value;

        private string StatusLabel(int value) => value switch
        {
            0 => Loc.T("leaveRequest.statusInProgress"),
            1 => Loc.T("leaveRequest.statusApproved"),
            2 => Loc.T("leaveRequest.statusRejected"),
            3 => Loc.T("leaveRequest.statusCancelled"),
            _ => value.ToString()
        };

        private string StepLabel(int value) => value switch
        {
            0 => Loc.T("leaveRequest.stepWaiting"),
            1 => Loc.T("leaveRequest.stepInProgress"),
            2 => Loc.T("leaveRequest.statusApproved"),
            3 => Loc.T("leaveRequest.statusRejected"),
            4 => Loc.T("leaveRequest.statusCancelled"),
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
            0 => Loc.T("leaveRequest.targetUser"),
            1 => Loc.T("leaveRequest.targetDepartment"),
            2 => Loc.T("leaveRequest.targetRole"),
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
                details = await Api.GetLeaveRequestAsync(Id);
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

                if (await Api.AcceptAsync(Id, comment))
                {
                    status.Success(Loc.T("leaveRequest.acceptedSuccess"));
                    comment = string.Empty;
                    attachmentFile = null;
                    Nav.NavigateTo("/administration/requests", forceLoad: false);
                    return;
                }
                else status.Error(Loc.T("leaveRequest.acceptFailed"));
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
                if (await Api.RejectAsync(Id))
                {
                    status.Success(Loc.T("leaveRequest.rejectedSuccess"));
                    await Load();
                }
                else status.Error(Loc.T("leaveRequest.rejectFailed"));
            }
            catch (ApiException ex) { status.Error(ex.Message); }
            finally { acting = false; StateHasChanged(); }
        }

        private void GoBack() => Nav.NavigateTo("/administration/requests");

    }
}
