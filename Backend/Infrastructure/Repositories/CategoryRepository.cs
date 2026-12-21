using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;


namespace Infrastructure.Repositories
{
    public class CategoryRepository: ICategoryRepository
    {
        private readonly AppDbContext _context;
        public CategoryRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Category?> GetByIdAsync(int id, CancellationToken ct)
        {
            return await _context.Categories.FirstOrDefaultAsync(x => x.Id == id, ct);
        }
        public async Task<Category?> GetByNameAsync(string name, CancellationToken ct)
        {
            return await _context.Categories.FirstOrDefaultAsync(x => x.Name == name, ct);
        }
        public async Task AddAsync(Category category, CancellationToken ct)
        {
             _context.Categories.Add(category);
            await _context.SaveChangesAsync(ct);
        }
        public async Task UpdateAsync(Category category, CancellationToken ct)
        {
            _context.Categories.Update(category);
            await _context.SaveChangesAsync(ct);
        }
        public async Task DeleteAsync(int id, CancellationToken ct)
        {
            await _context.Categories.Where(c => c.Id==id).ExecuteDeleteAsync(ct);
        }
        public async Task<List<Category>> GetAllAsync(CancellationToken ct)
        {
            return await _context.Categories.AsNoTracking().ToListAsync(ct);
        }
    }
}
