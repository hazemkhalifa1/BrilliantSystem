using BrilliantSystem.Domain.Entities;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.SheetOffers.Dtos
{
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
        public string SalesEngineerName { get; set; } = string.Empty;
        public string GeneralManagerName { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public Guid TechEngineerId { get; set; }
        public Guid SalesEngineerId { get; set; }
        public Guid GeneralManagerId { get; set; }
        public Guid ProjectId { get; set; }
        public List<SheetOfferAreaDto> SheetOfferAreaDtos { get; set; } = new List<SheetOfferAreaDto>();

        public static Expression<Func<SheetOffer, SheetOfferDto>> ToDto =>
            s => new SheetOfferDto
            {
                Id = s.Id,
                Entity = s.Entity,
                Date = s.Date,
                AttentionTo = s.AttentionTo,
                Code = s.Code,
                TotalPriceExVAT = s.TotalPriceExVAT,
                VAT14 = s.VAT14,
                TotalPriceIncVAT = s.TotalPriceIncVAT,
                Warranty = s.Warranty,
                Payments = s.Payments,
                InstallationDate = s.InstallationDate,
                SupplyDate = s.SupplyDate,
                OfferValidity = s.OfferValidity,
                Note = s.Note,
                TechEngineerName = s.TechEngineer.Name,
                GeneralManagerName = s.GeneralManager.Name,
                SalesEngineerName = s.SalesEngineer.Name,
                CustomerName = s.Project.Customer.Name,
                TechEngineerId = s.TechEngineerId,
                GeneralManagerId = s.GeneralManagerId,
                SalesEngineerId = s.SalesEngineerId,
                ProjectId = s.ProjectId,
                SheetOfferAreaDtos = s.SheetOfferAreas.Select(a => new SheetOfferAreaDto
                {
                    AreaName = a.AreaName,
                    PageBreakBefore = a.PageBreakBefore,
                    SheetOfferAreaItemDtos = a.SheetOfferAreaItems.Select(i => new SheetOfferAreaItemDto
                    {
                        Code = i.Code,
                        Description = i.Description,
                        Supply = i.Supply,
                        WithIsolationsAndInstallations = i.WithIsolationsAndInstallations,
                        PageBreakBefore = i.PageBreakBefore,
                        ProductId = i.ProductId,
                        ProductName = i.Product != null ? i.Product.Name : string.Empty,
                        ProductDescription = i.Product != null ? i.Product.Description : string.Empty,
                        Quantity = i.Quantity,
                        Price = i.Price,
                        Units = i.Units,
                        TotalPrice = i.TotalPrice
                    }).ToList()
                }).ToList()
            };
    }
}
