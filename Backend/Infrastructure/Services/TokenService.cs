using Application.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.WebUtilities;
using System.Security.Cryptography;
using System.Text;

namespace Infrastructure.Services
{
    public class TokenService:ITokenService
    {
        public string GenerateToken()
        {
            var bytes = RandomNumberGenerator.GetBytes(32);
            return WebEncoders.Base64UrlEncode(bytes);
        }
        public string HashToken(string token)
        {
            var hash = SHA256.HashData(Encoding.UTF8.GetBytes(token));
            return Convert.ToHexString(hash);
        }
        public bool ValidateToken(Token token, string type)
        {
            if (token == null ||
           token.Type != type
           || token.DateExpiration <= DateTime.UtcNow
           || token.DateUse != null
           || token.DateRevoked != null) return false;

            return true;
        }
    }
}
