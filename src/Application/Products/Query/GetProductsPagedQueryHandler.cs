using EShop.Application.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace EShop.Application.Products;

public class GetProductsPagedQueryHandler
{
  private readonly IApplicationDbContext _applicationDbContext;

  public GetProductsPagedQueryHandler(IApplicationDbContext applicationDbContext) =>
    _applicationDbContext = applicationDbContext;

  public async Task<PagedResult<ProductDto>> Handle(int page, int pageSize, CancellationToken ct)
  {
    var totalCount = await _applicationDbContext.Products.CountAsync(ct);

    var items = await _applicationDbContext
      .Products.AsNoTracking()
      .OrderBy(p => p.Id)
      .Skip((page - 1) * pageSize)
      .Take(pageSize)
      .Select(p => new ProductDto(p.Id, p.Name, p.Sku, p.Price, p.Stock, p.Category.Name))
      .ToListAsync(ct);

    return new PagedResult<ProductDto>(items, page, pageSize, totalCount);
  }
}
