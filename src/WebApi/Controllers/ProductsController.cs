using EShop.Application.Products;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
  private readonly GetProductsQueryHandler _getProductsQueryHandler;

  public ProductsController(GetProductsQueryHandler getProductsQueryHandler)
  {
    _getProductsQueryHandler = getProductsQueryHandler;
  }

  [HttpGet]
  public async Task<ActionResult<IReadOnlyList<ProductDto>>> Products(CancellationToken ct) =>
    Ok(await _getProductsQueryHandler.Handle(ct));

  [HttpGet("products-pagination")]
  public async Task<ActionResult<IReadOnlyList<PagedResult<ProductDto>>>> ProductsWithPagination(
    [FromHeader] [FromServices] GetProductsPagedQueryHandler getProductsPagedQueryHandler,
    CancellationToken cancellationToken
  ) { }
}
