using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.SheetOffers.Dtos;
using BrilliantSystem.Domain.Entities;

namespace BrilliantSystem.Application.Features.SheetOffers.Commands.CreateSheetOffer
{
    public record CreateSheetOfferCommand : IQuery<string>
    {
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
        public Guid TechEngineerId { get; set; }
        public Guid GeneralManagerId { get; set; }
        public Guid SalesEngineerId { get; set; }
        public Guid ProjectId { get; set; }
        public List<CommandSheetOfferAreas> SheetOfferAreas { get; set; } = new List<CommandSheetOfferAreas>();

        public static SheetOffer ToEntity(CreateSheetOfferCommand command)
        {
            return new SheetOffer
            {
                Entity = command.Entity,
                Date = command.Date,
                AttentionTo = command.AttentionTo,
                Code = command.Code,
                TotalPriceExVAT = command.TotalPriceExVAT,
                VAT14 = command.VAT14,
                TotalPriceIncVAT = command.TotalPriceIncVAT,
                Warranty = command.Warranty,
                Payments = command.Payments,
                InstallationDate = command.InstallationDate,
                SupplyDate = command.SupplyDate,
                OfferValidity = command.OfferValidity,
                Note = command.Note,
                TechEngineerId = command.TechEngineerId,
                GeneralManagerId = command.GeneralManagerId,
                SalesEngineerId = command.SalesEngineerId,
                ProjectId = command.ProjectId,
                SheetOfferAreas = command.SheetOfferAreas.Select(a => new SheetOfferArea
                {
                    AreaName = a.AreaName,
                    PageBreakBefore = a.PageBreakBefore,
                    SheetOfferAreaItems = a.SheetOfferAreaItems.Select(i => new SheetOfferAreaItem
                    {
                        Code = i.Code,
                        Description = i.Description,
                        Supply = i.Supply,
                        WithIsolationsAndInstallations = i.WithIsolationsAndInstallations,
                        PageBreakBefore = i.PageBreakBefore,
                        ProductId = i.ProductId,
                        Quantity = i.Quantity,
                        Price = i.Price,
                        Units = i.Units
                    }).ToList()
                }).ToList()
            };
        }
    }
}
