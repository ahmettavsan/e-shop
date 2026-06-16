Clean Architecture'ın en can alıcı noktası bağımlılık kuralıdır (Dependency Rule). Dıştaki katmanlar iç katmanlardan haberdar olabilirken, iç katmanlar dış katmanlardaki hiçbir şeyden (veritabanı, arayüz, framework vb.) habersiz olmalıdır.
İş Kuralları (Business Rules) Merkezdedir: Yazılımın kalbi olan iş mantığı, UI (Kullanıcı Arayüzü) veya veritabanı gibi teknolojik detaylara bağımlı değildir.Bağımlılık Akışı: Oklar her zaman dışarıdan içeriye, yani merkeze doğru akar.Tek Sorumluluk Prensibi (SRP): Her katman ve sınıf kendi işini yapar.

Domain ➔ Application ➔ Infrastructure / WebAPI

1. Domain (Merkez / En İç Katman)Uygulamanın kalbidir. Hiçbir dış kütüphaneye, veritabanına veya framework'e bağımlılığı yoktur. Sadece saf iş kurallarını (Business Logic) ve veri modellerini barındırır.Ne İçerir?: Entities (Varlıklar), Value Objects (Değer Nesneleri), Enums, Domain Exceptions ve Core (Öz) Kurallar.Örnek: Bir Urun sınıfı, fiyatının negatif olamayacağına dair kuralı doğrudan kendi içinde barındırır.

2. Application (Uygulama Mantığı Katmanı)Sistemin ne iş yapacağını (Use Case) yöneten katmandır. Domain katmanını referans alır. Veritabanının ne olduğunu bilmez ama veriye nasıl erişileceğinin kurallarını (Arayüzleri/Interface) belirler.Ne İçerir?: Interfaces (Örn: IUserRepository), DTO'lar (Data Transfer Object), CQRS (Commands/Queries), Mapping profilleri (AutoMapper vb.) ve Validation (Doğrulama) kuralları.Örnek: "Kullanıcı Kayıt Et" senaryosu bu katmandadır. Şifre kontrolünü yapar, IUserRepository arayüzünü çağırır ama verinin SQL'e mi yoksa MongoDB'ye mi yazılacağını bilmez.

3. Infrastructure (Altyapı Katmanı)Application katmanında tanımlanan soyut arayüzlerin (Interface) gerçek dünyadaki somut (Concrete) uygulamalarını barındıran katmandır. Dış dünya ile iletişim kurar.Ne İçerir?: Veritabanı bağlamları (DbContext), Repository implementasyonları, SMS/E-posta gönderme servisleri, loglama altyapısı ve üçüncü parti API entegrasyonları.Örnek: Application katmanındaki IUserRepository arayüzünün içini dolduran ve Entity Framework kullanarak SQL sunucusuna kaydeden UserRepository sınıfı burada yer alır.

4. WebAPI (Sunum / Giriş Katmanı)Dış dünyanın (Mobil uygulama, Web arayüzü veya başka bir servis) uygulamanızla iletişime geçtiği kapıdır. Sadece gelen istekleri (HTTP Requests) karşılamak ve uygun cevapları (HTTP Responses) dönmekle sorumludur. İçinde iş kuralı barındırmaz.Ne İçerir?: Controllers, Middlewares (Ara katmanlar), Program.cs (Bağımlılıkların çözüldüğü yer) ve Swagger konfigürasyonları.Örnek: Bir HTTP POST isteği alır, bunu Application katmanındaki ilgili komuta (Command) yönlendirir ve gelen sonucu 200 OK veya 400 Bad Request olarak istemciye döner.

N-Tier Architecture
![alt text](image.png)
