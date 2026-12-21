using Application.Interfaces;
using System.Security.Cryptography;
using System.Text;

namespace Application.Services
{
    public class PasswordService: IPasswordService
    {
        public void PasswordGenerate(string password, out byte[] hash, out byte[] salt) {
            var hmac = new HMACSHA512();
            salt = hmac.Key;
            hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
        }
        public bool VerifyPassword(string password, byte[] storedHash, byte[] storedSalt) {
            using var computingPassword = new HMACSHA512(storedSalt);
            var computingResult = computingPassword.ComputeHash(Encoding.UTF8.GetBytes(password));
            return computingResult.SequenceEqual(storedHash);
        }
    }
}
