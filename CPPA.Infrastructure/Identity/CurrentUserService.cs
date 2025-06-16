using CPPA.SharedKernel .Interfaces;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace CPPA.Infrastructure.Identity
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string? UserId =>
            _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier) ??
            _httpContextAccessor.HttpContext?.User?.FindFirstValue("sub");

        public string? UserName =>
            _httpContextAccessor.HttpContext?.User?.FindFirstValue("preferred_username") ??
            _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Email);

        public IEnumerable<string> Roles =>
            _httpContextAccessor.HttpContext?.User?.Claims
                .Where(c => c.Type == ClaimTypes.Role || c.Type == "roles")
                .Select(c => c.Value) ?? Enumerable.Empty<string>();

        public string? UserType =>
            _httpContextAccessor.HttpContext?.User?.FindFirstValue("user_type") ?? "Unknown";

        public string? Email =>
            _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Email) ??
            _httpContextAccessor.HttpContext?.User?.FindFirstValue("preferred_username");
    }
}
