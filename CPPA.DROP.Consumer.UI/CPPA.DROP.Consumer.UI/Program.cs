using Azure.Core;
using Azure.Identity;
using CPPA.DROP.Consumer.UI.Components;
using CPPA.DROP.Consumer.UI.Components.Validators;
using CPPA.DROP.Consumer.UI.Identity;
using CPPA.DROP.Consumer.UI.Services;
using CPPA.DROP.Consumers;
using CPPA.DROP.SharedKernel.Contracts.Identity;
using CPPA.DROP.SharedKernel.Settings;
using CPPA.Infrastructure.AzureCommunicationServices;
using CPPA.Infrastructure.Identity;
using CPPA.SharedKernel.DTOs.Consumers;
using FluentValidation;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.Extensions.Caching.StackExchangeRedis;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.JSInterop;
using StackExchange.Redis;
using System.IdentityModel.Tokens.Jwt;
using static System.Net.WebRequestMethods;

var builder = WebApplication.CreateBuilder(args);

// ----------------------------
// 1️⃣ OIDC Configuration
// ----------------------------
var oidcConfig = new OidcConfig();
builder.Configuration.GetSection("OidcConfig").Bind(oidcConfig);
builder.Services.Configure<OidcConfig>(builder.Configuration.GetSection("OidcConfig"));

if (string.IsNullOrWhiteSpace(oidcConfig.Authority) || string.IsNullOrWhiteSpace(oidcConfig.ClientId) || string.IsNullOrWhiteSpace(oidcConfig.Instance))
{
    throw new InvalidOperationException("OidcConfig section is missing or incomplete.");
}

// ----------------------------
// 2️⃣ Core Services
// ----------------------------
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();

builder.Services.AddHttpContextAccessor();
builder.Services.AddHttpClient();
builder.Services.AddSingleton<TokenHolder>();

builder.Services.AddScoped<ITokenService>(sp =>
{
    var logger = sp.GetRequiredService<ILogger<TokenService>>();
    return new TokenService(
        sp.GetRequiredService<IHttpContextAccessor>(),
        sp.GetRequiredService<IHttpClientFactory>(),
        logger,
        oidcConfig.Authority!,
        oidcConfig.ClientId!,
        oidcConfig.ClientSecret!
    );
});

builder.Services.AddScoped<IValidator<ConsumerIdentityFormDto>, ConsumerIdentityFormValidator>();

builder.Services.AddScoped<ConsumerApiClient>();
builder.Services.AddScoped<SpinnerService>();
builder.Services.AddScoped<SharedRequestService>();
builder.Services.AddScoped<EmailVerificationApiService>();
builder.Services.AddScoped<PhoneVerificationApiService>();
builder.Services.AddSingleton<NavigationStateService>();
builder.Services.AddSingleton<EmailService>();
builder.Services.AddSingleton<PageTitleService>();
builder.Services.AddScoped<PdfGenerationService>();
builder.Services.AddScoped<IEmailEncryptionService, EmailEncryptionService>();
builder.Services.AddScoped<ISubscriptionEmailService, SubscriptionEmailService>();
builder.Services.ConfigureCookieOidcRefresh(CookieAuthenticationDefaults.AuthenticationScheme, oidcConfig.Instance!);
builder.Services.AddServerSideBlazor();

builder.Services.AddInfrastructureServices(builder.Configuration);

// ----------------------------
// 3️⃣ Authentication & Authorization
// ----------------------------
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = oidcConfig.Instance;
})
.AddCookie(CookieAuthenticationDefaults.AuthenticationScheme) // ✅ this registers the 'Cookies' scheme
.AddOpenIdConnect(oidcConfig.Instance!, options =>
{
    options.SignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.Authority = oidcConfig.Authority;
    options.ClientId = oidcConfig.ClientId;
    options.ClientSecret = oidcConfig.ClientSecret;
    options.ResponseType = OpenIdConnectResponseType.Code;
    options.ResponseMode = OpenIdConnectResponseMode.Query;
    options.SaveTokens = true;
    options.UsePkce = true;
    options.MapInboundClaims = false;
    options.CallbackPath = new PathString($"/signin-{oidcConfig.Instance}");
    options.UsePkce = true;
    options.TokenValidationParameters.NameClaimType = JwtRegisteredClaimNames.Name;
    options.TokenValidationParameters.RoleClaimType = "roles";
    options.SignedOutCallbackPath = new PathString($"/signout-callback-{oidcConfig.Instance}");
    options.RemoteSignOutPath = new PathString($"/signout-{oidcConfig.Instance}");
    options.RequireHttpsMetadata = true;
    options.GetClaimsFromUserInfoEndpoint = false;
    options.PushedAuthorizationBehavior = PushedAuthorizationBehavior.Disable;
    options.Scope.Clear();
    foreach (var scope in oidcConfig.Scope.Split(' ', StringSplitOptions.RemoveEmptyEntries))
    {
        options.Scope.Add(scope);
    }

    options.Events.OnRedirectToIdentityProvider = ctx =>
    {
        var scheme = ctx.Request.Cookies["authn_scheme"] ?? oidcConfig.AuthnScheme;

        ctx.ProtocolMessage.Parameters.Add("scheme", scheme);
        return Task.CompletedTask;
    };

    options.Events.OnRedirectToIdentityProviderForSignOut = ctx =>
    {
        ctx.ProtocolMessage.ClientId = options.ClientId;
        ctx.ProtocolMessage.IdTokenHint = null;
        return Task.CompletedTask;
    };

    options.Events.OnSignedOutCallbackRedirect = ctx =>
    {
        ctx.Response.Redirect(options.SignedOutRedirectUri);
        ctx.HandleResponse();
        return Task.CompletedTask;
    };
});
builder.Services.Configure<CookiePolicyOptions>(options =>
{
    options.Secure = CookieSecurePolicy.Always;
});

builder.Services.AddDistributedMemoryCache();

//if (!builder.Environment.IsDevelopment())
//{

//    builder.Services.AddSignalR().AddAzureSignalR(options =>
//    {
//        options.ConnectionString = builder.Configuration.GetValue<string>("AzureSignalrConnectionString");
//    });

//    builder.Services.AddStackExchangeRedisCache(options =>
//    {
//        options.Configuration = builder.Configuration.GetValue<string>("RedisCacheConnectionString");
//        options.InstanceName = "ConsumerCache_";
//    });

//}

builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration["RedisCacheConnectionString"];
    options.InstanceName = "ConsumerCache_";
});

builder.Services.AddStackExchangeRedisCache(options =>
{
    var config = builder.Configuration;
    var env = builder.Environment;
    var redisConnection = builder.Configuration["RedisCacheConnectionString"];
    var redisHost = builder.Configuration["RedisHost"];


    if (redisHost != null && !string.IsNullOrEmpty(redisHost))
    {
        // Case 1: Managed Identity / Azure AD token auth
        options.ConfigurationOptions = GetRedisConfigurationWithToken(redisHost, env);
        options.InstanceName = "AdminCache_";
    }
    else if (!string.IsNullOrEmpty(redisConnection) &&
        redisConnection.Contains("password=", StringComparison.OrdinalIgnoreCase))
    {
        // Case 2: full connection string (local dev or key-based)
        options.Configuration = redisConnection;
        options.InstanceName = "AdminCache_";
    }
    else
    {
        throw new InvalidOperationException("Neither Redis connection string nor host is configured.");
    }
});


var production = builder.Configuration["Production"];
if (production == "Y")
{

    builder.Services.AddSignalR().AddAzureSignalR(options =>
    {
        options.ConnectionString = builder.Configuration.GetValue<string>("AzureSignalrConnectionString");
    });

}

builder.Services.AddApplicationInsightsTelemetry(options =>
{
    options.ConnectionString = builder.Configuration["APPLICATIONINSIGHTS"];
});

builder.Services.AddResponseCompression(opts =>
{
    opts.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat(new[] { "application/octet-stream" });
});

builder.Services.AddScoped<AuthenticationStateProvider, PersistingAuthenticationStateProvider>();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddAuthorization();
// ----------------------------
// 4️⃣ HTTP Clients
// ----------------------------
var apiBaseUrl = builder.Configuration["ApiSettings:BaseUrl"];
if (string.IsNullOrWhiteSpace(apiBaseUrl))
    throw new InvalidOperationException("Missing ApiSettings:BaseUrl");

builder.Services.AddHttpClient("RecaptchaApi", client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
});

builder.Services.AddHttpClient("ConsumerApi", http =>
{
    http.BaseAddress = new Uri(apiBaseUrl ?? "https://localhost:5001/api/");
});
if (!builder.Environment.IsDevelopment())
{
    builder.Services.AddDataProtection()
        .PersistKeysToFileSystem(new DirectoryInfo(builder.Configuration.GetValue<string>("FileMountPoint")))
        .ProtectKeysWithAzureKeyVault(new Uri(builder.Configuration.GetValue<string>("DataProtectionKeyUrl")),
                                      new DefaultAzureCredential())
        .SetApplicationName("Consumer.UI");
}

// ----------------------------
// 5️⃣ Middleware Pipeline
// ----------------------------
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseCookiePolicy();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>()
   .AddInteractiveWebAssemblyRenderMode()
   .AddInteractiveServerRenderMode();
    
app.MapGroup("/authentication").MapLoginAndLogout(oidcConfig.Instance!);

app.Run();


static ConfigurationOptions GetRedisConfigurationWithToken(string host, IHostEnvironment env)
{
    TokenCredential credential;

    if (env.IsDevelopment())
        credential = new AzureCliCredential();           // Local dev (uses az login)
    else
        credential = new ManagedIdentityCredential();    // Azure environment (uses MI)

    var tokenRequestContext = new TokenRequestContext(new[] { "https://redis.azure.com/.default" });
    var token = credential.GetToken(tokenRequestContext, default);

    var options = new ConfigurationOptions
    {
        EndPoints = { { host, 6380 } },
        Ssl = true,
        Password = token.Token
    };

    return options;
}