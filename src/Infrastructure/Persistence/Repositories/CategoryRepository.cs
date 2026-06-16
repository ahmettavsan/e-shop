using EShop.Application.Abstractions;
using EShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EShop.Infrastructure.Persistence.Repositories;

public class CategoryRepository : ICategoryRepository
{
  private readonly AppDbContext _db;

  public CategoryRepository(AppDbContext db)
  {
    this._db = db;
  }

  public Task AddAsync(Category category, CancellationToken ct = default)
  {
    _db.Categories.Add(category);
    return Task.CompletedTask;
  }

  public async Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken ct = default)
  {
    //   Normalde EF, sorguyla gelen her entity'yi
    //   change tracker'a koyar (sonra değiştirip kaydedebil diye). Ama sadece okuyup gösterecekseniz bu gereksiz yük.
    //   AsNoTracking → "bunları takip etme" → daha hızlı, daha az bellek. Okuma sorgularında varsayılan tercihin
    //   olsun.
    return await _db.Categories.AsNoTracking().ToListAsync(cancellationToken: ct);
  }

  // I/O işlemini bekleyip içindeki gerçek veriyi (örneğin bir string veya User nesnesini) çıkartırsınız.
  //  Metodun dönüş türü de doğrudan o veri türü olur,
  //  ancak metot asenkron olduğu için imzası async Task<T> şeklinde kalır.

  public async Task<Category?> GetByIdAsync(int id, CancellationToken ct = default)
  {
    //Find async önce changetracker'a bakar eğer entity varsa db sorgulaması yapmaz
    return await _db.Categories.FindAsync(new object[] { id }, cancellationToken: ct);
  }
}
