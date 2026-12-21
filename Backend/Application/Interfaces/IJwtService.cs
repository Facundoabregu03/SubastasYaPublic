

namespace Application.Interfaces
{
    public interface IJwtService
    {
        string CreateToken(Guid userUid, string Email, string Username);
    }
}
