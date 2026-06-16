using EShop.Application.Abstractions;
using EShop.Application.Products;
using Microsoft.EntityFrameworkCore;

public class GetProductsQueryHandler
{
  private readonly IApplicationDbContext _applicationDbContext;

  public GetProductsQueryHandler(IApplicationDbContext applicationDbContext) =>
    _applicationDbContext = applicationDbContext;

  public async Task<IReadOnlyList<ProductDto>> Handle(CancellationToken ct)
  {
    return await _applicationDbContext
      .Products.AsNoTracking()
      .Select(p => new ProductDto(p.Id, p.Name, p.Sku, p.Price, p.Stock, p.Category.Name))
      .ToListAsync(ct);

    // ilişkili tam entity'yi nesne grafiğine yükler. Projeksiyon (Select) ise sadece referans ettiğin alanları
  }
}
