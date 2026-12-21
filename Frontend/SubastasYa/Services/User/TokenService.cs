using Microsoft.AspNetCore.Components.Authorization;

namespace SubastasYa.Services.User
{
    public class TokenService
    {
        private readonly AuthenticationStateProvider _authenticationStateProvider;
        public TokenService(AuthenticationStateProvider authenticationStateProvider)
        {
            _authenticationStateProvider = authenticationStateProvider;
        }
        public async Task<string?> GetTokenAsync()
        {
            var authState = await _authenticationStateProvider.GetAuthenticationStateAsync();
            var user = authState.User;
            if (user.Identity?.IsAuthenticated == true)
            {
                return user.FindFirst("access_token")?.Value;
            }
            return null;
        }
    }
}
