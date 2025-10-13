using Azure.Core;
using Azure.Extensions.AspNetCore.DataProtection.Keys;
using Azure.Identity;
using CPPA.Application.Common.CQRS;
using CPPA.Application.DependencyInjection;
using CPPA.CrossCutting.Middleware;
using CPPA.CrossCuttingConcerns.Authorization;
using CPPA.Domain.Entities.Consumer;
using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.Infrastructure.AzureBlobStorage;
using CPPA.Infrastructure.AzureDataLakeStorage;
using CPPA.Infrastructure.Identity;
using CPPA.Infrastructure.Messaging;
using CPPA.Persistence.Contexts;
using CPPA.Persistence.DependencyInjection;
using CPPA.SharedKernel.DTOs.Consumers;
using CPPA.SharedKernel.DTOs.CppaUsers;
using CPPA.SharedKernel.DTOs.DataBrokers;
using CPPA.SharedKernel.Interfaces;
using CPPA.SharedKernel.Results;
using CPPA.SharedKernel.Settings;
using IdentityModel.AspNetCore;
using IdentityModel.AspNetCore.OAuth2Introspection;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Azure.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Web;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using StackExchange.Redis;
using System.Text.Json.Serialization;


var builder = WebApplication.CreateBuilder(args);


if (!builder.Environment.IsDevelopment())
{

    builder.Services.AddDataProtection()
       .PersistKeysToFileSystem(new DirectoryInfo(builder.Configuration.GetValue<string>("FileMountPoint")))
       .ProtectKeysWithAzureKeyVault(new Uri(builder.Configuration.GetValue<string>("DataProtectionKeyUrl")),
                                    new DefaultAzureCredential())
                                    .SetApplicationName("CppaDropAdminApi");
}

// 🔐 Load user secrets
builder.Configuration.AddUserSecrets<Program>();

builder.Services.AddControllers();
builder.Configuration.AddUserSecrets<Program>();
builder.Services.AddEndpointsApiExplorer();

// 🔐 Swagger with Bearer auth support
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v2", new OpenApiInfo
    {
        Title = "CPPA Drop Admin REST API",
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
});
builder.Services.AddDbContext<CPPADbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("AzureDbConnection")));

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
});
// 🔐 Authentication (JWT + OAuth2 Introspection)
//builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
//    .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
//    {
//        options.RequireHttpsMetadata = false;
//        options.Authority = builder.Configuration["AuthenticationSettings:Authority"];
//        options.Audience = builder.Configuration["AuthenticationSettings:ApiName"];
//        options.TokenValidationParameters.ValidTypes = ["at+jwt"];
//        options.ForwardDefaultSelector = TokenManagementSelector.ForwardReferenceToken("introspection");
//    })
//    .AddOAuth2Introspection("introspection", options =>
//    {
//        options.Authority = builder.Configuration["AuthenticationSettings:Authority"];
//        options.ClientId = builder.Configuration["AuthenticationSettings:ApiName"];
//        options.ClientSecret = builder.Configuration["AuthenticationSettings:ApiSecret"];
//    });

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddMicrosoftIdentityWebApi(builder.Configuration.GetSection("AzureAd"));

builder.Services.AddAuthorization(options =>
{
    //By default, all incoming requests will be authorized according to the default policy
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();

});


// 🔄 CORS from config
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


// 🧩 Register Application, Infrastructure, and Persistence layers
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddPersistenceServices(builder.Configuration);
// ✅ Register MediatR for CQRS handlers
// ✅ Register MediatR for CQRS handlers
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssemblies(
        typeof(CreateEntityCommand<,,>).Assembly,
        typeof(ListEntitiesQueryHandler<,>).Assembly
    );
});


builder.Services.AddScoped<IRequestHandler<UpdateEntityCommand<DataBroker, DataBrokerReadDto>, Unit>, UpdateEntityCommandHandler<DataBroker, DataBrokerReadDto>>();


// ✅ Explicitly register open generic handler
builder.Services.AddTransient<
    IRequestHandler<
        ListEntitiesQuery<DataBroker, DataBrokerReadDto>,
        PaginatedResult<DataBrokerReadDto>
    >,
    ListEntitiesQueryHandler<DataBroker, DataBrokerReadDto>
>();
builder.Services.AddTransient<
    IRequestHandler<
        GetEntityByIdQuery<DataBroker, DataBrokerReadDto>,
        DataBrokerReadDto
    >,
    GetEntityByIdQueryHandler<DataBroker, DataBrokerReadDto>
>();

builder.Services.AddTransient<
    IRequestHandler<
        UpdateEntityCommand<DataBroker, DataBrokerProfileUpdateDto>,
        Unit
    >,
    UpdateEntityCommandHandler<DataBroker, DataBrokerProfileUpdateDto>
>();

builder.Services.AddTransient<
    IRequestHandler<
        UpdateEntityCommand<DataBroker, DataBrokerReadDto>,
        Unit
    >,
    UpdateEntityCommandHandler<DataBroker, DataBrokerReadDto>
>();

builder.Services.AddTransient<
    IRequestHandler<
        UpdateEntityCommand<LookUpCode, DataBrokerStatusUpdateDto>,
        Unit
    >,
    UpdateEntityCommandHandler<LookUpCode, DataBrokerStatusUpdateDto>
>();
builder.Services.AddTransient<
    IRequestHandler<
        GetEntityByIdQuery<CommunicationTemplate, CommunicationTemplateReadDto>,
        CommunicationTemplateReadDto
    >,
    GetEntityByIdQueryHandler<CommunicationTemplate, CommunicationTemplateReadDto>
>();
builder.Services.AddTransient<
    IRequestHandler<
        ListEntitiesQuery<LookUpCode, LookUpCodeReadDto>,
        PaginatedResult<LookUpCodeReadDto>
    >,
    ListEntitiesQueryHandler<LookUpCode, LookUpCodeReadDto>
>();
builder.Services.AddTransient<
    IRequestHandler<
        ListEntitiesQuery<CommunicationTemplate, CommunicationTemplateReadDto>,
        PaginatedResult<CommunicationTemplateReadDto>
    >,
    ListEntitiesQueryHandler<CommunicationTemplate, CommunicationTemplateReadDto>
>();

builder.Services.AddTransient<
    IRequestHandler<
        UpdateEntityCommand<CommunicationTemplate, CommunicationTemplateReadDto>,
        Unit
    >,
    UpdateEntityCommandHandler<CommunicationTemplate, CommunicationTemplateReadDto>
>();

builder.Services.AddTransient<
    IRequestHandler<
        GetEntityByIdQuery<CommunicationTemplate, CommunicationTemplateReadDto>,
        CommunicationTemplateReadDto
    >,
    GetEntityByIdQueryHandler<CommunicationTemplate, CommunicationTemplateReadDto>
>();

builder.Services.AddTransient<
    IRequestHandler<GenericQuery<DataBrokerUser, DataBrokerUserDto>, DataBrokerUserDto>,
    GenericQueryHandler<DataBrokerUser, DataBrokerUserDto>
>();
builder.Services.AddTransient<
    IRequestHandler<CreateEntityCommand<DataBrokerUser, DataBrokerUserCreateDto, Guid>, Guid>,
    CreateEntityCommandHandler<DataBrokerUser, DataBrokerUserCreateDto, Guid>
>();

builder.Services.AddTransient<
    IRequestHandler<CreateEntityCommand<DataBroker, DataBrokerCreateDto, Guid>, Guid>,
    CreateEntityCommandHandler<DataBroker, DataBrokerCreateDto, Guid>
>();
builder.Services.AddTransient<
    IRequestHandler<CreateEntityCommand<CppaUser, CppaUserCreateDto, Guid>, Guid>,
    CreateEntityCommandHandler<CppaUser, CppaUserCreateDto, Guid>
>();

builder.Services.AddTransient<
    IRequestHandler<CreateEntityCommand<CppaUser, CppaUserCreateDto, Guid>, Guid>,
    CreateEntityCommandHandler<CppaUser, CppaUserCreateDto, Guid>
>();
builder.Services.AddTransient<
    IRequestHandler<
        ListEntitiesQuery<CppaUser, CppaUserReadDto>,
        PaginatedResult<CppaUserReadDto>
    >,
    ListEntitiesQueryHandler<CppaUser, CppaUserReadDto>
>();


builder.Services.AddTransient<
    IRequestHandler<CreateEntityCommand<CppaUser, CppaUserCreateDto, Guid>, Guid>,
    CreateEntityCommandHandler<CppaUser, CppaUserCreateDto, Guid>
>();


// 🔁 AutoMapper
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

// 🔐 Recaptcha Settings
builder.Services.Configure<RecaptchaSettings>(builder.Configuration.GetSection("Recaptcha"));

// 🔄 Redis Caching
//builder.Services.AddStackExchangeRedisCache(options =>
//{
//    options.Configuration = builder.Configuration.GetConnectionString("RedisCacheConnectionString");
//    options.InstanceName = "AdminCache_";
//});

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

builder.Services.Configure<AzureServiceBusOptions>(builder.Configuration.GetSection("AzureServiceBus"));
builder.Services.AddSingleton<IMessageBusService, AzureServiceBusService>();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
// ADLS
builder.Services.Configure<AzureBlobStorageOptions>(builder.Configuration.GetSection("AzureDataLakeStorage"));
builder.Services.AddSingleton<ILogMessageHandler, AzureBlobLogHandler>();
builder.Services.AddHostedService<ServiceBusLogSubscriber>();

//builder.Services.Configure<CPPA.Infrastructure.AzureDataLakeStorage.DataPushOptions>(builder.Configuration.GetSection("DataPushOptions"));
//builder.Services.AddSingleton<IPushStorageService, CPPA.Infrastructure.AzureDataLakeStorage.PushBlobStorageService>();
var app = builder.Build();

// 🌐 Swagger UI in development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v2/swagger.json", "CPPA Drop REST API V2");
    });
}

// 🌍 Middleware pipeline
app.UseHttpsRedirection();
app.UseMiddleware<GlobalExceptionMiddleware>();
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