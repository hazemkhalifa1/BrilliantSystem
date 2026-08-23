using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.SheetOffers.Dtos;
using BrilliantSystem.Domain.Entities;

namespace BrilliantSystem.Application.Features.SheetOffers.Commands.CreateSheetOffer
{
    public record CreateSheetOfferCommand : IQuery<SheetOfferDto>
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
        public DateTime InstallationDate { get; set; }
        public DateTime SupplyDate { get; set; }
        public DateTime OfferValidity { get; set; }
        public string Note { get; set; } = string.Empty;
        public Guid TechEngineerId { get; set; }
        public Guid GeneralManagerId { get; set; }
        public Guid CustomerId { get; set; }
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
                CustomerId = command.CustomerId,
                SheetOfferAreas = command.SheetOfferAreas.Select(a => new SheetOfferArea
                {
                    AreaName = a.AreaName,
                    Supply = a.Supply,
                    WithIsolationsAndInstallations = a.WithIsolationsAndInstallations,
                    SheetOfferAreaItems = a.SheetOfferAreaItems.Select(i => new SheetOfferAreaItem
                    {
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
