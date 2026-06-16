using EShop.Application.Abstractions;
using EShop.Infrastructure.Persistence;
using EShop.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EShop.Infrastructure;

public static class DependencyInjection
{

    public static IServiceCollection AddInfrastructure(
     this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options => options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<AppDbContext>());
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<AppDbContext>());
        return services;
    }
}


// AddDbContext, AppDbContext'i DI'a Scoped ömürle kaydeder (her HTTP isteğine bir tane). Neden Singleton değil? Çünkü
// DbContext thread-safe değildir ve istek boyunca change-tracking durumu tutar — paylaşılırsa veriler birbirine karışır. "DbContext'in lifetime'ı
// nedir?" klasik bir sorudur, cevabı: Scoped.


