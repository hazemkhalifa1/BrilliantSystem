using BrilliantSystem.Web.Components.Shared;
using BrilliantSystem.Web.Models;
using BrilliantSystem.Web.Services;
using Microsoft.AspNetCore.Components.Forms;

namespace BrilliantSystem.Web.Components.Pages.PurchaseOrder
{
    public partial class PurchaseOrderEdit
    {

        protected override void OnInitialized() => Loc.OnLanguageChanged += StateHasChanged;

        public StatusBar status = default!;

        private bool loading = true;
        private bool submitting;
        private string? formError;
        private Guid? supplierIdString;
        private static Guid SupplierId(SupplierNameDto e) => e.Id;
        private static string SupplierName(SupplierNameDto e) => e.Name;
        private int PurchaseOrderType = 0;
        private DateOnly? arrivedDate = DateOnly.FromDateTime(DateTime.Now);
        private string? description;
        private string? payment;
        private IBrowserFile? attachmentFile;
        private readonly List<SupplierNameDto> supplierOptions = new();
        private readonly List<ProductNameDto> productOptions = new();
        private readonly List<Line> lines = new();
        private readonly List<string> paymentOptions = new()
    {
        "50% down payment, 30% Upon delivery, 20% after installation",
        "50% down payment, 40% Upon delivery, 10% after installation",
        "70% Down Payment, 30% Upon Delivery",
        "100% on delivery"
    };

        private bool CanCreate => AuthState.CurrentUser?.HasClaim("permission", "Purchasing.Orders.Create") ?? false;

        private decimal GrandTotal => lines.Sum(LineTotal);

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (!firstRender) return;

            loading = true;
            try
            {
                var suppliers = await Suppliers.GetNamesAsync(PurchaseOrderType);
                var products = await Products.GetNamesAsync();
                supplierOptions.AddRange(suppliers ?? new List<SupplierNameDto>());
                productOptions.AddRange(products ?? new List<ProductNameDto>());
                AddLine();
            }
            catch (ApiException ex) { status.Error(ex.Message); }

            loading = false;
            StateHasChanged();
        }

        private async Task OnPurchaseOrderTypeChange()
        {
            supplierIdString = null;
            supplierOptions.Clear();
            formError = null;

            if (PurchaseOrderType == 0) return;

            try
            {
                var suppliers = await Suppliers.GetNamesAsync(PurchaseOrderType);
                supplierOptions.AddRange(suppliers ?? new List<SupplierNameDto>());
            }
            catch (ApiException ex) { status.Error(ex.Message); }
        }

        private string TypeLabel(int value) => value switch
        {
            1 => Loc.T("poOrder.typeWarehouse"),
            2 => Loc.T("poOrder.typeAdministrative"),
            _ => value.ToString()
        };

        private static Guid ProductId(ProductNameDto p) => p.Id;

        private static string ProductLabel(ProductNameDto p) => p.Name;

        private static decimal LineTotal(Line line) => line.Quantity * (line.Price ?? 0m);

        private void AddLine() => lines.Add(new Line());

        private void RemoveLine(Line line) => lines.Remove(line);

        private void OnFileSelected(IBrowserFile? file) => attachmentFile = file;

        private async Task Submit()
        {
            if (submitting) return;
            formError = null;
            foreach (var line in lines) line.Error = null;

            if (PurchaseOrderType != 1 && PurchaseOrderType != 2)
            {
                formError = Loc.T("poEdit.typeRequired");
                return;
            }

            var supplierId = supplierIdString;

            // Warehouse orders must reference a real supplier; administrative orders may have none.
            if (!supplierId.HasValue && PurchaseOrderType == 1)
            {
                formError = Loc.T("poEdit.supplierRequired");
                return;
            }

            if (lines.Count == 0)
            {
                formError = Loc.T("poEdit.itemsRequired");
                return;
            }

            var invalid = false;
            for (var i = 0; i < lines.Count; i++)
            {
                var line = lines[i];
                if (line.ProductId == Guid.Empty)
                    line.Error = Loc.T("poEdit.productRequired");
                else if (line.Quantity <= 0)
                    line.Error = Loc.T("poEdit.qtyMustBePositive");
                else if ((line.Price ?? 0m) <= 0m)
                    line.Error = Loc.T("poEdit.priceMustBeValid");
                else continue;

                invalid = true;
            }

            if (invalid) return;

            submitting = true;
            StateHasChanged();
            try
            {
                var req = new CreatePurchaseOrderRequest
                {
                    SupplierId = supplierId,
                    ArrivedDate = arrivedDate ?? DateOnly.FromDateTime(DateTime.Now),
                    Description = description,
                    Payment = payment ?? string.Empty,
                    PurchaseOrderType = PurchaseOrderType,
                    Items = lines.Select(l => new CreatePurchaseOrderItemRequest
                    {
                        ProductId = l.ProductId.HasValue ? l.ProductId.Value : Guid.Empty,
                        Quantity = l.Quantity,
                        Price = l.Price ?? 0m
                    }).ToList()
                };

                var ok = await Api.CreateRequestAsync(req, attachmentFile);
                if (ok)
                {
                    status.Success(Loc.T("poEdit.saved"));
                    Nav.NavigateTo("/purchasing/orders");
                }
                else
                {
                    formError = Loc.T("poEdit.save");
                }
            }
            catch (ApiException ex) { formError = ex.Message; }
            finally { submitting = false; StateHasChanged(); }
        }

        private void Back() => Nav.NavigateTo("/purchasing/orders");

        private sealed class Line
        {
            public Guid? ProductId { get; set; } = Guid.Empty;
            public decimal Quantity { get; set; } = 1;
            public decimal? Price { get; set; }
            public string? Error { get; set; }
        }
    }
}
