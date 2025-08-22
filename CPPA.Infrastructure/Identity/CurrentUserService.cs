using CPPA.SharedKernel .Interfaces;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace CPPA.Infrastructure.Identity
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        private string? _userId;
        private string? _userName;
        private IEnumerable<string>? _roles;
        private string? _userType;
        private string? _email;


        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string? UserId
        {
            get => _userId ??
                _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier) ??
                _httpContextAccessor.HttpContext?.User?.FindFirstValue("sub");
            set => _userId = value;
        }

        public string? UserName
        {
            get => _userName ??
                _httpContextAccessor.HttpContext?.User?.FindFirstValue("preferred_username") ??
                _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Email);
            set => _userName = value;
        }

        public IEnumerable<string> Roles
        {
            get => _roles ??
                _httpContextAccessor.HttpContext?.User?.Claims
                    .Where(c => c.Type == ClaimTypes.Role || c.Type == "roles")
                    .Select(c => c.Value) ?? Enumerable.Empty<string>();
            set => _roles = value;
        }

        public string? UserType
        {
            get => _userType ??
                _httpContextAccessor.HttpContext?.User?.FindFirstValue("user_type") ?? "Unknown";
            set => _userType = value;
        }

        public string? Email
        {
            get => _email ??
                _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Email) ??
                _httpContextAccessor.HttpContext?.User?.FindFirstValue("preferred_username");
            set => _email = value;
        }
    }
}
