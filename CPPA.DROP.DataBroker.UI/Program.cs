using Azure.Core;
using Azure.Identity;
using CPPA.Application.Validators.DataBrokers;
using CPPA.DROP.DataBroker.UI;
using CPPA.DROP.DataBroker.UI.Components;
using CPPA.DROP.DataBroker.UI.Identity;
using CPPA.DROP.DataBroker.UI.Services;
using CPPA.Infrastructure.Identity;
using CPPA.SharedKernel.DTOs.DataBrokers;
using CPPA.SharedKernel.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Components.Server;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Graph;
using Microsoft.Identity.Web;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

if (!builder.Environment.IsDevelopment())
{
    builder.Services.AddDataProtection()
        .PersistKeysToFileSystem(new DirectoryInfo(builder.Configuration.GetValue<string>("FileMountPoint")))
        .ProtectKeysWithAzureKeyVault(new Uri(builder.Configuration.GetValue<string>("DataProtectionKeyUrl")),
                                      new DefaultAzureCredential())
        .SetApplicationName("CppaDropDbrkAdmin");
}

//Dependency Injection for various classes

// This is a service that makes calls to the web API project.
// Inject this into the UI component that needs to make API calls
builder.Services.AddTransient<AuthorizationHeaderHttpHandler>();

builder.Services.AddScoped<DataBrokerApiClient>();

// Add HttpClient for API calls
//builder.Services.AddHttpClient("DataBrokerApi", client =>
//{
//    client.BaseAddress = new Uri(builder.Configuration["Api:BaseUrl"] ?? "https://localhost:5001/");
//});
    //.AddHttpMessageHandler<AuthorizationHeaderHttpHandler>();

builder.Services.AddScoped(sp =>
    sp.GetRequiredService<IHttpClientFactory>().CreateClient("DataBrokerApi"));

//Add the AppState to share data between server and client components
builder.Services.AddScoped<AppState>();
builder.Services.AddScoped<ElavonHppService>();
builder.Services.Configure<ElavonConfigDto>(builder.Configuration.GetSection("Elavon"));


builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<RevalidatingServerAuthenticationStateProvider, RevalidatingAuthStateProvider>();
builder.Services.AddCascadingAuthenticationState();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// This will ensure that only secure cookies are allowed
builder.Services.Configure<CookiePolicyOptions>(options =>
{
    options.Secure = CookieSecurePolicy.Always;
});

//Redis Cache Configuration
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
        options.InstanceName = "DbrkAdminCache_";
    }
    else if (!string.IsNullOrEmpty(redisConnection) &&
        redisConnection.Contains("password=", StringComparison.OrdinalIgnoreCase))
    {
        // Case 2: full connection string (local dev or key-based)
        options.Configuration = redisConnection;
        options.InstanceName = "DbrkAdminCache_";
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


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader();
    });
});


builder.Services.AddAuthentication(OpenIdConnectDefaults.AuthenticationScheme)
    .AddMicrosoftIdentityWebApp(options =>
    {
        builder.Configuration.GetSection("AzureAd").Bind(options);
        options.Events = new OpenIdConnectEvents
        {
            OnTokenValidated = context =>
            {
                var claims = context.Principal?.Claims;
                if (claims?.Any(c => c.Type == "acr" && c.Value.Contains("urn:microsoft:cae")) == true)
                {
                    Console.WriteLine("CAE-capable token validated.");
                }
                return Task.CompletedTask;
            },
            OnUserInformationReceived = context =>
            {
                var claims = context.Principal?.Claims;
                if (claims?.Any(c => c.Type == "acr" && c.Value.Contains("urn:microsoft:cae")) == true)
                {
                    Console.WriteLine("CAE-capable token received.");
                }
                return Task.CompletedTask;
            },
            OnRemoteFailure = context =>
            {
                //context.Response.Redirect("/Logout");
                // Capture the user's email address from the claims
                var emailAddress = context.HttpContext.Request.Query["login_hint"].ToString();

                if (!string.IsNullOrEmpty(emailAddress))
                    Console.WriteLine($"Captured User Email: {emailAddress}");
                context.Response.Redirect("/useraccountsetup");
                context.HandleResponse();
                return Task.CompletedTask;
            },
            OnAuthenticationFailed = context =>
            {
                context.Response.Redirect("/Error");
                context.HandleResponse();
                return Task.CompletedTask;
            },
            OnAccessDenied = context =>
            {
                context.Response.Redirect("/AccessDenied");
                context.HandleResponse();
                return Task.CompletedTask;
            }
        };
    })
    .EnableTokenAcquisitionToCallDownstreamApi(new[] { builder.Configuration["Api:Scopes"] })
    .AddDownstreamApi("DataBrokerApi", builder.Configuration.GetSection("Api"))
    .AddDistributedTokenCaches();

builder.Services.AddAuthorization(options =>
{
    //By default, all incoming requests will be authorized according to the default policy
    //options.FallbackPolicy = new AuthorizationPolicyBuilder()
    //    .RequireAuthenticatedUser()
    //    .Build();
    var adminOrDataBrokerArray = new[] { builder.Configuration.GetValue<string>("DropAdminGroupClaim"), builder.Configuration.GetValue<string>("DropDataBrokerGroupClaim") };
    options.AddPolicy("DropAdminsOrDropDataBrokers", policy => policy.RequireClaim("groups", adminOrDataBrokerArray));
    options.AddPolicy("DropAdmins", policy => policy.RequireClaim("groups", builder.Configuration.GetValue<string>("DropAdminGroupClaim")));
    options.AddPolicy("DropDataBrokers", policy => policy.RequireClaim("groups", builder.Configuration.GetValue<string>("DropDataBrokerGroupClaim")));
});

// Add the GraphUserService to the DI container
builder.Services.AddScoped<GraphUserService>();


//Custom authentication provider for Graph tokens

var graphScopes = builder.Configuration.GetValue<string>("DownstreamApi:Scopes")?.Split(' ');
builder.Services.AddScoped<IAuthenticationProvider>(sp =>
{
    var tokenAcquisition = sp.GetRequiredService<ITokenAcquisition>();
    TokenProvider tokenProvider = new TokenProvider(tokenAcquisition);
    tokenProvider.graphScopes = graphScopes;
    return new BaseBearerTokenAuthenticationProvider(tokenProvider);
});


// GraphServiceClient with delegated permissions
builder.Services.AddScoped<GraphServiceClient>(sp =>
{
    var authProvider = sp.GetRequiredService<IAuthenticationProvider>();
    var httpClient = new HttpClient
    {
        BaseAddress = new Uri("https://graph.microsoft.com/v1.0/")
    };
    var requestAdapter = new HttpClientRequestAdapter(authProvider, httpClient: httpClient);
    return new GraphServiceClient(requestAdapter);
});

// Add services to the container.
builder.Services.AddBlazorBootstrap();
builder.Services.AddScoped<SpinnerService>();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

builder.Services.AddValidatorsFromAssemblyContaining<DataBrokerDtoValidator>();
//builder.Services.AddServerSideBlazor().AddCircuitOptions(o =>
//{
//    var app = builder.Build();
//    if (app.Environment.IsDevelopment()) // Assuming _env is injected IWebHostEnvironment
//    {
//        o.DetailedErrors = true;
//    }
//});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseCors("AllowAll");

}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseCookiePolicy();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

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