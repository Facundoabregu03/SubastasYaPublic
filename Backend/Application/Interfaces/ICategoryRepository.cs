using Domain.Entities;

namespace Application.Interfaces
{
    public interface ICategoryRepository
    {
        public Task<Category?> GetByIdAsync(int id, CancellationToken ct);
        public Task AddAsync(Category category, CancellationToken ct);
        public Task UpdateAsync(Category category, CancellationToken ct);
        public Task DeleteAsync(int id, CancellationToken ct);
        public Task<Category?> GetByNameAsync(string name, CancellationToken ct);
        public Task<List<Category>> GetAllAsync(CancellationToken ct);

    }
}
