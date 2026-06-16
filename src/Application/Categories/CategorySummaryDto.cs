namespace EShop.Application.Categories;

public record CategorySummaryDto(string CategoryName, int ProductCount, decimal TotalStockValue);
