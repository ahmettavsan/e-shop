using EShop.Application.Abstractions;
using EShop.Application.Products;
using Microsoft.EntityFrameworkCore;

namespace EShop.Application.Categories;

public class GetCategoriesWithProductsNaiveQueryHandler
{
  private readonly IApplicationDbContext _applicationDbContext;

  public GetCategoriesWithProductsNaiveQueryHandler(IApplicationDbContext applicationDbContext) =>
    _applicationDbContext = applicationDbContext;

  //n+1 problemi önce categoryleri çektik sonrasında her bir category için database'e istek attık 100 category varsa
  //ürünlerini çekmek içinde 100+1 istek atmış olduk
  public async Task<IReadOnlyList<CategoryWithProductsDto>> Handle(CancellationToken ct)
  {
    var categories = await _applicationDbContext.Categories.AsNoTracking().ToListAsync();
    var result = new List<CategoryWithProductsDto>();
    foreach (var c in categories)
    {
      var products = await _applicationDbContext
        .Products.AsNoTracking()
        .Where(p => p.CategoryId == c.Id)
        .Select(p => new ProductDto(p.Id, p.Name, p.Sku, p.Price, p.Stock, c.Name))
        .ToListAsync(ct);

      result.Add(new CategoryWithProductsDto(c.Name, products));
    }
    return result;
  }
}
