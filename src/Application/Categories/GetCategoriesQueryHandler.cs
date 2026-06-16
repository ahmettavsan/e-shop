using EShop.Application.Abstractions;

namespace EShop.Application.Categories;

public class GetCategoriesQueryHandler
{
  private readonly ICategoryRepository _categoriesRepository;

  public GetCategoriesQueryHandler(ICategoryRepository categoryRepository)
  {
    _categoriesRepository = categoryRepository;
  }

  public async Task<IReadOnlyList<CategoryDto>> Handle(CancellationToken ct = default)
  {
    var categoriesList = await _categoriesRepository.GetAllAsync(ct);
    return categoriesList.Select(c => new CategoryDto(c.Id, c.Name, c.Description)).ToList();
  }
}
