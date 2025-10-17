using Azure.Core;
using Azure.Identity;
using CPPA.Application.Common.CQRS;
using CPPA.Application.Common.CQRS.DataBroker;
using CPPA.Application.Common.CQRS.DataDownload;
using CPPA.Application.DependencyInjection;
using CPPA.CrossCutting.Middleware;
using CPPA.DROP.DataBroker.API.Middleware;
using CPPA.Infrastructure.AzureBlobStorage;
using CPPA.Infrastructure.AzureDataLakeStorage;
using CPPA.Infrastructure.DataExport;
using CPPA.Infrastructure.Identity;
using CPPA.Infrastructure.Messaging;
using CPPA.Infrastructure.Zendesk;
using CPPA.Persistence.DependencyInjection;
using CPPA.SharedKernel.DTOs.DataBrokers;
using CPPA.SharedKernel.Interfaces;
using CPPA.SharedKernel.Settings;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Web;
using Microsoft.OpenApi.Models;
using StackExchange.Redis;
using System.IdentityModel.Tokens.Jwt;
using System.Threading.Channels;

var builder = WebApplication.CreateBuilder(args);

// Load user secrets
builder.Configuration.AddUserSecrets<Program>();

// Add services to the container.
if (!builder.Environment.IsDevelopment())
{

    builder.Services.AddDataProtection()
       .PersistKeysToFileSystem(new DirectoryInfo(builder.Configuration.GetValue<string>("FileMountPoint")))
       .ProtectKeysWithAzureKeyVault(new Uri(builder.Configuration.GetValue<string>("DataProtectionKeyUrl")),
                                    new DefaultAzureCredential())
                                    .SetApplicationName("CppaDropDbrkAdminApi");
}


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
// Swagger with Bearer auth support
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v2", new OpenApiInfo
    {
        Title = "CPPA Drop REST API",
        Version = "v2",
        Description = "California Privacy Protection Agency Drop REST API"
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });

    c.AddSecurityDefinition("ApiKey", new OpenApiSecurityScheme
    {
        Description = "API Key needed to access the endpoints. Use: X-API-KEY: {key}",
        Name = "X-API-KEY",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "ApiKeyScheme"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "ApiKey"
                }
            },
            Array.Empty<string>()
        }
    });
});

JwtSecurityTokenHandler.DefaultMapInboundClaims = false;

builder.Services.Configure<CookiePolicyOptions>(options =>
{
    options.Secure = CookieSecurePolicy.Always;
});


builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddMicrosoftIdentityWebApi(builder.Configuration.GetSection("AzureAd"));

builder.Services.AddAuthorization(options =>
{
    //By default, all incoming requests will be authorized according to the default policy
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();

    options.AddPolicy("Customer Readers", policy => policy.RequireClaim("roles", "Customer_Readers"));

});

// CORS from config
var corsList = builder.Configuration.GetSection("AuthenticationSettings:CorsList").Get<string[]>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy", policy =>
    {
        if (corsList is { Length: > 0 })
            policy.WithOrigins(corsList);
        else
            policy.AllowAnyOrigin();

        policy.AllowAnyMethod().AllowAnyHeader();
    });
});

builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddPersistenceServices(builder.Configuration);

// Register MediatR for CQRS handlers
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssemblies(
        typeof(CreateEntityCommand<,,>).Assembly,
        typeof(ListEntitiesQueryHandler<,>).Assembly,
        typeof(GenericQueryHandler<,>).Assembly,
        typeof(DataBrokerSnapshotQueryHandler).Assembly,
        typeof(ValidateApiKeyQueryHandler).Assembly,
        typeof(NewRequestsForDatabrokerCommandHandler).Assembly
    );
});

// AutoMapper
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

// Recaptcha Settings
builder.Services.Configure<RecaptchaSettings>(builder.Configuration.GetSection("Recaptcha"));
builder.Services.Configure<ZendeskOptions>(builder.Configuration.GetSection("Zendesk"));

// AzureServiceBus
builder.Services.Configure<AzureServiceBusOptions>(builder.Configuration.GetSection("AzureServiceBus"));
builder.Services.AddSingleton<IMessageBusService, AzureServiceBusService>();

// ADLS
builder.Services.Configure<AzureBlobStorageOptions>(builder.Configuration.GetSection("AzureDataLakeStorage"));
builder.Services.AddSingleton<ILogMessageHandler, AzureBlobLogHandler>();
builder.Services.AddTransient<IZendeskService, ZendeskService>();
builder.Services.AddHostedService<ServiceBusLogSubscriber>();

//builder.Services.Configure<CPPA.Infrastructure.AzureDataLakeStorage.DataPushOptions>(builder.Configuration.GetSection("DataPushOptions"));
//builder.Services.AddSingleton<IPushStorageService, CPPA.Infrastructure.AzureDataLakeStorage.PushBlobStorageService>();

// DataExport
// Register a singleton channel for work items
builder.Services.AddSingleton(Channel.CreateUnbounded<DataExportWorkItem>());
builder.Services.AddHostedService<DataExportBackgroundService>();

// Redis Caching
builder.Services.AddStackExchangeRedisCache(options =>
{
    var config = builder.Configuration;
    var env = builder.Environment;
    var redisConnection = config.GetConnectionString("RedisCacheConnectionString");
    var redisHost = config.GetValue<string>("RedisHost"); // e.g. mycache.redis.cache.windows.net


    if (!string.IsNullOrEmpty(redisHost))
    {
        // Case 1: Managed Identity / Azure AD token auth
        options.ConfigurationOptions = GetRedisConfigurationWithToken(redisHost, env);
        options.InstanceName = "DataBroker.API";
    }
    else if (!string.IsNullOrEmpty(redisConnection) &&
        redisConnection.Contains("password=", StringComparison.OrdinalIgnoreCase))
    {
        // Case 2: full connection string (local dev or key-based)
        options.Configuration = redisConnection;
        options.InstanceName = "DataBroker.API";
    }
    else
    {
        throw new InvalidOperationException("Neither Redis connection string nor host is configured.");
    }
});


builder.Services.AddApplicationInsightsTelemetry(options =>
{
    options.ConnectionString = builder.Configuration["APPLICATIONINSIGHTS"];
});

#if DEBUG
Microsoft.IdentityModel.Logging.IdentityModelEventSource.ShowPII = true;
#endif

var app = builder.Build();

// Swagger UI in development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v2/swagger.json", "CPPA Drop REST API V2");
    });
}

// Middleware pipeline
app.UseHttpsRedirection();
app.UseMiddleware<GlobalExceptionMiddleware>();
app.UseMiddleware<ApiKeyMiddleware>();
app.UseJwtTokenDecoderMiddleware();
app.UseCors("CorsPolicy");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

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