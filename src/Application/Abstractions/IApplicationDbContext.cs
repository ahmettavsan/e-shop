using EShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EShop.Application.Abstractions;

public interface IApplicationDbContext
{
    DbSet<Category> Categories { get; }
    DbSet<Product> Products { get; }
}