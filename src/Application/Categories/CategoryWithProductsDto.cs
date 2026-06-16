using EShop.Application.Products;

namespace EShop.Application.Categories;

public record CategoryWithProductsDto(string CategoryName, IReadOnlyList<ProductDto> Products);
