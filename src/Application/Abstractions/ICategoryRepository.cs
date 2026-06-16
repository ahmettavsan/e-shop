using EShop.Domain.Entities;

namespace EShop.Application.Abstractions;

public interface ICategoryRepository
{
  Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken ct = default);
  Task<Category?> GetByIdAsync(int id, CancellationToken ct = default);
  Task AddAsync(Category category, CancellationToken ct = default);
}
