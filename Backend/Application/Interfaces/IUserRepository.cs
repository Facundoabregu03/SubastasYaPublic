using Domain.Entities;

namespace Application.Interfaces
{
    public interface IUserRepository
    {
        public Task<User?> GetByIdAsync(int id, CancellationToken ct);
        public Task<User?> GetByUidAsync(Guid uid, CancellationToken ct);
        public Task<User?> GetByEmailAsync(string email, CancellationToken ct);
        public Task AddAsync(User user, CancellationToken ct);
        public Task UpdateAsync(User user, CancellationToken ct);
        public Task DeleteAsync(User user, CancellationToken ct);
        public Task<ICollection<User>> GetAllAsync(CancellationToken ct);
        public Task<bool> ExistUserByDniAsync(string document, CancellationToken ct);
        public Task<bool> ExistUserByUsernameAsync(string username, CancellationToken ct);
        public Task<bool> ExistUserByEmailAsync(string email, CancellationToken ct);
        public Task<User?> GetUserByIdentifierAsync(string identifier, CancellationToken ct);
        public Task ConfirmEmailAsync(User user, Token token, CancellationToken ct);
        public Task ResetPasswordAsync(User user, Token token, CancellationToken ct);

    }
}
