using System.Net.Http.Headers;

namespace SubastasYa.Services.User
{
    public class AuthHttpService : DelegatingHandler
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        public AuthHttpService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            var HttpContext = _httpContextAccessor.HttpContext;
            if (HttpContext?.User?.Identity?.IsAuthenticated==true)
            {
                var token = HttpContext.User.FindFirst("access_token")?.Value;
                if (!string.IsNullOrWhiteSpace(token))
                {
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                }
            }
            return await base.SendAsync(request, ct);
        }
    }
}
