using EShop.Application.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace EShop.Application.Categories;

public class CategorySummaryHandler
{
  private readonly IApplicationDbContext _applicationDbContext;

  public CategorySummaryHandler(IApplicationDbContext applicationDbContext) =>
    _applicationDbContext = applicationDbContext;

  public async Task<IReadOnlyList<CategorySummaryDto>> Handle(CancellationToken ct)
  {
    return await _applicationDbContext
      .Categories.AsNoTracking()
      .Select(c => new CategorySummaryDto(
        c.Name,
        c.Products.Count,
        c.Products.Sum(p => p.Stock * p.Price)
      ))
      .ToListAsync(ct);
  }
}
