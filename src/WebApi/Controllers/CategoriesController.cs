using EShop.Application.Categories;
using Microsoft.AspNetCore.Mvc;

namespace EShop.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
  private readonly GetCategoriesQueryHandler _handler;
  private readonly CreateCategoryCommandHandler _createCategoryCommandHandler;

  public CategoriesController(
    GetCategoriesQueryHandler getCategoriesQueryHandler,
    CreateCategoryCommandHandler createCategoryCommandHandler
  )
  {
    _handler = getCategoriesQueryHandler;
    _createCategoryCommandHandler = createCategoryCommandHandler;
  }

  [HttpGet]
  public async Task<ActionResult<IReadOnlyList<CategoryDto>>> GetAll(CancellationToken ct)
  {
    var categories = await _handler.Handle(ct);
    return Ok(categories);
  }

  [HttpPost]
  public async Task<ActionResult<int>> AddCategory(
    CreateCategoryCommand command,
    CancellationToken ct
  )
  {
    var id = await _createCategoryCommandHandler.Handle(command, ct);
    return Created($"/api/categories/{id}", id);
  }

  [HttpGet("categprieswithproduct")]
  public async Task<ActionResult<IReadOnlyList<CategoryWithProductsDto>>> CategoriesWithProduct(
    [FromServices] GetCategoriesWithProductsNaiveQueryHandler handler,
    CancellationToken ct
  ) => Ok(await handler.Handle(ct));

  [HttpGet("categories-with-products")]
  public async Task<ActionResult<IReadOnlyList<CategoryWithProductsDto>>> CategoriesProducts(
    [FromServices] GetCategoriesWithProductsHandler getCategoriesWithProductsHandler,
    CancellationToken ct
  ) => Ok(await getCategoriesWithProductsHandler.Handle(ct));

  [HttpGet("category-with-summary")]
  public async Task<ActionResult<IReadOnlyList<CategorySummaryDto>>> CategorySummary(
    [FromServices] CategorySummaryHandler categorySummaryHandler,
    CancellationToken cancellationToken
  ) => Ok(await categorySummaryHandler.Handle(cancellationToken));
}


//  - [ApiController] → API davranışlarını açar: otomatik model validation (hatalı modelde otomatik 400), attribute routing zorunluluğu, vb.
//   - [Route("api/[controller]")] → [controller] token'ı, sınıf adından "Controller"ı atar → Categories → rota api/categories.
//   - ControllerBase (Controller değil) → API için; Controller View desteği ekler, bize gerek yok.
//   - ActionResult<T> → ya tipli veri (Ok(data) → 200) ya da farklı status döndürebilmeni sağlar.
//   - CancellationToken ct parametresi → ASP.NET Core, isteğin iptal token'ını otomatik bağlar; biz de zincirin sonuna kadar (Handle → repo → EF)
//   taşıyoruz. İstemci bağlantıyı koparırsa sorgu iptal olur.
