using EShop.Application.Abstractions;
using EShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EShop.Infrastructure.Persistence;

public class AppDbContext : DbContext, IUnitOfWork, IApplicationDbContext
{
  public AppDbContext(DbContextOptions<AppDbContext> options)
    : base(options) { }

  public DbSet<Category> Categories => Set<Category>();
  public DbSet<Product> Products => Set<Product>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    // Bu satır, bu assembly'deki tüm
    //   IEntityTypeConfiguration<> sınıflarını otomatik bulup
    //   uygular — yani birazdan yazacağımız
    //   CategoryConfiguration kendiliğinden devreye girer,
    //   burayı her entity için elle doldurmana gerek kalmaz
    modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
  }
}
