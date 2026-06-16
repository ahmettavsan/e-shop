# EShop — Clean Architecture & `builder.Services` (DI) Rehberi

> Bu doküman, bu projede (EShop) **birlikte yazdığımız gerçek kod** üzerinden Clean Architecture ve bağımlılık enjeksiyonunu (`builder.Services`) açıklar. Mülakat hazırlığı için referans niteliğindedir.

---

# Bölüm 1 — Clean Architecture

## 1.1 Nedir, neden?

Clean Architecture, kodu **iç içe halkalar (katmanlar)** halinde organize eden ve aralarındaki **bağımlılık yönünü** sıkıca kontrol eden bir mimari yaklaşımdır. Temel amaç: **iş kuralları (domain), altyapı detaylarından (DB, web framework, 3. parti kütüphaneler) bağımsız olsun.**

Sonuç: kodun test edilebilir, taşınabilir ve değişime dayanıklı olur. Veritabanını değiştirsen, web framework'ünü değiştirsen, çekirdek mantığa dokunmazsın.

## 1.2 Bağımlılık Kuralı (THE rule)

> **Oklar her zaman içeri bakar.** Dış katman iç katmanı tanır; iç katman dışı **asla** tanımaz.

```
Domain          (en içte — hiçbir şeye bağımlı değil)
   ▲
Application      → sadece Domain'i tanır
   ▲
Infrastructure   → Application'ı tanır (ve transitive olarak Domain)
   ▲
WebApi           → Application + Infrastructure'ı tanır
```

`Domain`, EF Core'u veya ASP.NET'i **bilmez**. Bu yüzden `Category`/`Product` saf C# sınıflarıdır (POCO).

## 1.3 EShop'taki 4 katman

| Katman | `.csproj` SDK | Ne barındırır (bizim dosyalar) |
|---|---|---|
| **Domain** | `Microsoft.NET.Sdk` (library) | `Category`, `Product` — POCO entity'ler, EF attribute'u yok |
| **Application** | `Microsoft.NET.Sdk` (library) | `ICategoryRepository`, `IUnitOfWork`, `IApplicationDbContext`, CQRS handler'lar (`GetProductsQueryHandler`, `CreateCategoryCommandHandler`...), DTO'lar, FluentValidation (`CreateCategoryCommandValidator`) |
| **Infrastructure** | `Microsoft.NET.Sdk` (library) | `AppDbContext`, Fluent API config'leri (`CategoryConfiguration`, `ProductConfiguration`), `CategoryRepository`, `DependencyInjection` (DI kayıtları), migration'lar |
| **WebApi** | `Microsoft.NET.Sdk.Web` (executable) | Controller'lar, `Program.cs`, `ValidationExceptionHandler`, `appsettings.json` |

```
src/
├── Domain/Entities/            → Category.cs, Product.cs
├── Application/
│   ├── Abstractions/           → ICategoryRepository, IUnitOfWork, IApplicationDbContext
│   ├── Categories/             → DTO + Command + Validator + handler'lar
│   └── Products/               → DTO + query handler'lar
├── Infrastructure/
│   ├── Persistence/            → AppDbContext + Configurations/ + Repositories/
│   └── DependencyInjection.cs
└── WebApi/                     → Controllers/ + Program.cs + ValidationExceptionHandler.cs
```

## 1.4 Transitive (geçişli) referans

`Infrastructure`'ın `.csproj`'u **sadece** `Application`'ı referans eder; `Domain`'i doğrudan etmez. Ama `Category`'yi kullanabilir — çünkü:

> A → B ve B → C ise, A, C'nin public tiplerini doğrudan referans etmeden kullanabilir (modern .NET'te proje referansları geçişlidir).

`Infrastructure → Application → Domain` olduğu için `Domain`, `Application` üzerinden taşınarak `Infrastructure`'a gelir.

## 1.5 Library vs Executable

- **Library** (`Microsoft.NET.Sdk`): `.dll` üretir, giriş noktası (`Main`) yoktur, tek başına çalışmaz. Domain/Application/Infrastructure böyledir.
- **Executable** (`Microsoft.NET.Sdk.Web`): `Program.cs`'teki top-level statement'lar `Main`'e dönüşür; çalıştırılabilir. Sadece **WebApi** böyledir → tek **startup/host** projesi.

`Program.cs` neden sadece WebApi'de? Çünkü o **composition root** — tüm parçaların (DI, middleware, config) birleştiği ve uygulamanın başladığı yer. Aynı çekirdeğin üzerine farklı host'lar (Web API, Worker Service, Console) takılabilir.

## 1.6 EShop'taki Read/Write asimetrisi (CQRS lezzeti)

Bu projede bilinçli bir seçim yaptık:

| | Yazma (Command) | Okuma (Query) |
|---|---|---|
| Erişim | `ICategoryRepository` + `IUnitOfWork` | `IApplicationDbContext` (DbContext'e arayüzle doğrudan erişim) |
| Çalışılan | Entity (change-tracked) | Projeksiyon → DTO (`AsNoTracking`) |
| Neden | Domain davranışı, transaction bütünlüğü | Esnek/hızlı okuma, karmaşık LINQ |

- **Repository pattern** (yazma): `Application`'ı EF'siz tutar; test edilebilir, soyut. Karmaşık sorgularda hantal kalır.
- **`IApplicationDbContext`** (okuma): `Application` EF Core'a referans verir (bir arayüz arkasından) ama query handler'larında **zengin LINQ** yazabilirsin. (Jason Taylor şablonunun yaklaşımı.)

**Mülakat cevabı:** "Komutlarda repository + UoW, sorgularda doğrudan context — read/write asimetrisi. Repository her zaman şart değil; EF zaten Unit of Work (`SaveChanges`) + repository (`DbSet`) sağlar, ama Application'ı izole etmek ve test için arayüz kullanırız."

## 1.7 Anemic vs Rich Domain Model

- **Anemic (bu proje):** Entity'ler sadece veri tutar (property), davranış/iş kuralı yoktur. CRUD + Clean Architecture için pratik.
- **Rich (DDD — 2. proje):** İş kuralları ve davranış entity'nin **içinde** yaşar (Aggregate Root, Value Object, Domain Event).

Clean Architecture ≠ DDD. Clean Architecture *katman/bağımlılık* düzenini; DDD *domain modelleme* taktiklerini anlatır. Aynı anda kullanılabilirler.

## 1.8 Mülakat soruları (Bölüm 1)

- **"Bağımlılık kuralı nedir?"** → Oklar içeri bakar; Domain hiçbir şeye bağımlı değil.
- **"Repository neden/neden değil?"** → Test + Application izolasyonu için; ama EF zaten UoW+repo sağladığından bazen gereksiz/sızıntılı.
- **"Clean Architecture ile DDD farkı?"** → Biri katman düzeni, diğeri domain modelleme.
- **"Interface'ler nerede tanımlanır?"** → İç katmanda (Application), implementasyon dış katmanda (Infrastructure) = **Dependency Inversion**.

---

# Bölüm 2 — `builder.Services` & Dependency Injection

## 2.1 `builder.Services` nedir?

`Program.cs`'te:
```csharp
var builder = WebApplication.CreateBuilder(args);
```
`builder.Services`, tipi **`IServiceCollection`** olan bir **servis kayıt defteridir** — özünde bir liste. Her eleman bir "servis tarifi" (`ServiceDescriptor`): *hangi tip → hangi implementasyonla → hangi ömürle*.

`builder.Build()` anında bu liste, çalışma zamanında bağımlılıkları çözen gerçek konteynere (**`IServiceProvider`**) dönüşür.

## 2.2 Dependency Injection (DI) nedir, neden?

Bir sınıf, ihtiyaç duyduğu bağımlılıkları **kendi oluşturmaz**; constructor'dan **dışarıdan alır**. Konteyner bunları otomatik enjekte eder.

```csharp
public class CategoryRepository : ICategoryRepository
{
    private readonly AppDbContext _db;
    public CategoryRepository(AppDbContext db) => _db = db; // DI enjekte eder
}
```
Faydası: gevşek bağlılık (loose coupling), test edilebilirlik (mock enjekte edersin), tek sorumluluk.

## 2.3 İki ayrı dünya: `Add…` (servis) vs `Use…`/`Map…` (pipeline)

**Çok önemli ve karıştırılması kolay** (bizde bir kez `app.UseExceptionHandler()` unutuldu, build geçti ama çalışmadı):

| `Add…` (servis kaydı) | `Use…` / `Map…` (HTTP pipeline) |
|---|---|
| "Böyle bir servis var, DI'dan oluşturulabilir" | "Gelen istekleri bu middleware ile işle" |
| `builder.Services.AddControllers()` | `app.MapControllers()` |
| `builder.Services.AddExceptionHandler<T>()` | `app.UseExceptionHandler()` |
| `builder.Services.AddAuthorization()` | `app.UseAuthorization()` |

> **`Add…` yapıp `Use…`/`Map…`'i unutursan**, servis kayıtlıdır ama boru hattına bağlı değildir → **çalışmaz**, üstelik **build hata vermez** (middleware sıralaması runtime kurgusu). Davranışı test ederek doğrula.

## 2.4 Servis ömürleri (lifetimes)

| Ömür | Anlamı | Örnek |
|---|---|---|
| **Transient** | Her istendiğinde **yeni** örnek | Hafif, durumsuz servisler |
| **Scoped** | **Her HTTP isteğinde bir** örnek | `AppDbContext`, repository'ler, handler'lar |
| **Singleton** | Uygulama boyunca **tek** örnek | Cache, config, durumsuz paylaşılan servis |

**`DbContext` neden Scoped?**
- **Thread-safe değildir** — paylaşılırsa eşzamanlı isteklerde veriler karışır.
- İstek boyunca **change-tracking** durumu tutar; her istek temiz bir context ister.

**Captive dependency tuzağı (mülakatlık):** Bir **Singleton**, **Scoped** bir servise bağımlı olamaz — Singleton sonsuza dek yaşar, içine aldığı Scoped DbContext'i de yanlışlıkla ölümsüzleştirir → felaket. Bu yüzden DbContext'e bağımlı her şey (repository, handler) **Scoped**'tur.

## 2.5 Extension method ile composition root

Her katman kendi servislerini kaydeden bir extension method sunar → `Program.cs` sade kalır, detaylar katmanın içinde gizli:

```csharp
// Infrastructure/DependencyInjection.cs
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<AppDbContext>());
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<AppDbContext>());
        return services;
    }
}
```
`this IServiceCollection` → bu, **extension method** sözdizimi: `builder.Services.AddInfrastructure(...)` diye çağırabilmeni sağlar. `Program.cs`, `UseNpgsql`/`DbContext` gibi EF detaylarını hiç görmez → bağımlılık kuralı korunur.

## 2.6 Factory delegate: neden `sp => sp.GetRequiredService<AppDbContext>()`?

```csharp
services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<AppDbContext>());
services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<AppDbContext>());
```
`AppDbContext` üç rolü birden oynuyor: `DbContext`, `IUnitOfWork`, `IApplicationDbContext`. Bu kayıtlar, üç arayüzün de **aynı tek `AppDbContext` örneğine** işaret etmesini sağlar.

**Tuzak:** Eğer şöyle yazsaydın:
```csharp
services.AddScoped<IUnitOfWork, AppDbContext>(); // ← YANLIŞ
```
konteyner `IUnitOfWork` için **ayrı bir** `AppDbContext` örneği üretirdi. O zaman repository, A örneğine `Add` yapar; `uow.SaveChangesAsync()` B örneğinde çalışır (boş change-tracker) → **hiçbir şey kaydedilmez, hata da vermez.** Factory delegate bu sessiz hatayı önler.

> Kural: Bir request içinde **tek `DbContext`** olmalı; tüm arayüzleri o tek örneğe yönlendir.

## 2.7 EShop `Program.cs` — satır satır

```csharp
var builder = WebApplication.CreateBuilder(args);

// --- SERVİS KAYITLARI (Add…) ---
builder.Services.AddInfrastructure(builder.Configuration); // EF Core + repo + UoW + IApplicationDbContext

builder.Services.AddScoped<GetCategoriesQueryHandler>();           // CQRS handler'lar (elle kayıt)
builder.Services.AddScoped<CreateCategoryCommandHandler>();
builder.Services.AddScoped<GetProductsQueryHandler>();
builder.Services.AddScoped<IValidator<CreateCategoryCommand>, CreateCategoryCommandValidator>(); // FluentValidation

builder.Services.AddControllers();
builder.Services.AddExceptionHandler<ValidationExceptionHandler>(); // ValidationException → 400
builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// --- HTTP PIPELINE (Use…/Map…) — SIRA ÖNEMLİ ---
app.UseExceptionHandler();          // en erken: altındaki her şeyi sarar
if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();               // controller endpoint'lerini eşle

app.Run();
```

**Pipeline sırası** mantığı: `UseExceptionHandler` en üstte çünkü aşağıdaki tüm middleware'lerden (MapControllers dahil) fırlayan hataları yakalaması gerekir. Middleware'ler "soğan zarı" gibi: istek yukarıdan aşağı girer, cevap aşağıdan yukarı çıkar.

> Not: MediatR'a geçince elle `AddScoped<...Handler>()` satırları gidecek; MediatR handler'ları assembly'den otomatik kaydeder.

## 2.8 Sık kullanılan kayıt metotları

| Metot | Ne yapar |
|---|---|
| `AddDbContext<T>(...)` | DbContext'i **Scoped** kaydeder + provider (Npgsql) ayarı |
| `AddScoped<I, Impl>()` | Arayüzü implementasyona bağlar (request başına 1) |
| `AddScoped<T>(sp => ...)` | Factory ile özel oluşturma (örn. aynı örneği paylaştırma) |
| `AddScoped<T>()` | Somut tipi kendisi olarak kaydeder (handler'larımız gibi) |
| `AddExceptionHandler<T>()` | `IExceptionHandler` kaydeder (pipeline'da `UseExceptionHandler` ister) |

## 2.9 Mülakat soruları (Bölüm 2)

- **"`AddScoped` vs `AddSingleton` vs `AddTransient`?"** → request-başı / app-boyu tek / her seferinde yeni.
- **"`DbContext`'in lifetime'ı?"** → **Scoped** (thread-safe değil + change-tracking).
- **"Captive dependency nedir?"** → Singleton'ın Scoped'a bağımlı olması; Scoped'u ölümsüzleştirir.
- **"`Add…` ile `Use…` farkı?"** → Servis kaydı vs HTTP pipeline; `Add` yapıp `Use` unutmak çalışmaz ama derlenir.
- **"DI'ın faydası?"** → Gevşek bağlılık, test edilebilirlik (mock), tek sorumluluk.

---

## Hızlı özet

- **Clean Architecture** = katman + bağımlılık yönü (oklar içeri). Domain saf, dış detaylar kenarda.
- **`builder.Services`** = servis kayıt defteri (`IServiceCollection`); `Build()` ile çözücü konteynere dönüşür.
- **`Add…`** servis kaydeder, **`Use…`/`Map…`** pipeline'a ekler — ikisi ayrı dünya.
- **Lifetimes**: DbContext ve ona bağlı her şey **Scoped**.
- **Factory delegate** ile bir request'te tek DbContext örneği paylaşılır.
