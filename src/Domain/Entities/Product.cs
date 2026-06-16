namespace EShop.Domain.Entities;

public class Product
{
  public int Id { get; set; }
  public required string Name { get; set; }
  public required string Sku { get; set; }

  // - Price neden decimal? Para her zaman decimal — asla float/double değil. Sebep: float/double ikili kayan nokta, ondalık değerleri (0.1 gibi) tam
  //   tutamaz, yuvarlama hataları birikir. decimal ondalık-tabanlı, parasal hesaplar için kesin. (11b'de hassasiyetini de ayarlayacağız: numeric(18,2).)

  public decimal Price { get; set; }
  public int Stock { get; set; }

  public int CategoryId { get; set; }

  // Navigation property nedir? İlişkili entity'lere koddan erişim sağlayan property
  public Category Category { get; set; } = null!;
}
