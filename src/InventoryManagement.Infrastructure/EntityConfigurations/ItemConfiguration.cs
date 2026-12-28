using InventoryManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InventoryManagement.Infrastructure.EntityConfigurations;

public class ItemConfiguration : IEntityTypeConfiguration<Item>
{
    public void Configure(EntityTypeBuilder<Item> builder)
    {
        builder.HasKey(i => i.Id);
        builder.Property(i => i.Sku).HasMaxLength(64);
        builder.HasIndex(i => i.Sku).IsUnique();
        builder.Property(i => i.Name).HasMaxLength(200);
        builder.Property(i => i.Description).HasMaxLength(2000);
        builder.Property(i => i.Category).HasMaxLength(100);
        builder.Property(i => i.Photo).HasMaxLength(500);
        builder.Property(i => i.Unit).HasMaxLength(20);
        builder.Property(i => i.Cost).HasPrecision(18, 4);
        builder.Property(i => i.RetailPrice).HasPrecision(18, 4);
        builder.Property(i => i.Barcode).HasMaxLength(50);
        builder.HasIndex(i => i.Barcode).IsUnique().HasFilter("[Barcode] IS NOT NULL");
    }
}
