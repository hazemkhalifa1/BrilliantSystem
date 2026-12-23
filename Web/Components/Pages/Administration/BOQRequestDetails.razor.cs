using BrilliantSystem.Web.Components.Shared;
using BrilliantSystem.Web.Models;
using BrilliantSystem.Web.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;

namespace BrilliantSystem.Web.Components.Pages.Administration
{
    public partial class BOQRequestDetails
    {
        protected override void OnInitialized() => Loc.OnLanguageChanged += StateHasChanged;

        public StatusBar status = default!;

        [Parameter] public Guid Id { get; set; }

        private BOQRequestDetailsDto? details;
        private bool loading = true;
        private bool acting;
        private string comment = string.Empty;
        private string customerName = string.Empty;
        private bool showAcceptModal;
        private string? acceptModalError;
        private IBrowserFile? attachmentFile;
        private readonly List<IBrowserFile> projectFiles = new();

        private bool CanView => AuthState.CurrentUser?.HasClaim("permission", "Requests.View") ?? false;

        private RequestDto? Request => details?.Request;

        private WorkflowInstanceDto? Instance => Request?.WorkflowInstance;

        private int StatusValue => Request?.Status ?? 0;

        private bool IsPending => StatusValue == 0;

        private string WorkflowName => Instance?.WorkflowName ?? "-";

        private List<WorkflowInstanceStepDto> Steps
            => Instance?.Steps.OrderBy(s => s.Order).ToList() ?? new();

        private string displayTitle
        {
            get
            {
                var factory = details?.SalesData?.FactoryName;
                if (!string.IsNullOrWhiteSpace(factory))
                    return factory.ToUpperInvariant();
                return Loc.T("boqRequest.defaultTitle");
            }
        }

        private string StatusLabel(int value) => value switch
        {
            0 => Loc.T("requestDetails.inProgress"),
            1 => Loc.T("requestDetails.approved"),
            2 => Loc.T("requestDetails.rejected"),
            3 => Loc.T("requestDetails.cancelled"),
            _ => value.ToString()
        };

        private string StepLabel(int value) => value switch
        {
            0 => Loc.T("requestDetails.stepWaiting"),
            1 => Loc.T("requestDetails.inProgress"),
            2 => Loc.T("requestDetails.approved"),
            3 => Loc.T("requestDetails.rejected"),
            4 => Loc.T("requestDetails.cancelled"),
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
            0 => Loc.T("requestDetails.targetUser"),
            1 => Loc.T("requestDetails.targetDepartment"),
            2 => Loc.T("requestDetails.targetRole"),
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
                details = await BoqApi.GetByIdAsync(Id);
            }
            catch (ApiException ex)
            {
                details = null;
                status.Error(Loc.T("boqRequest.loadFailed", ex.Message));
            }
            finally
            {
                loading = false;
                StateHasChanged();
            }
        }

        private void OnAccept()
        {
            if (acting) return;
            acceptModalError = null;
            showAcceptModal = true;
        }

        private void CloseAcceptModal()
        {
            if (acting) return;
            showAcceptModal = false;
            acceptModalError = null;
        }

        private async Task ConfirmAcceptAsync()
        {
            if (acting) return;
            if (string.IsNullOrWhiteSpace(customerName))
            {
                acceptModalError = Loc.T("boqRequest.customerNameRequired");
                return;
            }

            acceptModalError = null;
            acting = true;
            StateHasChanged();
            try
            {
                if (!await UploadAttachmentAsync()) return;

                var ok = await BoqApi.AcceptAsync(Id, comment, customerName, projectFiles.Count > 0 ? projectFiles : null);
                if (ok)
                {
                    showAcceptModal = false;
                    status.Success(Loc.T("boqRequest.acceptedSuccess"));
                    comment = string.Empty;
                    customerName = string.Empty;
                    attachmentFile = null;
                    projectFiles.Clear();
                    await Load();
                }
                else acceptModalError = Loc.T("boqRequest.acceptFailed");
            }
            catch (ApiException ex) { acceptModalError = ex.Message; }
            finally { acting = false; StateHasChanged(); }
        }

        private void OnProjectFilesSelected(InputFileChangeEventArgs e)
        {
            foreach (var file in e.GetMultipleFiles(20))
                projectFiles.Add(file);
        }

        private void RemoveProjectFile(int index)
        {
            if (index >= 0 && index < projectFiles.Count)
                projectFiles.RemoveAt(index);
        }

        private static string FormatSize(long bytes) => bytes switch
        {
            < 1024 => $"{bytes} B",
            < 1024 * 1024 => $"{bytes / 1024d:0.#} KB",
            _ => $"{bytes / (1024d * 1024d):0.##} MB"
        };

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
                var ok = await Api.RejectAsync(Id);
                if (ok)
                {
                    status.Success(Loc.T("boqRequest.rejectedSuccess"));
                    await Load();
                }
                else status.Error(Loc.T("boqRequest.rejectFailed"));
            }
            catch (ApiException ex) { status.Error(ex.Message); }
            finally { acting = false; StateHasChanged(); }
        }

        private void GoBack() => Nav.NavigateTo("/administration/requests");
    }
}
