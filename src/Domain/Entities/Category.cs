namespace EShop.Domain.Entities;


// Anemic Domain Model(Zayıf Alan Modeli) HatasıEğer entity'lerin içine metot yazmaz, onları sadece property barındıran
// boş veri torbaları (DTO gibi) olarak tasarlarsanız, buna Anemic Domain Model denir. 
// Bu, Clean Architecture ve OOP prensiplerine ters düşen, kaçınılması gereken bir anti-paterndir (kötü uygulamadır).

//Anemic Domain Model tanımlaması
public class Category
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }


    // Navigation property nedir? İlişkili entity'lere koddan erişim sağlayan property:
    public ICollection<Product> Products { get; set; } = new List<Product>();

}


