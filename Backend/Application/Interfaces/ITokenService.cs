using Domain.Entities;

namespace Application.Interfaces
{
    public interface ITokenService
    {
        public string GenerateToken();
        public string HashToken(string token);
        public bool ValidateToken(Token token, string type);
    }
}
