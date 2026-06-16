namespace EShop.Application.Abstractions;
// IUnitOfWork → sadece soyutlama/decoupling içindir.
// 1. ✅ IUnitOfWork'ün tek yaptığı, SaveChanges'i soyutlamak.
// 2. ✅ Tek transaction'ı garanti etmez; bu tamamen nasıl kullandığına bağlı (bir kez mi commit ediyorsun,
// yoksa her işlemde mi).

// "Farklı kaydet işlemleri (DB, text...) sağlanabilir" kısmına gerçekçi bir nüans ekleyeyim, çünkü mülakatta bu
// tam ayrışır:
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}