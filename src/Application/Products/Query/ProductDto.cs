namespace EShop.Application.Products;

public record ProductDto(
  int Id,
  string Name,
  string Sku,
  decimal Price,
  int Stock,
  string CategoryName
);
