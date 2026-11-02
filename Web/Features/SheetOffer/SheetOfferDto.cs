namespace BrilliantSystem.Web.Models;

/// <summary>
/// Mirrors Application.Features.SheetOffers.Dtos.SheetOfferDto.
/// </summary>
public class SheetOfferDto
{
    public Guid Id { get; set; }
    public string Entity { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string AttentionTo { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public decimal TotalPriceExVAT { get; set; }
    public decimal VAT14 { get; set; }
    public decimal TotalPriceIncVAT { get; set; }
    public string Warranty { get; set; } = string.Empty;
    public string Payments { get; set; } = string.Empty;
    public string InstallationDate { get; set; } = string.Empty;
    public string SupplyDate { get; set; } = string.Empty;
    public string OfferValidity { get; set; } = string.Empty;
    public string Note { get; set; } = string.Empty;
    public string TechEngineerName { get; set; } = string.Empty;
    public string GeneralManagerName { get; set; } = string.Empty;
    public string SalesEngineerName { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public Guid TechEngineerId { get; set; }
    public Guid GeneralManagerId { get; set; }
    public Guid SalesEngineerId { get; set; }
    public Guid ProjectId { get; set; }
    public List<SheetOfferAreaDto> SheetOfferAreaDtos { get; set; } = new();
}

/// <summary>
/// Mirrors Application.Features.SheetOffers.Dtos.SheetOfferAreaDto.
/// </summary>
public class SheetOfferAreaDto
{
    public string AreaName { get; set; } = string.Empty;
    public bool PageBreakBefore { get; set; }
    public List<SheetOfferAreaItemDto> SheetOfferAreaItemDtos { get; set; } = new();
}

/// <summary>
/// Mirrors Application.Features.SheetOffers.Dtos.SheetOfferAreaItemDto.
/// </summary>
public class SheetOfferAreaItemDto
{
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Supply { get; set; } = string.Empty;
    public bool PageBreakBefore { get; set; }
    public Guid? ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ProductDescription { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal Price { get; set; }
    public string Units { get; set; } = string.Empty;
    public decimal TotalPrice { get; set; }
}

/// <summary>
/// Body of POST api/SheetOffers (mirrors CreateSheetOfferCommand).
/// </summary>
public class SheetOfferSaveRequest
{
    public string Entity { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string AttentionTo { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public decimal TotalPriceExVAT { get; set; }
    public decimal VAT14 { get; set; }
    public bool IsNewRev { get; set; }
    public decimal TotalPriceIncVAT { get; set; }
    public string Warranty { get; set; } = string.Empty;
    public string Payments { get; set; } = string.Empty;
    public string InstallationDate { get; set; } = string.Empty;
    public string SupplyDate { get; set; } = string.Empty;
    public string OfferValidity { get; set; } = string.Empty;
    public string Note { get; set; } = string.Empty;
    public Guid TechEngineerId { get; set; }
    public Guid GeneralManagerId { get; set; }
    public Guid SalesEngineerId { get; set; }
    public Guid ProjectId { get; set; }
    public List<SheetOfferAreaRequest> SheetOfferAreas { get; set; } = new();
}

/// <summary>
/// Mirrors Application.Features.SheetOffers.Dtos.CommandSheetOfferAreas.
/// </summary>
public class SheetOfferAreaRequest
{
    public string AreaName { get; set; } = string.Empty;
    public bool PageBreakBefore { get; set; }
    public List<SheetOfferAreaItemRequest> SheetOfferAreaItems { get; set; } = new();
}

/// <summary>
/// Mirrors Application.Features.SheetOffers.Dtos.CommandSheetOfferAreaItems.
/// </summary>
public class SheetOfferAreaItemRequest
{
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Supply { get; set; } = string.Empty;
    public bool PageBreakBefore { get; set; }
    public Guid? ProductId { get; set; }
    public decimal Quantity { get; set; }
    public decimal Price { get; set; }
    public string Units { get; set; } = string.Empty;
}

/// <summary>
/// Mirrors Application.Features.SheetOffers.Dtos.SheetOfferListItemDto:
/// the light row used by the list (no areas/items).
/// </summary>
public class SheetOfferListItemDto
{
    public Guid Id { get; set; }
    public Guid ProjectId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Entity { get; set; } = string.Empty;
    public string SalesEngineer { get; set; } = string.Empty;
    public string TechEngineer { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public decimal TotalPriceIncVAT { get; set; }
}

/// <summary>
/// Mirrors Application.Features.SheetOffers.Dtos.SheetOfferFamilyDto:
/// one offer plus its older revisions, newest first.
/// </summary>
public class SheetOfferFamilyDto
{
    public string Key { get; set; } = string.Empty;
    public Guid ProjectId { get; set; }
    public List<SheetOfferListItemDto> Revisions { get; set; } = new();

    /// <summary>Newest revision — the row that is always visible.</summary>
    public SheetOfferListItemDto? Current => Revisions.Count > 0 ? Revisions[0] : null;

    public IEnumerable<SheetOfferListItemDto> Older => Revisions.Skip(1);

    public int RevisionCount => Revisions.Count;
}

/// <summary>
/// Mirrors Application.Features.SheetOffers.Dtos.SheetOfferFamilyPageDto.
/// </summary>
public class SheetOfferFamilyPageDto
{
    public List<SheetOfferFamilyDto> Items { get; set; } = new();
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public int TotalFamilies { get; set; }
    public int TotalOffers { get; set; }
    public int TotalPages { get; set; }
}
