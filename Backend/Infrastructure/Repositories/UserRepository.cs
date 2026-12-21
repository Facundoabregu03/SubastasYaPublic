using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;


namespace Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _ctx;
        public UserRepository(AppDbContext ctx)
        {
            _ctx = ctx;
        }
        public async Task<User?> GetByIdAsync(int id, CancellationToken ct)
        {
            return await _ctx.Users
                .Include(u=>u.Wallet)
                 .FirstOrDefaultAsync(u => id == u.Id, ct);
        }
        public async Task<User?> GetByUidAsync(Guid uid, CancellationToken ct)
        {
            return await _ctx.Users.Include(u => u.Wallet)
                 .FirstOrDefaultAsync(u => uid == u.Uid, ct);
        }
        public async Task<User?> GetByEmailAsync(string email, CancellationToken ct)
        {
            return await _ctx.Users.Include(u => u.Wallet)
                .FirstOrDefaultAsync(u => email == u.Email, ct);
        }
        public async Task<bool> ExistUserByEmailAsync(string email, CancellationToken ct)
        {
            return await _ctx.Users.AnyAsync(u => u.Email.ToLower() == email.ToLower(), ct);
        }
        public async Task<bool> ExistUserByUsernameAsync(string username, CancellationToken ct)
        {
            return await _ctx.Users.AnyAsync(u => u.Username.ToLower() == username.ToLower(), ct);
        }
        public async Task<bool> ExistUserByDniAsync(string document, CancellationToken ct)
        {
            return await _ctx.Users.AnyAsync(u => u.Document.ToLower() == document.ToLower(), ct);
        }
        public async Task AddAsync(User user, CancellationToken ct)
        {
            _ctx.Users.Add(user);
            await _ctx.SaveChangesAsync(ct);
        }
        public async Task UpdateAsync(User user, CancellationToken ct)
        {
            _ctx.Users.Update(user);
            await _ctx.SaveChangesAsync(ct);
        }
        public async Task DeleteAsync(User user, CancellationToken ct)
        {
            _ctx.Users.Remove(user);
            await _ctx.SaveChangesAsync(ct);
        }
        public async Task<ICollection<User>> GetAllAsync(CancellationToken ct)
        {
            return await _ctx.Users.AsNoTracking()
                .ToListAsync(ct);
        }
        public async Task<User?> GetUserByIdentifierAsync(string identifier, CancellationToken ct)
        {
            return await _ctx.Users
                .FirstOrDefaultAsync(
                u => u.Email== identifier 
                || u.Username== identifier,
                ct);
        }
        public async Task ConfirmEmailAsync(User user, Token token, CancellationToken ct)
        {
            _ctx.Users.Update(user);
            _ctx.Tokens.Update(token);
            await _ctx.SaveChangesAsync(ct);
        }
        public async Task ResetPasswordAsync(User user, Token token, CancellationToken ct)
        {
                _ctx.Users.Update(user);
                _ctx.Tokens.Update(token);
                await _ctx.SaveChangesAsync(ct);
        }
    }
}
