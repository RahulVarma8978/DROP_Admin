using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using CPPA.SharedKernel.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.Extensions.Logging;

namespace CPPA.Infrastructure.Identity;

public class CurrentUserServiceApi : ICurrentUserService
{
    public string? UserId { get; set; }
    public string? UserName { get; set; }
    public IEnumerable<string>? Roles { get; set; }
    public string? UserType { get; set; }
    public string? Email { get; set; }
}


// You may need to install the Microsoft.AspNetCore.Http.Abstractions package into your project
public class JwtTokenDecoderMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<JwtTokenDecoderMiddleware> _logger;

    public JwtTokenDecoderMiddleware(RequestDelegate next, ILogger<JwtTokenDecoderMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public Task Invoke(HttpContext httpContext, ICurrentUserService currentUserService)
    {

        var authHeader = httpContext.Request.Headers["Authorization"].FirstOrDefault();

        // Validate that a token exists
        if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
        {
            // No token, continue without setting user information
            return _next(httpContext);
        }

        var token = authHeader.Split(" ")[1]; // Extract the token

        // Optional: Decode the JWT for logging/debugging
        var handler = new JwtSecurityTokenHandler();
        try
        {
            var jwtToken = handler.ReadJwtToken(token);


            currentUserService.UserId = jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value ??
                                         jwtToken.Claims.FirstOrDefault(c => c.Type == "sub")?.Value;

            currentUserService.UserName = jwtToken.Claims.FirstOrDefault(c => c.Type == "preferred_username")?.Value ??
                                           jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;

            currentUserService.Roles = jwtToken.Claims.Where(c => c.Type == ClaimTypes.Role || c.Type == "roles")
                                        .Select(c => c.Value) ?? Enumerable.Empty<string>();

            currentUserService.UserType = jwtToken.Claims.FirstOrDefault(c => c.Type == "user_type")?.Value ??
                                           "Unknown";

            currentUserService.Email = jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value ??
                                        jwtToken.Claims.FirstOrDefault(c => c.Type == "preferred_username")?.Value;

        }
        catch (Exception ex)
        {
            _logger.LogError($"Token validation failed: {ex.Message}");
        }


        return _next(httpContext);
    }
}

// Extension method used to add the middleware to the HTTP request pipeline.
public static class Middleware1Extensions
{
    public static IApplicationBuilder UseJwtTokenDecoderMiddleware(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<JwtTokenDecoderMiddleware>();
    }
}
