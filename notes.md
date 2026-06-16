1.IReadOnlyList Nedir?
IReadOnlyList<T>, .NET (C#) dünyasında elemanları sadece okunabilir bir sıra halinde sunan bir arayüzdür (interface).Bu arayüz, bir koleksiyonun içeriğinin dışarıdan değiştirilmesini (ekleme, silme, güncelleme) engellemek istediğinizde kullanılır.Temel Özellikleriİndeks Desteği: Elemanlara list[0] şeklinde indeks numarası ile doğrudan erişebilirsiniz.Eleman Sayısı: Koleksiyonda kaç eleman olduğunu Count özelliği ile verir.Salt Okunur: Add(), Remove(), Clear() gibi koleksiyonu değiştiren metotları barındırmaz.Performans: Sadece veriyi okuduğu ve boyutu değiştirmediği için güvenli ve performanslıdır.

\*\*\*EF Core'da AddAsync(category) veriyi DB'ye yazmaz —
sadece değişiklik takipçisine (change tracker) "bu eklenecek"
diye stage eder. Hiçbir şey DB'ye gitmez ta ki SaveChangesAsync()
çağrılana kadar. O an, takip edilen tüm değişiklikler tek bir
transaction içinde commit'lenir.

captive dependency problemi: bir
Singleton, Scoped bir servise bağımlı olamaz (Singleton sonsuza dek yaşar, içine aldığı scoped DbContext'i de
yanlışlıkla ölümsüzleştirir → felaket). Repository, DbContext'ten uzun yaşamamalı → Scoped.
IUnitOfWork kaydındaki tuzak (silent bug kaynağı):

Neden sp => sp.GetRequiredService<AppDbContext>() gibi bir factory delegesi? Neden basitçe şunu yazmadık:
services.AddScoped<IUnitOfWork, AppDbContext>(); // ← TUZAK! Böyle YAPMA

Çünkü bu ikinci yazım, IUnitOfWork için AYRI bir AppDbContext örneği üretir — AddDbContext'in kaydettiği ve
repository'ye enjekte edilen örnekten farklı bir tane. Sonuç tam bir kâbus:

Repository → AppDbContext örneği A'ya Add yapar (değişiklik A'nın change tracker'ında)
uow.SaveChangesAsync() → AppDbContext örneği B'de çalışır (B'nin tracker'ı BOŞ)
→ hiçbir şey kaydedilmez, hata da vermez!

sp => sp.GetRequiredService<AppDbContext>() ise: "IUnitOfWork istenince, zaten var olan scoped AppDbContext'i
bul ve onu IUnitOfWork olarak döndür" der. Böylece repository de UoW de aynı tek DbContext örneğini paylaşır
→ SaveChanges, repository'nin stage'lediği değişiklikleri görür. (Hatırla: AppDbContext : DbContext,
IUnitOfWork — yani aynı nesne iki rolde.)

▎ Özü: Bir request içinde tek DbContext olmalı (scoped zaten bunu sağlıyor); UoW kaydını da o tek örneğe
▎ yönlendirerek bu birliği korumalıyız.

Domain katmanı uygulamanın en kararlı, en az değişen ve dış dünyadan tamamen bağımsız olan çekirdeğidir (öz varlıklarıdır).

Soyutlamalar (Interfaces / Ports)Application katmanı veritabanı, e-posta servisi veya SMS servisi gibi dış sistemlerin nasıl çalıştığını bilmez ama onlara ihtiyaç duyar. Bu yüzden burada sadece Interface (Arayüz) tanımları yapılır.ISiparişRepository (Veritabanı soyutlaması)IEpostaServisi (E-posta soyutlaması)Bunların gerçek kodları (somut halleri) en dıştaki Infrastructure katmanında yazılır (Dependency Inversion prensibi).

İstek Gelir: UI'dan SiparişOluşturCommand (bir DTO) Application katmanına gelir.Veri Çekilir: Application katmanı, IMüşteriRepository interface'ini kullanarak veritabanından Müşteri entity'sini çeker (Somut veritabanını bilmez, sadece interface'i tetikler).
Domain Kuralları Çalıştırılır: Application katmanı, çekilen Müşteri nesnesinin içindeki Domain metotlarını çağırır: müşteri.SiparişLimitiVar Mı() veya müşteri.SepetiOnayla(). (İş kuralları Domain'de çalışır).
Kaydedilir ve Tetiklenir: Application katmanı, ISiparişRepository.Kaydet() ile sonucu kaydeder ve IEpostaServisi.BilgilendirmeGönder() interface'ini tetikler.

"Veritabanı, web framework'leri, UI... Bunlar sadece birer detaydır! Yazılımın kalbi iş kurallarıdır ve bu detaylardan tamamen izole edilmelidir."

    [ UI / Web Framework ]     [ Veritabanı / SQL ]
              │                        │
              └───► [ Application ] ◄──┘
                          │
                          ▼
                     [ Domain ] (Merkez / Çekirdek)

Merkez Değişti: N-Tier mimaride merkez Veritabanı iken, Clean Architecture'da merkez Domain (İş Kuralları) katmanıdır.Bağımlılık Yönü (Dependency Rule): N-Tier'da iş mantığı veritabanına bağımlıydı. Clean Architecture'da veritabanı, iş mantığına bağımlıdır.Teknolojiden Bağımsızlık: Clean Architecture'da en iç katman (Domain) tamamen saf programlama dili (C#, Java vb.) ile yazılır. İçinde hiçbir kütüphane, veritabanı kodu veya web framework'ü barındıramaz.

Kavram (mülakatlık): Validation hatasını her controller'da try/catch ile yakalamak kötü — kod tekrarı ve dağınıklık. Bunun yerine tek bir merkezi
yerde yakalarız. .NET 8'in modern yolu IExceptionHandler arayüzü. (Eski yöntem: custom middleware. "Global exception handling nasıl yapılır?" sorusuna
.NET 8 cevabın IExceptionHandler olsun.)
