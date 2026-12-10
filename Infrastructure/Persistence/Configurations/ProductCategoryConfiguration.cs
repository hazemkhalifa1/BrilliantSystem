using BrilliantSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BrilliantSystem.Infrastructure.Persistence.Configurations
{
    public class ProductCategoryConfiguration : IEntityTypeConfiguration<ProductCategory>
    {
        public void Configure(EntityTypeBuilder<ProductCategory> builder)
        {
            builder.Property(c => c.Name)
                   .HasMaxLength(100);

            builder.HasOne(c => c.Brand)
                   .WithMany(b => b.Categories)
                   .HasForeignKey(c => c.BrandId)
                   .OnDelete(DeleteBehavior.Cascade);

            // A category can belong to one or more industry sectors; deleting a sector
            // that is still used by categories is blocked by the delete handler (and
            // Restrict at the DB level).
            builder.HasMany(c => c.Sectors)
                   .WithMany(s => s.Categories)
                   .UsingEntity<Dictionary<string, object>>(
                       "ProductCategorySectors",
                       r => r.HasOne<Sector>()
                             .WithMany()
                             .HasForeignKey("SectorId")
                             .OnDelete(DeleteBehavior.Restrict),
                       l => l.HasOne<ProductCategory>()
                             .WithMany()
                             .HasForeignKey("ProductCategoryId")
                             .OnDelete(DeleteBehavior.Cascade),
                       j =>
                       {
                           j.HasKey("ProductCategoryId", "SectorId");
                           j.ToTable("ProductCategorySectors");
                       });

            // A category must not silently wipe its products: the FK in the DB is
            // NO ACTION and the delete handler refuses when the category still
            // has products (same guard lives in the brand delete handler).
            builder.HasMany(c => c.Products)
                   .WithOne(p => p.Category)
                   .HasForeignKey(p => p.CategoryId)
                   .OnDelete(DeleteBehavior.ClientSetNull);

            // Category tree (unlimited depth): parent must live in the same brand.
            // Restrict — deleting a parent is refused by the handler while children exist.
            builder.HasOne(c => c.Parent)
                   .WithMany(c => c.Children)
                   .HasForeignKey(c => c.ParentCategoryId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
