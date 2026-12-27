using BrilliantSystem.Web.Components.Shared;
using BrilliantSystem.Web.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using System.ComponentModel.DataAnnotations;

namespace BrilliantSystem.Web.Components.Pages.Website
{
    public partial class Hiring
    {

        protected override void OnInitialized() => Loc.OnLanguageChanged += StateHasChanged;
        public StatusBar status = default!;
        public ConfirmDialog confirm = default!;

        private string tab = "jobs";

        // jobs
        private List<HiringJob> jobs = new();
        private bool jobsLoading = true;
        private int jobsPage = 1;
        private int jobsPageSize = 20;
        private int jobsTotal;
        private int jobsTotalPages;

        // applications
        private List<HiringApplication> applications = new();
        private bool appsLoading;
        private int appsPage = 1;
        private int appsPageSize = 20;
        private int appsTotal;
        private int appsTotalPages;
        private int? appJobFilter;

        // editor / viewer
        private JobForm? editing;
        private bool isEdit;
        private bool saving;
        private HiringApplication? viewing;
        private HiringApplication? editingNoteApp;
        private string noteDraft = string.Empty;
        private bool savingNote;
        private string? noteFeedback;
        private bool noteFeedbackIsError;
        private HiringApplicationInput? creatingApp;
        private IBrowserFile? creatingAppCv;
        private bool savingApp;
        private string? appFormError;

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (!firstRender) return;
            if (!CanView) { jobsLoading = false; StateHasChanged(); return; }
            await LoadJobs();
        }

        private string ChipClass(string active, string value) => active == value ? "is-active" : string.Empty;

        private string JobTitle(int? id)
            => id.HasValue && jobs.FirstOrDefault(j => j.Id == id.Value) is { } j ? j.DisplayTitle(Loc.IsArabic) : "—";

        private async Task SwitchTab(string t, int? jobId = null)
        {
            tab = t;
            if (t == "applications")
            {
                if (jobs.Count == 0) await LoadJobs();
                appJobFilter = jobId;
                appsPage = 1;
                await LoadApplications();
            }
            else if (jobs.Count == 0)
            {
                await LoadJobs();
            }
        }

        private async Task LoadJobs()
        {
            jobsLoading = true;
            StateHasChanged();
            try
            {
                var page = await Site.GetJobsAsync(onlyActive: false, jobsPage, jobsPageSize);
                jobs = page.Items;
                jobsTotal = page.TotalCount;
                jobsTotalPages = page.TotalPages;
            }
            catch (ApiException ex) { status.Error(ex.Message); }
            catch (Exception ex) { status.Error(ex.Message); }
            jobsLoading = false;
            StateHasChanged();
        }

        private async Task GoToJobsPage(int p)
        {
            jobsPage = p;
            await LoadJobs();
        }

        private async Task LoadApplications()
        {
            appsLoading = true;
            StateHasChanged();
            try
            {
                var page = await Site.GetApplicationsAsync(appJobFilter, appsPage, appsPageSize);
                applications = page.Items;
                appsTotal = page.TotalCount;
                appsTotalPages = page.TotalPages;
            }
            catch (ApiException ex) { status.Error(ex.Message); }
            catch (Exception ex) { status.Error(ex.Message); }
            appsLoading = false;
            StateHasChanged();
        }

        private async Task GoToAppsPage(int p)
        {
            appsPage = p;
            await LoadApplications();
        }

        private async Task OnJobFilterChanged(ChangeEventArgs e)
        {
            appJobFilter = int.TryParse(e.Value?.ToString(), out var id) && id > 0 ? id : null;
            appsPage = 1;
            await LoadApplications();
        }

        private void OpenCreateApplication()
        {
            if (!CanCreate) return;
            creatingApp = new HiringApplicationInput { JobPostingId = appJobFilter };
            creatingAppCv = null;
            appFormError = null;
        }

        private void CloseCreateApplication()
        {
            if (savingApp) return;
            creatingApp = null;
            creatingAppCv = null;
            appFormError = null;
        }

        private void OnAppCvSelected(InputFileChangeEventArgs e)
        {
            appFormError = null;
            var file = e.File;
            if (file is null) { creatingAppCv = null; return; }
            if (!file.Name.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                creatingAppCv = null;
                appFormError = Loc.T("hiring.cvInvalidType");
                return;
            }
            if (file.Size > 10L * 1024 * 1024)
            {
                creatingAppCv = null;
                appFormError = Loc.T("hiring.cvTooLarge");
                return;
            }
            creatingAppCv = file;
        }

        private async Task SaveApplication()
        {
            if (creatingApp is null || savingApp || !CanCreate) return;
            if (creatingAppCv is null)
            {
                appFormError = Loc.T("hiring.cvRequired");
                return;
            }

            savingApp = true;
            appFormError = null;
            StateHasChanged();
            try
            {
                await Site.CreateApplicationAsync(creatingApp, creatingAppCv);
                status.Success(Loc.T("hiring.appCreated"));
                creatingApp = null;
                creatingAppCv = null;
                appsPage = 1;
                await LoadApplications();
            }
            catch (ApiException ex) { appFormError = ex.Message; }
            catch (Exception ex) { appFormError = ex.Message; }
            finally { savingApp = false; StateHasChanged(); }
        }

        private void OpenCreate()
        {
            if (!CanCreate) return;
            isEdit = false;
            editing = new JobForm { IsActive = true };
        }

        private void OpenEdit(HiringJob j)
        {
            if (!CanUpdate) return;
            isEdit = true;
            editing = new JobForm
            {
                Id = j.Id,
                Title = j.Title,
                TitleAr = j.TitleAr,
                Description = j.Description,
                DescriptionAr = j.DescriptionAr,
                Experience = j.Experience,
                IsActive = j.IsActive,
                SortOrder = j.SortOrder
            };
        }

        private async Task Save()
        {
            if (editing is null || saving) return;
            saving = true;
            StateHasChanged();
            try
            {
                var input = new HiringJobInput
                {
                    Id = editing.Id,
                    Title = editing.Title,
                    TitleAr = editing.TitleAr,
                    Description = editing.Description,
                    DescriptionAr = editing.DescriptionAr,
                    Experience = editing.Experience,
                    IsActive = editing.IsActive,
                    SortOrder = editing.SortOrder
                };
                if (isEdit && editing.Id.HasValue) await Site.UpdateJobAsync(editing.Id.Value, input);
                else await Site.CreateJobAsync(input);

                status.Success(Loc.T("hiring.saved"));
                editing = null;
                await LoadJobs();
            }
            catch (ApiException ex) { status.Error(ex.Message); }
            catch (Exception ex) { status.Error(ex.Message); }
            finally { saving = false; StateHasChanged(); }
        }

        private void CloseEditor() => editing = null;

        private Task AskDeleteJob(HiringJob j)
        {
            if (!CanDelete) return Task.CompletedTask;
            return InvokeAsync(() => confirm.Show(
                Loc.T("hiring.deleteTitle"),
                Loc.T("hiring.deleteJobConfirm", j.DisplayTitle(Loc.IsArabic)),
                async () =>
                {
                    try
                    {
                        await Site.DeleteJobAsync(j.Id);
                        status.Success(Loc.T("hiring.deleted"));
                        await LoadJobs();
                    }
                    catch (ApiException ex) { status.Error(ex.Message); }
                }));
        }

        private void OpenApplication(HiringApplication a) => viewing = a;

        private void OpenNote(HiringApplication a)
        {
            editingNoteApp = a;
            noteDraft = a.Note;
            noteFeedback = null;
            noteFeedbackIsError = false;
        }

        private void CloseNoteModal()
        {
            if (savingNote) return;
            editingNoteApp = null;
            noteFeedback = null;
            noteFeedbackIsError = false;
        }

        private async Task SaveNote()
        {
            if (editingNoteApp is null || savingNote || !CanUpdate) return;
            savingNote = true;
            noteFeedback = null;
            noteFeedbackIsError = false;
            StateHasChanged();
            try
            {
                var trimmed = noteDraft.Trim();
                var updated = await Site.UpdateApplicationNoteAsync(editingNoteApp.Id, trimmed);
                var app = updated ?? new HiringApplication
                {
                    Id = editingNoteApp.Id,
                    JobPostingId = editingNoteApp.JobPostingId,
                    Name = editingNoteApp.Name,
                    Phone = editingNoteApp.Phone,
                    Email = editingNoteApp.Email,
                    Address = editingNoteApp.Address,
                    WillingOctober = editingNoteApp.WillingOctober,
                    Education = editingNoteApp.Education,
                    Experience = editingNoteApp.Experience,
                    ExpectedSalary = editingNoteApp.ExpectedSalary,
                    AvailableFrom = editingNoteApp.AvailableFrom,
                    CvPath = editingNoteApp.CvPath,
                    IsRead = editingNoteApp.IsRead,
                    CreatedAt = editingNoteApp.CreatedAt,
                    Note = trimmed
                };
                var idx = applications.FindIndex(x => x.Id == app.Id);
                if (idx >= 0) applications[idx] = app;
                if (viewing?.Id == app.Id) viewing = app;
                editingNoteApp = null;
                status.Success(Loc.T("hiring.noteSaved"));
            }
            catch (ApiException ex) { noteFeedback = ex.Message; noteFeedbackIsError = true; }
            catch (Exception ex) { noteFeedback = ex.Message; noteFeedbackIsError = true; }
            finally { savingNote = false; StateHasChanged(); }
        }

        private static List<string> SplitPhones(string? raw)
            => string.IsNullOrWhiteSpace(raw)
                ? new()
                : raw.Split('*', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                     .Where(s => !string.IsNullOrWhiteSpace(s))
                     .ToList();

        private Task AskDeleteApp(HiringApplication a)
        {
            if (!CanDelete) return Task.CompletedTask;
            return InvokeAsync(() => confirm.Show(
                Loc.T("hiring.deleteTitle"),
                Loc.T("hiring.deleteAppConfirm", a.Name),
                async () =>
                {
                    try
                    {
                        await Site.DeleteApplicationAsync(a.Id);
                        status.Success(Loc.T("hiring.deleted"));
                        viewing = null;
                        await LoadApplications();
                    }
                    catch (ApiException ex) { status.Error(ex.Message); }
                }));
        }

        private bool CanView => Easy("Website.Hiring.View");
        private bool CanCreate => Easy("Website.Hiring.Create");
        private bool CanUpdate => Easy("Website.Hiring.Update");
        private bool CanDelete => Easy("Website.Hiring.Delete");
        private bool Easy(string p) => AuthState.CurrentUser?.HasClaim("permission", p) ?? false;

        private sealed class JobForm
        {
            public int? Id { get; set; }
            [Required(ErrorMessage = "Title is required.")]
            public string Title { get; set; } = string.Empty;
            public string TitleAr { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
            public string DescriptionAr { get; set; } = string.Empty;
            public string Experience { get; set; } = string.Empty;
            public bool IsActive { get; set; } = true;
            public int SortOrder { get; set; }
        }

    }
}
