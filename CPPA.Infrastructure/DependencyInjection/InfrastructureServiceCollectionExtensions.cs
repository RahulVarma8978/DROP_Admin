using CPPA.Infrastructure.AzureCommunicationServices;
using CPPA.Infrastructure.AzureDataLakeStorage;
using CPPA.Infrastructure.Caching;
using CPPA.Infrastructure.Identity;
using CPPA.Infrastructure.MailChimp;
using CPPA.Infrastructure.Messaging;
using CPPA.Infrastructure.Notifications;
using CPPA.Infrastructure.Payments;
using CPPA.Infrastructure.Secrets;
using CPPA.Infrastructure.Zendesk;
using CPPA.SharedKernel.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection; // required

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpContextAccessor();
        services.AddHttpClient();
        services.AddScoped<ICurrentUserService, CurrentUserServiceApi>();
        services.AddSingleton<ICacheService, RedisCacheService>();
        services.AddScoped<IMessageBusService, AzureServiceBusService>();
        services.AddScoped<INotificationService, AzureNotificationService>();
        services.AddHttpClient<IPaymentGateway, ElavonPaymentGateway>();
        services.AddScoped<ISecretProvider, AzureKeyVaultProvider>();
        //services.AddScoped<IFileStorageService, AzureBlobStorageService>();
        services.Configure<DataUploadOptions>(configuration.GetSection("DataUploadOptions"));
        services.AddSingleton<IBlobStorageService, AzureBlobStorageService>();
        services.Configure<DataPushOptions>(configuration.GetSection("DataPushOptions"));
        services.AddSingleton<IPushStorageService, PushBlobStorageService>();
        services.AddSingleton<VerificationSessionService>();
        services.AddScoped<IVerificationService, VerificationService>();
        services.AddScoped<IEmailService, EmailService>();

        // Zendesk Service
        services.Configure<ZendeskOptions>(configuration.GetSection("Zendesk"));
        services.AddScoped<IZendeskService, ZendeskService>();

        // Configuration binding from user-secrets or appsettings
        services.Configure<AzureServiceBusOptions>(configuration.GetSection("AzureServiceBus"));

        // Mailchimp Service
        services.AddHttpClient<IMailchimpService, MailchimpService>();

        return services;
    }
}