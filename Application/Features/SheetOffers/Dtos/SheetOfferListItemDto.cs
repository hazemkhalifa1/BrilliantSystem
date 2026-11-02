using BrilliantSystem.Domain.Entities;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.SheetOffers.Dtos
{
    /// <summary>
    /// Light projection used by the sheet offers list: just the columns the
    /// table shows, without the areas/items of the document.
    /// </summary>
    public class SheetOfferListItemDto
    {
        public Guid Id { get; set; }
        public Guid ProjectId { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Entity { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string SalesEngineer { get; set; } = string.Empty;
        public string TechEngineer { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public decimal TotalPriceIncVAT { get; set; }

        public static Expression<Func<SheetOffer, SheetOfferListItemDto>> ToDto =>
            s => new SheetOfferListItemDto
            {
                Id = s.Id,
                ProjectId = s.ProjectId,
                Code = s.Code,
                Entity = s.Entity,
                SalesEngineer = s.SalesEngineer.Name,
                TechEngineer = s.TechEngineer.Name,
                CustomerName = s.Project.Customer.Name,
                Date = s.Date,
                TotalPriceIncVAT = s.TotalPriceIncVAT
            };
    }
}
