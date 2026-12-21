using Application.Interfaces;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;


namespace Infrastructure.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpAccessor;
        public CurrentUserService(IHttpContextAccessor httpAccesor)
        {
            _httpAccessor = httpAccesor;
        }
        public Guid? Uid { get { var claim = _httpAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier);
                if (claim==null) return null; 

                return Guid.TryParse(claim.Value, out var uid) ? uid : null;
            } }
    }
}
