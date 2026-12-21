
namespace Application.Interfaces
{
    public interface IPasswordService
    {
        void PasswordGenerate(string password, out byte[] hash, out byte[] salt);
        bool VerifyPassword(string password, byte[] storedHash, byte[] storedSalt);
    }
}
