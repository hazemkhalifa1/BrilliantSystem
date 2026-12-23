using BrilliantSystem.Web.Components.Shared;
using BrilliantSystem.Web.Models;
using BrilliantSystem.Web.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace BrilliantSystem.Web.Components.Pages.Sales
{
    public partial class SalesDataDetails
    {
        protected override void OnInitialized() => Loc.OnLanguageChanged += StateHasChanged;
        public void Dispose() => Loc.OnLanguageChanged -= StateHasChanged;

        public StatusBar status = default!;

        [Parameter] public Guid Id { get; set; }

        private SalesDataDto? item;
        private bool loading = true;

        private readonly List<IBrowserFile> selectedFiles = new();
        private bool uploading;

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
                item = await Api.GetByIdAsync(Id);
            }
            catch (ApiException ex) { status.Error(ex.Message); }
            finally { loading = false; StateHasChanged(); }
        }

        private void Back() => Nav.NavigateTo("/sales/data");

        private void OnFilesSelected(InputFileChangeEventArgs e)
        {
            selectedFiles.Clear();
            selectedFiles.AddRange(e.GetMultipleFiles(20));
        }

        private async Task UploadAsync()
        {
            if (item is null || selectedFiles.Count == 0) return;
            var payload = new List<ProjectUploadFile>();
            uploading = true;
            try
            {
                foreach (var f in selectedFiles)
                {
                    // Buffer the browser file fully before sending (see Projects/ProjectDetails):
                    // avoids HTTP backpressure stalling the circuit file stream.
                    var buffer = new MemoryStream();
                    await using (var stream = f.OpenReadStream(maxAllowedSize: 52_428_800))
                        await stream.CopyToAsync(buffer);
                    buffer.Position = 0;

                    payload.Add(new ProjectUploadFile(
                        f.Name,
                        string.IsNullOrWhiteSpace(f.ContentType) ? "application/octet-stream" : f.ContentType,
                        buffer));
                }
                await Api.AddFilesAsync(item.Id, payload);
                status.Success(Loc.T("salesDataDetails.filesUploaded"));
                selectedFiles.Clear();
                await Load();
            }
            catch (Exception ex) { status.Error($"{Loc.T("salesDataDetails.uploadFailed")} {ex.Message}"); }
            finally
            {
                foreach (var p in payload) p.Content.Dispose();
                uploading = false;
                StateHasChanged();
            }
        }

        private async Task RemoveFileAsync(ProjectFileDto f)
        {
            if (!CanUpdate || item is null) return;
            try
            {
                await Api.DeleteFileAsync(item.Id, f.Id);
                item.ProjectFiles.RemoveAll(x => x.Id == f.Id);
                status.Success(Loc.T("salesDataDetails.fileDeleted"));
            }
            catch (ApiException ex) { status.Error(ex.Message); }
        }

        private static string FormatSize(long bytes)
        {
            string[] units = { "B", "KB", "MB", "GB" };
            double size = bytes; var u = 0;
            while (size >= 1024 && u < units.Length - 1) { size /= 1024; u++; }
            return $"{size:0.#} {units[u]}";
        }

        private bool CanView => Easy("Sales.SalesData.View");
        private bool CanUpdate => Easy("Sales.SalesData.Update");
        private bool Easy(string p) => AuthState.CurrentUser?.IsInRole("Admin") == true
            || AuthState.CurrentUser?.HasClaim("permission", p) == true;
    }
}
