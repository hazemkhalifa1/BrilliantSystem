using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.SheetOffers.Dtos;
using BrilliantSystem.Domain.Entities;

namespace BrilliantSystem.Application.Features.SheetOffers.Commands.UpdateSheetOffer
{
    public record UpdateSheetOfferCommand : IQuery<bool>
    {
        public Guid Id { get; set; }
        public string Entity { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string AttentionTo { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public decimal TotalPriceExVAT { get; set; }
        public decimal VAT14 { get; set; }
        public decimal TotalPriceIncVAT { get; set; }
        public bool IsNewRev { get; set; }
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

        public static SheetOffer ToEntity(UpdateSheetOfferCommand command, ref SheetOffer entity)
        {
            entity.Entity = command.Entity;
            entity.Date = command.Date;
            entity.AttentionTo = command.AttentionTo;
            entity.Code = command.Code;
            entity.TotalPriceExVAT = command.TotalPriceExVAT;
            entity.VAT14 = command.VAT14;
            entity.TotalPriceIncVAT = command.TotalPriceIncVAT;
            entity.Warranty = command.Warranty;
            entity.Payments = command.Payments;
            entity.InstallationDate = command.InstallationDate;
            entity.SupplyDate = command.SupplyDate;
            entity.OfferValidity = command.OfferValidity;
            entity.Note = command.Note;
            entity.TechEngineerId = command.TechEngineerId;
            entity.GeneralManagerId = command.GeneralManagerId;
            entity.SalesEngineerId = command.SalesEngineerId;
            entity.ProjectId = command.ProjectId;
            entity.SheetOfferAreas.Clear();
            foreach (var area in command.SheetOfferAreas)
            {
                var newArea = new SheetOfferArea
                {
                    AreaName = area.AreaName,
                    PageBreakBefore = area.PageBreakBefore,
                };
                foreach (var item in area.SheetOfferAreaItems)
                {
                    newArea.SheetOfferAreaItems.Add(new SheetOfferAreaItem
                    {
                        Code = item.Code,
                        Description = item.Description,
                        Supply = item.Supply,
                        WithIsolationsAndInstallations = item.WithIsolationsAndInstallations,
                        PageBreakBefore = item.PageBreakBefore,
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        Price = item.Price,
                        Units = item.Units
                    });
                }
                entity.SheetOfferAreas.Add(newArea);
            }
            return entity;
        }
    }
}
