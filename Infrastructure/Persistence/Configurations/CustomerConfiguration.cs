using BrilliantSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BrilliantSystem.Infrastructure.Persistence.Configurations;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.OwnsMany(c => c.ContactPeople, contact =>
        {
            contact.ToTable("CustomerContactPeople");
            contact.Property(p => p.Name).HasMaxLength(100);
            contact.Property(p => p.Title).HasMaxLength(100);
            contact.Property(p => p.PhoneNumber).HasMaxLength(30);
            contact.Property(p => p.Email).HasMaxLength(200);
        });
    }
}
