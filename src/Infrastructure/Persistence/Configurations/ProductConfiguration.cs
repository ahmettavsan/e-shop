using EShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EShop.Infrastructure.Persistence.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
  public void Configure(EntityTypeBuilder<Product> builder)
  {
    builder.ToTable("products").HasKey(p => p.Id);
    builder.Property(p => p.Name).IsRequired().HasMaxLength(200);

    builder.Property(p => p.Sku).IsRequired().HasMaxLength(50);

    builder.HasIndex(p => p.Sku).IsUnique();

    builder.Property(p => p.Price).HasPrecision(18, 2);

    builder
      .HasOne(p => p.Category)
      .WithMany(c => c.Products)
      .HasForeignKey(p => p.CategoryId)
      .OnDelete(DeleteBehavior.Restrict);
  }
}

// ürünü olan bir kategori silinemez (önce ürünleri taşı/sil). Alternatifler: Cascade (kategoriyle ürünleri de sil
