using BrilliantSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BrilliantSystem.Infrastructure.Persistence.Configurations
{
    public class SheetOfferConfiguration : IEntityTypeConfiguration<SheetOffer>
    {
        public void Configure(EntityTypeBuilder<SheetOffer> builder)
        {
            builder.HasOne(so => so.TechEngineer)
                .WithMany()
                .HasForeignKey(so => so.TechEngineerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(so => so.GeneralManager)
                .WithMany()
                .HasForeignKey(so => so.GeneralManagerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.OwnsMany(so => so.SheetOfferAreas, area =>
            {
                area.WithOwner(a => a.SheetOffer)
                    .HasForeignKey(a => a.SheetOfferId);
                area.OwnsMany(a => a.SheetOfferAreaItems, item =>
                {
                    item.WithOwner(i => i.SheetOfferArea);

                    item.HasOne(i => i.Product)
                        .WithMany()
                        .HasForeignKey(i => i.ProductId)
                        .IsRequired(false);

                    item.Property(e => e.Code)
                        .HasMaxLength(20);

                    item.Property(e => e.Description)
                        .HasMaxLength(1000);

                    item.Property(e => e.Price)
                        .HasPrecision(18, 4);

                    item.Property(e => e.Quantity)
                        .HasPrecision(18, 4);
                });
            });

            builder.Property(e => e.TotalPriceExVAT)
                   .HasPrecision(18, 4);

            builder.Property(e => e.VAT14)
                   .HasPrecision(18, 4);

            builder.Property(e => e.TotalPriceIncVAT)
                   .HasPrecision(18, 4);

        }
    }
}
