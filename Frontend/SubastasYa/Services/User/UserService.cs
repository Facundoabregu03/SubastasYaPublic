using Microsoft.AspNetCore.Components;
using SubastasYa.Models.User;
using System.Net;

namespace SubastasYa.Services.User
{
    public class UserService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public UserService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory=httpClientFactory;
        }
        public async Task<UserMeDto?> GetMeAsync()
        {
            var client = _httpClientFactory.CreateClient("Api");
            var response = await client.GetAsync($"api/User/me");

            if(response.StatusCode==HttpStatusCode.Unauthorized)
                return null;

            var user = await response.Content.ReadFromJsonAsync<UserMeDto?>();
            return user ?? null;
        }
        public async Task<Guid> AddAsync(CreateUserRequest request)
        {
            var client = _httpClientFactory.CreateClient("Api");
            var result = await client.PostAsJsonAsync("api/User/registro", request);
            if (!result.IsSuccessStatusCode)
            {
                var error = await result.Content.ReadAsStringAsync();
                throw new Exception(error);
            }
            var response = await result.Content.ReadFromJsonAsync<RegisterResponse>();
            if (response is null) throw new Exception("Error al deserializar la respuesta del registro de usuario.");

            return response.Uid;
        }
        public async Task ResendMailconfirmationAsync(string identifier)
        {
            var client = _httpClientFactory.CreateClient("Api");
            var result = await client.PostAsJsonAsync("api/Auth/resend-confirmation", new { identifier });
            result.EnsureSuccessStatusCode();
        }
        public async Task ConfirmMailAsync(string token)
        {
            var client = _httpClientFactory.CreateClient("Api");
            var result = await client.PostAsJsonAsync("api/Auth/confirm-email", new { token });
            result.EnsureSuccessStatusCode();
        }
        public async Task ResetPasswordAsync(string newPassword, string token)
        {
            var client = _httpClientFactory.CreateClient("Api");
            var result = await client.PostAsJsonAsync("api/Auth/reset-password", new { newPassword, token });
            result.EnsureSuccessStatusCode();
        }
        public async Task ForgotPasswordAsync(string email)
        {
            var client = _httpClientFactory.CreateClient("Api");
            var result = await client.PostAsJsonAsync("api/Auth/forgot-password", new { email});
            result.EnsureSuccessStatusCode();
        }
    }
}
