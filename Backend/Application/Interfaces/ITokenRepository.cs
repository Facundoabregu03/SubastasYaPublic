using Domain.Entities;

namespace Application.Interfaces
{
    public interface ITokenRepository
    {
        public Task AddAsync(Token token, CancellationToken ct);
        public Task MarkUsedTokenAsync(Token token, CancellationToken ct);
        public Task<Token?> GetByHashAsync(string tokenHash, CancellationToken ct);
        public Task RevokeActiveTokensAsync(string type, int userId, DateTime revokedAt,Token newToken, CancellationToken ct);
    }
}
