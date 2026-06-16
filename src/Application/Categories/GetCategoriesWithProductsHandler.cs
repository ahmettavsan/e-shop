using System.Collections.Generic;
using EShop.Application.Abstractions;
using EShop.Application.Categories;
using EShop.Application.Products;
using Microsoft.EntityFrameworkCore;

public class GetCategoriesWithProductsHandler
{
  private readonly IApplicationDbContext _applicationDbContext;

  public GetCategoriesWithProductsHandler(IApplicationDbContext applicationDbContext)
  {
    _applicationDbContext = applicationDbContext;
  }

  public async Task<IReadOnlyList<CategoryWithProductsDto>> Handle(CancellationToken ct)
  {
    return await _applicationDbContext
      .Categories.AsNoTracking()
      .Select(c => new CategoryWithProductsDto(
        c.Name,
        c.Products.Select(p => new ProductDto(p.Id, p.Name, p.Sku, p.Price, p.Stock, c.Name))
          .ToList()
      ))
      .ToListAsync();
  }
}
