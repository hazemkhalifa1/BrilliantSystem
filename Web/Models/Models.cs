namespace BrilliantSystem.Web.Models;

public class BrandDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class ProductListItem
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ExternalCode { get; set; } = string.Empty;
    public string InternalCode { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string BrandName { get; set; } = string.Empty;
    public string ProductType { get; set; } = string.Empty;
    public decimal Stock { get; set; }
}

public class ProductCard
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ExternalCode { get; set; } = string.Empty;
    public string InternalCode { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string BrandName { get; set; } = string.Empty;
    public string ProductType { get; set; } = string.Empty;
    public decimal Stock { get; set; }
    public List<ProductWarehouseStock> ProductWarehouseDtos { get; set; } = new();
    public List<TransactionItem> TransactionDtos { get; set; } = new();
}

public class ProductWarehouseStock
{
    public string WarehouseName { get; set; } = string.Empty;
    public decimal Stock { get; set; }
}

public class TransactionItem
{
    public string Id { get; set; } = string.Empty;
    public string WarehouseName { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
    public decimal Quantity { get; set; }
    public string TransactionType { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
}

public class WarehouseStockInput
{
    public Guid WarehouseId { get; set; }
    public decimal Stock { get; set; }
}

public class ProductSaveRequest
{
    public string Name { get; set; } = string.Empty;
    public string ExternalCode { get; set; } = string.Empty;
    public string InternalCode { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public Guid BrandId { get; set; }
    public string ProductType { get; set; } = "FinalProduct";
    public List<WarehouseStockInput> ProductWarehouseDtos { get; set; } = new();
}

public class WarehouseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
}

public class WarehouseProductStock
{
    public string ProductName { get; set; } = string.Empty;
    public decimal Stock { get; set; }
}

public class WarehouseDetails
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public List<WarehouseProductStock> ProductWarehouseDtos { get; set; } = new();
}

public class WarehouseCreateRequest
{
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;

    [System.Text.Json.Serialization.JsonPropertyName("productWarehouses")]
    public List<ProductStockForWarehouse> ProductWarehouses { get; set; } = new();
}

public class ProductStockForWarehouse
{
    public Guid ProductId { get; set; }
    public decimal Stock { get; set; }
}

public class WarehouseUpdateRequest
{
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public List<ProductStockForWarehouse> ProductWarehouseDtos { get; set; } = new();
}

public class StockRow
{
    public Guid Id { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string WarehouseName { get; set; } = string.Empty;
    public decimal Stock { get; set; }
}

public class StockSaveRequest
{
    public Guid ProductId { get; set; }
    public Guid WarehouseId { get; set; }
    public decimal Stock { get; set; }
}

public class DepartmentDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class EmployeeDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string GraduationUniversity { get; set; } = string.Empty;
    public string TitleSpec { get; set; } = string.Empty;
    public string Level { get; set; } = string.Empty;
    public int Age { get; set; }
    public bool IsDisability { get; set; }
    public int YearsOfExperience { get; set; }
    public DateTime HiringDate { get; set; }
    public string ContractType { get; set; } = string.Empty;
    public bool SocialInsurance { get; set; }
    public bool MedicalGovInsurance { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal AnnualBalance { get; set; }
    public decimal DueBalance { get; set; }
    public decimal Salary { get; set; }
    public decimal Imprest { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public string HiringDocTypeName { get; set; } = string.Empty;
}

public class EmployeeSaveRequest
{
    public string Name { get; set; } = string.Empty;
    public string GraduationUniversity { get; set; } = string.Empty;
    public string TitleSpec { get; set; } = string.Empty;
    public int Level { get; set; }
    public int Age { get; set; }
    public bool IsDisability { get; set; }
    public int YearsOfExperience { get; set; }
    public DateTime HiringDate { get; set; } = DateTime.Today;
    public int ContractType { get; set; }
    public bool SocialInsurance { get; set; }
    public bool MedicalGovInsurance { get; set; }
    public int Status { get; set; }
    public decimal AnnualBalance { get; set; }
    public decimal DueBalance { get; set; }
    public decimal Salary { get; set; }
    public decimal Imprest { get; set; }
    public Guid HiringDocTypeId { get; set; }
    public Guid DepartmentId { get; set; }
}

public class HiringDocItem
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class HiringDocTypeDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<HiringDocItem> HiringDocDtos { get; set; } = new();
}

public class HiringDocDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string HiringDocTypeName { get; set; } = string.Empty;
}

public class HiringDocTypeSaveRequest
{
    public string Name { get; set; } = string.Empty;
    public List<HiringDocItem> HiringDocDtos { get; set; } = new();
}

public class HiringDocSaveRequest
{
    public string Name { get; set; } = string.Empty;
    public Guid HiringDocTypeId { get; set; }
}

public class EmployeeHiringDocDto
{
    public Guid Id { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string HiringDocName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public DateTime? UploadDate { get; set; }
}

public class LeaveRecordDto
{
    public Guid Id { get; set; }
    public DateOnly LeaveDate { get; set; }
    public string Reason { get; set; } = string.Empty;
    public int Days { get; set; }
    public string Notes { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
}

public class LeaveSaveRequest
{
    public DateOnly LeaveDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public int Reason { get; set; }
    public int Days { get; set; }
    public string Notes { get; set; } = string.Empty;
    public Guid EmployeeId { get; set; }
}

public class BomListItemDto
{
    public string ComponentProductName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
}

public class BomListDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string FinalProductName { get; set; } = string.Empty;
    public List<BomListItemDto> BOMListItemDtos { get; set; } = new();
}

public class BomItemInput
{
    public Guid ComponentProductId { get; set; }
    public decimal Quantity { get; set; }
}

public class BomSaveRequest
{
    public string Name { get; set; } = string.Empty;
    public Guid FinalProductId { get; set; }
    public List<BomItemInput> BOMListItems { get; set; } = new();
}

// ============ FINANCE ============

public class BankDto
{
    public Guid Id { get; set; }
    public int Code { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class BankAccountDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public Guid BankId { get; set; }
    public string BankName { get; set; } = string.Empty;
    public int AccountCode { get; set; }
    public string AccountName { get; set; } = string.Empty;
}

public class BankAccountSaveRequest
{
    public string Name { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public Guid BankId { get; set; }
}

public class PagedDto<T>
{
    public List<T> Items { get; set; } = [];
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
    public bool HasPrevious { get; set; }
    public bool HasNext { get; set; }
}

public class CustomerDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
}

public class CustomerSaveRequest
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
}

public class SupplierDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public decimal Amount { get; set; }
}

public class SupplierPurchaseOrderItem
{
    public Guid Id { get; set; }
    public DateOnly ArrivedDate { get; set; }
}

public class SupplierDetails
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public List<SupplierPurchaseOrderItem> PurchaseOrders { get; set; } = new();
}

public class SupplierSaveRequest
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public decimal Amount { get; set; }
}

public class ChartAccountDto
{
    public Guid Id { get; set; }
    public int Code { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Level { get; set; }
    public bool IsLeaf { get; set; }
    public int Type { get; set; }
    public List<ChartAccountDto> Children { get; set; } = new();
}
