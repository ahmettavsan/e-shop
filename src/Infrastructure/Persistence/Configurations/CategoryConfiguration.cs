using EShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EShop.Infrastructure.Persistence.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
  // Burada kullandığımız şey EF Core Fluent API (Fluent
  // Configuration) ile veritabanı tablosunun
  // kurallarını belirledik.
  // FluentValidation = istek daha iş katmanına girmeden,
  // kullanıcıya birden çok hatayı düzgün mesajla döner. İş
  // kuralları ve kullanıcı deneyimi burada.
  public void Configure(EntityTypeBuilder<Category> builder)
  {
    builder.ToTable("categories").HasKey(c => c.Id);
    builder.Property(c => c.Name).IsRequired().HasMaxLength(100);
    builder.Property(c => c.Description).HasMaxLength(500);
    builder.HasIndex(c => c.Name).IsUnique();
  }
}

//  EF, bu modelden bir migration üretir, o
//  migration DB şemasını oluşturur; çalışırken de DB'ye
//  değil, kendi bellekteki modeline bakıp LINQ'i SQL'e
//  çevirir.
