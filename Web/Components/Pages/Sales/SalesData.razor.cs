using BrilliantSystem.Web.Components.Shared;
using BrilliantSystem.Web.Models;
using BrilliantSystem.Web.Services;
using Microsoft.AspNetCore.Components;
using System.ComponentModel.DataAnnotations;

namespace BrilliantSystem.Web.Components.Pages.Sales
{
    public partial class SalesData
    {

        public StatusBar status = default!;
        public ConfirmDialog confirm = default!;

        private static readonly string[] Locations =
        {
        "بدر",
        "العاشر",
        "الإسماعيلية",
        "اكتوبر"
    };

        private static readonly string[] FactoryTypes =
        {
        "مصنع عزل ونسيج",
        "مصنع بلاستيك",
        "مصنع احذية",
        "مصنع كيماويات",
        "مصنع ادوية",
        "مصنع حديد",
        "مصنع اسمنت",
        "مصنع اغذية",
        "مصنع اجهزة كهربائية",
        "مصنع مراتب",
        "مصنع تعبئة وتغليف",
        "مصنع زجاج",
        "مصنع اثاث",
        "مصنع upvc"
    };

        // Keeps a value that already exists in the database selectable even if it
        // was saved before this list was fixed.
        private static IEnumerable<string> WithCurrent(string[] options, string? current)
            => string.IsNullOrEmpty(current) || options.Contains(current)
                ? options
                : options.Append(current);

        private List<SalesDataDto> items = new();

        private bool loading = true;
        private string search = string.Empty;
        private int page = 1;
        private int pageSize = 20;
        private int totalCount;
        private int totalPages;
        private bool hasNext;

        private SalesDataForm? editing;
        private bool isEdit;
        private string? formError;

        private SalesDataDto? boqItem;
        private BoqForm? boqForm;
        private bool boqSaving;

        protected override void OnInitialized() => Loc.OnLanguageChanged += StateHasChanged;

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
                var paged = await Api.GetAllAsync(search, page, pageSize);
                items = paged?.Items ?? new();
                totalCount = paged?.TotalCount ?? 0;
                totalPages = paged?.TotalPages ?? 0;
                hasNext = paged?.HasNext ?? false;
            }
            catch (ApiException ex) { status.Error(ex.Message); }
            finally { loading = false; StateHasChanged(); }
        }

        private void OpenCreate()
        {
            if (!CanCreate) return;
            isEdit = false;
            formError = null;
            editing = new SalesDataForm
            {
                ContactPeople = new List<ContactPersonDto> { new() }
            };
        }

        private void OpenEdit(SalesDataDto item)
        {
            if (!CanUpdate) return;
            isEdit = true;
            formError = null;
            editing = new SalesDataForm
            {
                Id = item.Id,
                Location = item.Location,
                FactoryType = item.FactoryType,
                FactoryName = item.FactoryName,
                FactoryStatus = item.FactoryStatus,
                ContactPeople = item.ContactPeople.Select(cp => new ContactPersonDto
                {
                    Name = cp.Name,
                    Title = cp.Title,
                    PhoneNumber = cp.PhoneNumber,
                    Email = cp.Email
                }).ToList(),
                Question = item.Question
            };
        }

        private void CloseEditor()
        {
            editing = null;
            formError = null;
        }

        private void AddContact() => editing?.ContactPeople.Add(new ContactPersonDto());

        private void RemoveContact(int index)
        {
            if (editing is null || index < 0 || index >= editing.ContactPeople.Count) return;
            editing.ContactPeople.RemoveAt(index);
        }

        private static bool HasContactData(ContactPersonDto contact)
            => !string.IsNullOrWhiteSpace(contact.Name)
               || !string.IsNullOrWhiteSpace(contact.Title)
               || !string.IsNullOrWhiteSpace(contact.PhoneNumber)
               || !string.IsNullOrWhiteSpace(contact.Email);

        private static string Clean(string? value) => value?.Trim() ?? string.Empty;

        private void OpenBoq(SalesDataDto item)
        {
            if (!CanRequestBoq || item.RequestId is not null) return;
            boqItem = item;
            boqForm = new BoqForm();
        }

        private void ViewBoq(SalesDataDto item)
        {
            if (item.RequestId is null) return;
            Nav.NavigateTo($"/administration/boqrequest/{item.RequestId}");
        }

        private void ViewDetails(SalesDataDto item)
        {
            if (!CanView) return;
            Nav.NavigateTo($"/sales/data/{item.Id}");
        }

        private void CloseBoq()
        {
            if (boqSaving) return;
            boqItem = null;
            boqForm = null;
        }

        private async Task SubmitBoq()
        {
            if (boqItem is null || boqForm is null || boqSaving) return;
            boqSaving = true;
            try
            {
                await BoqApi.CreateAsync(boqItem.Id, boqForm.Description);
                status.Success(Loc.T("salesData.boqCreated"));
                boqItem = null;
                boqForm = null;
                await Load();
            }
            catch (ApiException ex) { status.Error(ex.Message); }
            finally { boqSaving = false; }
        }

        private async Task Save()
        {
            if (editing is null) return;
            formError = null;

            var contacts = new List<ContactPersonDto>();
            for (var i = 0; i < editing.ContactPeople.Count; i++)
            {
                var contact = editing.ContactPeople[i];
                if (!HasContactData(contact)) continue;

                var name = Clean(contact.Name);
                var title = Clean(contact.Title);
                var phone = Clean(contact.PhoneNumber);
                var email = Clean(contact.Email);

                if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(phone))
                {
                    formError = Loc.T("salesData.contactRequired", i + 1);
                    return;
                }

                if (!string.IsNullOrWhiteSpace(email) && !new EmailAddressAttribute().IsValid(email))
                {
                    formError = Loc.T("customers.contactEmailInvalid", i + 1);
                    return;
                }

                contacts.Add(new ContactPersonDto
                {
                    Name = name,
                    Title = title,
                    PhoneNumber = phone,
                    Email = string.IsNullOrWhiteSpace(email) ? null : email
                });
            }

            try
            {
                var req = new SalesDataSaveRequest
                {
                    Location = editing.Location,
                    FactoryType = editing.FactoryType,
                    FactoryName = editing.FactoryName,
                    FactoryStatus = editing.FactoryStatus,
                    ContactPeople = contacts,
                    Question = editing.Question
                };

                if (isEdit) await Api.UpdateAsync(editing.Id, req);
                else await Api.CreateAsync(req);

                status.Success(isEdit ? Loc.T("salesData.updated") : Loc.T("salesData.created"));
                editing = null;
                await Load();
            }
            catch (ApiException ex) { formError = ex.Message; }
        }

        private Task AskDelete(SalesDataDto item)
        {
            if (!CanDelete) return Task.CompletedTask;
            return InvokeAsync(() => confirm.Show(
                Loc.T("salesData.deleteTitle"),
                string.Format(Loc.T("salesData.deleteConfirm"), item.FactoryName),
                async () =>
                {
                    try
                    {
                        await Api.DeleteAsync(item.Id);
                        status.Success(Loc.T("salesData.deleted"));
                        await Load();
                    }
                    catch (ApiException ex) { status.Error(ex.Message); }
                }));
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

        private async Task ClearFilters()
        {
            search = string.Empty;
            page = 1;
            await Load();
        }

        private sealed class SalesDataForm
        {
            public Guid Id { get; set; }

            [Required(ErrorMessage = "Factory name is required.")]
            public string FactoryName { get; set; } = string.Empty;

            [Required(ErrorMessage = "Factory type is required.")]
            public string FactoryType { get; set; } = string.Empty;

            [Required(ErrorMessage = "Factory status is required.")]
            public string FactoryStatus { get; set; } = string.Empty;

            [Required(ErrorMessage = "Location is required.")]
            public string Location { get; set; } = string.Empty;

            public List<ContactPersonDto> ContactPeople { get; set; } = new();

            [Required(ErrorMessage = "Question is required.")]
            public string Question { get; set; } = string.Empty;
        }

        private sealed class BoqForm
        {
            [StringLength(1000, ErrorMessage = "Description is too long (max 1000 characters).")]
            public string? Description { get; set; }
        }

        private bool CanView => Easy("Sales.SalesData.View");
        private bool CanCreate => Easy("Sales.SalesData.Create");
        private bool CanUpdate => Easy("Sales.SalesData.Update");
        private bool CanDelete => Easy("Sales.SalesData.Delete");
        private bool CanRequestBoq => Easy("Sales.BOQRequests.Create");
        private bool Easy(string p) => AuthState.CurrentUser?.IsInRole("Admin") == true || AuthState.CurrentUser?.HasClaim("permission", p) == true;
    }
}
