namespace Application.DTOs.User
{
    public class LoginResponse
    {
        public string? Email { get; set; }
        public string? Token { get; set; }
        public bool EmailConfirmed { get; set; }
    }
}
