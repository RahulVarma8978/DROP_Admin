
using Azure.Core;
using Azure.Identity;
using CPPA.DROP.Admin.UI.Components;
using CPPA.DROP.Admin.UI.Identity;
using CPPA.DROP.Admin.UI.Services;
using CPPA.DROP.DataBroker.UI.Identity;
using CPPA.Infrastructure.Identity;
using CPPA.SharedKernel.Interfaces;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Server;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Options;
using Microsoft.Graph;
using Microsoft.Identity.Abstractions;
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
        .SetApplicationName("CppaDropAdmin");
}

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();


// I'm just using the declaration below for DropAdminApiCaller

//builder.Services.AddScoped<DropAdminApiCaller>(sp =>
//{
//    var httpClientFactory = sp.GetRequiredService<IHttpClientFactory>();
//    var downstreamApi = sp.GetRequiredService<IDownstreamApi>();
//    var config = sp.GetRequiredService<IConfiguration>();
//    var navigation = sp.GetRequiredService<NavigationManager>();

//    return new DropAdminApiCaller(httpClientFactory, downstreamApi, config, navigation);
//});

// Register typed HTTP client with access token injection, currently using DownstreamApi instead

//builder.Services.AddHttpClient(); // If you use HttpClient

// This is a service that makes calls to the web API project.
// Inject this into the UI component that needs to make API calls
builder.Services.AddTransient<AuthorizationHeaderHttpHandler>();

builder.Services.AddScoped<DropAdminApiCaller>();

builder.Services.AddScoped(sp =>
    sp.GetRequiredService<IHttpClientFactory>().CreateClient("DropAdminApi"));

//Redis cache with Managed Identity / Azure AD token auth support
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


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});



// Using downstreamApi instead

//builder.Services.AddHttpClient("DropAdminApi", client =>
//{
//    //client.BaseAddress = new Uri("https://localhost:5001/");
//    client.BaseAddress = new Uri(builder.Configuration["Api:BaseUrl"] ?? "https://localhost:5001/");
//});

builder.Services.AddAuthentication(OpenIdConnectDefaults.AuthenticationScheme)
    .AddMicrosoftIdentityWebApp(options =>
    {
        builder.Configuration.GetSection("AzureAd").Bind(options);
       // options.Authority = $"{builder.Configuration["AzureAd:Instance"]}{builder.Configuration["AzureAd:Domain"]}/{builder.Configuration["AzureAd:SignUpSignInPolicyId"]}/v2.0";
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
    .AddDownstreamApi("DropAdminApi", builder.Configuration.GetSection("Api"))
    .AddDistributedTokenCaches();
    //.AddMicrosoftGraph(builder.Configuration.GetSection("DownstreamApi"))
    //.AddDistributedTokenCaches();


var adminGroup = builder.Configuration.GetValue<string>("DropAdminGroupClaim");
var dataBrokerGroup = builder.Configuration.GetValue<string>("DropDataBrokerGroupClaim");
var dropEnforcementTeamGroup = builder.Configuration.GetValue<string>("DropEnforcementTeamClaim");




builder.Services.AddAuthorization(options =>
{
    var adminOrDataBrokerArray = new[] { builder.Configuration.GetValue<string>("DropAdminGroupClaim"), builder.Configuration.GetValue<string>("DropDataBrokerGroupClaim") };
    options.AddPolicy("DropAdmins", policy => policy.RequireClaim("groups", builder.Configuration.GetValue<string>("DropAdminGroupClaim")));
    options.AddPolicy("DropDataBrokers", policy => policy.RequireClaim("groups", builder.Configuration.GetValue<string>("DropDataBrokerGroupClaim")));
    options.AddPolicy("DropEnforcementTeam", policy => policy.RequireClaim("groups", builder.Configuration.GetValue<string>("DropEnforcementTeamClaim")));

    options.AddPolicy("ReadAccess", policy => policy.RequireClaim("groups", adminGroup, dataBrokerGroup, dropEnforcementTeamGroup));

    options.AddPolicy("WriteAccess", policy => policy.RequireClaim("groups", adminGroup, dataBrokerGroup));
    options.AddPolicy("AdminWriteAccess", policy => policy.RequireClaim("groups", adminGroup));
    options.AddPolicy("AdminAccess", policy => policy.RequireClaim("groups", adminGroup, dataBrokerGroup));

});

// Add the GraphUserService to the DI container
builder.Services.AddScoped<GraphUserService>();
builder.Services.AddScoped<GraphUserServices>();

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

// Provide default HttpClient using authorized one
builder.Services.AddScoped(sp =>
    sp.GetRequiredService<IHttpClientFactory>().CreateClient("CPPAAPI"));

builder.Services.AddBlazorBootstrap();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
var app = builder.Build();


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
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