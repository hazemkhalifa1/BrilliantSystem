using BrilliantSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BrilliantSystem.Infrastructure.Persistence.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasMany(p => p.ProductWarehouses)
                   .WithOne(pw => pw.Product)
                   .HasForeignKey(pw => pw.ProductId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(p => p.Transactions)
                   .WithOne(t => t.Product)
                   .HasForeignKey(t => t.ProductId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(p => p.Brand)
                   .WithMany(b => b.Products)
                   .HasForeignKey(p => p.BrandId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Self-referencing many-to-many: the extra products bundled with a
            // product. One directional (no inverse navigation on Product). With a
            // one-sided skip nav EF pairs the declared nav with the LEFT lambda,
            // so the owner product goes under ProductId (checked by round-trip).
            builder.HasMany(p => p.AdditionalItems)
                   .WithMany()
                   .UsingEntity<Dictionary<string, object>>(
                       "ProductAdditionalItem",
                       j => j.HasOne<Product>().WithMany().HasForeignKey("AdditionalItemId")
                             .OnDelete(DeleteBehavior.Restrict),
                       j => j.HasOne<Product>().WithMany().HasForeignKey("ProductId")
                             .OnDelete(DeleteBehavior.Cascade),
                       j => j.HasKey("ProductId", "AdditionalItemId"));

            builder.Property(e => e.PurchasePrice)
                   .HasPrecision(18, 4);

            builder.Property(e => e.SellingPrice)
                   .HasPrecision(18, 4);
        }
    }
}
