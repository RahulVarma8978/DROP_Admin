using CPPA.Application.Common.CQRS;
using CPPA.Application.DependencyInjection;
using CPPA.CrossCutting.Middleware;
using CPPA.CrossCuttingConcerns.Authorization;
using CPPA.Application.Common.CQRS.Consumer;
using CPPA.Domain.Entities.Consumer;
using CPPA.Persistence.DependencyInjection;
using CPPA.SharedKernel.DTOs.Consumers;
using CPPA.SharedKernel.Interfaces;
using CPPA.SharedKernel.Results;
using CPPA.SharedKernel.Settings;
using IdentityModel.AspNetCore;
using IdentityModel.AspNetCore.OAuth2Introspection;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text.Json.Serialization;
using CPPA.Infrastructure.AzureBlobStorage;
using CPPA.Infrastructure.AzureDataLakeStorage;
using CPPA.Infrastructure.Messaging;
using Azure.Identity;
using Microsoft.AspNetCore.DataProtection;
using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.Infrastructure.Zendesk;
using Microsoft.AspNetCore.Authorization;

var builder = WebApplication.CreateBuilder(args);

// 🔐 Load user secrets
builder.Configuration.AddUserSecrets<Program>();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.MaxDepth = 64;
    });
builder.Services.AddEndpointsApiExplorer();

// 🔐 Swagger with Bearer auth support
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
});

// 🔐 Authentication (JWT + OAuth2 Introspection)
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
    {
        options.RequireHttpsMetadata = false;
        options.Authority = builder.Configuration["AuthenticationSettings:Authority"];
        options.Audience = builder.Configuration["AuthenticationSettings:ApiName"];
        options.TokenValidationParameters.ValidTypes = ["at+jwt"];
        options.ForwardDefaultSelector = TokenManagementSelector.ForwardReferenceToken("introspection");
    })
    .AddOAuth2Introspection("introspection", options =>
    {
        options.Authority = builder.Configuration["AuthenticationSettings:Authority"];
        options.ClientId = builder.Configuration["AuthenticationSettings:ApiName"];
        options.ClientSecret = builder.Configuration["AuthenticationSettings:ApiSecret"];
    });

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

if (!builder.Environment.IsDevelopment())
{
    builder.Services.AddDataProtection()
        .PersistKeysToFileSystem(new DirectoryInfo(builder.Configuration.GetValue<string>("FileMountPoint")))
        .ProtectKeysWithAzureKeyVault(new Uri(builder.Configuration.GetValue<string>("DataProtectionKeyUrl")),
                                      new DefaultAzureCredential())
        .SetApplicationName("Consumer.API");
}

// 🧩 Register Application, Infrastructure, and Persistence layers
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddPersistenceServices(builder.Configuration);

// ✅ Register MediatR for CQRS handlers
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssemblies(
        typeof(CreateEntityCommand<,,>).Assembly,
        typeof(ListEntitiesQueryHandler<,>).Assembly,
        typeof(GenericQueryHandler<,>).Assembly,
        typeof(UpdateEntityCommand<,>).Assembly,
        typeof(DeleteEntityCommand<>).Assembly,
        typeof(GetEntityByIdQueryHandler<,>).Assembly,
        typeof(GetAllDataBrokersQueryHandler).Assembly,
        typeof(GetDropRequestSummaryQueryHandler).Assembly
        //typeof(UpdateEntityCommandTrackingHandler<,>).Assembly
    );
});

builder.Services.AddTransient(
    typeof(IRequestHandler<UpdateEntityCommandTracking<DropRequest, DropRequestUpdateDto>, Unit>),
    typeof(UpdateEntityCommandTrackingHandler<DropRequest, DropRequestUpdateDto>)
);

builder.Services.Configure<ZendeskOptions>(builder.Configuration.GetSection("Zendesk"));


builder.Services.AddTransient<IZendeskService, ZendeskService>();

// 🔁 AutoMapper
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

// 🔐 Recaptcha Settings
builder.Services.Configure<RecaptchaSettings>(builder.Configuration.GetSection("Recaptcha"));

// AzureServiceBus
builder.Services.Configure<AzureServiceBusOptions>(builder.Configuration.GetSection("AzureServiceBus"));
builder.Services.AddSingleton<IMessageBusService, AzureServiceBusService>();

// ADLS
builder.Services.Configure<AzureBlobStorageOptions>(builder.Configuration.GetSection("AzureDataLakeStorage"));
builder.Services.AddSingleton<ILogMessageHandler, AzureBlobLogHandler>();
builder.Services.AddHostedService<ServiceBusLogSubscriber>();

//builder.Services.Configure<CPPA.Infrastructure.AzureDataLakeStorage.DataPushOptions>(builder.Configuration.GetSection("DataPushOptions"));
//builder.Services.AddSingleton<IPushStorageService, CPPA.Infrastructure.AzureDataLakeStorage.PushBlobStorageService>();

// 🔄 Redis Caching


// ARJUN - Temporarily removing environment check

//if (!builder.Environment.IsDevelopment())
//{

//}
//else
//{
//    builder.Services.AddDistributedMemoryCache();
//}



builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration["RedisCacheConnectionString"];
    options.InstanceName = "Consumer.API";
});


builder.Services.AddApplicationInsightsTelemetry(options =>
{
    options.ConnectionString = builder.Configuration["APPLICATIONINSIGHTS"];
});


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
