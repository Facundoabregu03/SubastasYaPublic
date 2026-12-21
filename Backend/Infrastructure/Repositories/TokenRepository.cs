using Application.Interfaces;
using Domain.Constants;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class TokenRepository:ITokenRepository
    {
        private readonly AppDbContext _context;
        public TokenRepository(AppDbContext context)
        {
            _context=context;
        }

        public async Task AddAsync(Token token, CancellationToken ct)
        {

            _context.Tokens.Add(token);
            await _context.SaveChangesAsync(ct);
        }
        public async Task MarkUsedTokenAsync(Token token, CancellationToken ct)
        {
            _context.Tokens.Update(token);
            await _context.SaveChangesAsync(ct);
        }
        public async Task<Token?> GetByHashAsync(string tokenHash, CancellationToken ct)
        {
            return await _context.Tokens.AsNoTracking().FirstOrDefaultAsync(t => t.TokenHash==tokenHash, ct);
        }
        public async Task RevokeActiveTokensAsync(string type,int userId, DateTime revokedAt,Token newToken, CancellationToken ct)
        {
            await using var transaction= await _context.Database.BeginTransactionAsync(ct);
            try
            {
                await _context.Tokens.Where(t => t.UserId==userId && t.Type==type && t.DateExpiration> revokedAt && t.DateUse == null && t.DateRevoked==null).ExecuteUpdateAsync(s => s.SetProperty(t => t.DateRevoked, revokedAt), ct);
                _context.Tokens.Add(newToken);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync(ct);
            }
            catch
            {
                await transaction.RollbackAsync(ct);
                throw;
            }
            
        }
    }
}
