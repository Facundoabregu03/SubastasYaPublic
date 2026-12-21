using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Mvc;
using SubastasYa.Models.User;
using System.Net;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

namespace SubastasYa.Controllers
{
    [Route("auth")]
    public class AuthController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly IHttpClientFactory _httpClientFactory;
        public AuthController(IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _configuration = configuration;
            _httpClientFactory = httpClientFactory;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromForm] LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.identifier)|| string.IsNullOrWhiteSpace(request.password))
            {
                return Redirect("/login?error=CredencialesInvalidas");
            }
            var apiClient = _httpClientFactory.CreateClient("Api");
            var response = await apiClient.PostAsJsonAsync("api/User/login",
                new { identifier = request.identifier, password = request.password });
            if(response.StatusCode == HttpStatusCode.Forbidden)
            {
                var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
                return Redirect($"/confirm-email?email={Uri.EscapeDataString(result?.Email ?? "")}"+$"&identifier={Uri.EscapeDataString(request.identifier)}");
            }
            if (!response.IsSuccessStatusCode)
            {
                var errorCode = response.StatusCode switch
                {
                    HttpStatusCode.Conflict => "CredencialesInvalidas",
                    HttpStatusCode.NotFound => "CredencialesInvalidas",
                    HttpStatusCode.Unauthorized => "CredencialesInvalidas",
                    _ => "ErrorAutenticacion"
                };
                return Redirect($"/login?error={errorCode}");
            }
            var loginResponse = await response.Content.ReadFromJsonAsync<LoginResponse>();
            if (loginResponse is null || string.IsNullOrWhiteSpace(loginResponse.Token))
            {
                return Redirect("/login?error=ErrorAutenticacion");
            }
            ClaimsPrincipal principal;
            try
            {
                principal = ValidateJwt(loginResponse.Token);
            }
            catch (SecurityTokenException)
            {
                return Redirect("/login?error=TokenInvalido");
            }
            var identity = (ClaimsIdentity)principal.Identity!;
            identity.AddClaim(new Claim("access_token", loginResponse.Token));
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
            return Redirect("/");
        }

        [HttpPost("logout")]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Redirect("/login");
        }
        private ClaimsPrincipal ValidateJwt(string token)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = _configuration["Jwt:Key"];
            if (string.IsNullOrWhiteSpace(key))
            {
                throw new InvalidOperationException("No se encontro Jwt:Key en la configuracion");
            }
            var validationParameter = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                ValidIssuer = _configuration["Jwt:Issuer"],
                ValidAudience = _configuration["Jwt:Audience"],
                IssuerSigningKey = new SymmetricSecurityKey
             (Encoding.UTF8.GetBytes(key)),

                RoleClaimType = ClaimTypes.Role,
                NameClaimType = ClaimTypes.Name
            };

            return tokenHandler.ValidateToken(token, validationParameter, out _);
        }
    }
}
