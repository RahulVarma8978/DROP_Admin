using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using CPPA.DROP.Admin.Azure.Functions.Context;
using Microsoft.Extensions.Configuration;
using CPPA.DROP.Admin.Azure.Functions.Services;
using CPPA.DROP.Admin.Azure.Functions.Services.Interface;

var host = new HostBuilder()
    .ConfigureFunctionsWebApplication()
    .ConfigureAppConfiguration((hostingContext, config) =>
    {
        var env = hostingContext.HostingEnvironment;

        config.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);

        // 👇 Add user secrets in development
        if (env.IsDevelopment())
        {
            config.AddUserSecrets<Program>();
        }

    })
    .ConfigureServices((context, services) =>
    {
        // ✅ Now reads from user secrets or appsettings.json
        var connStr = context.Configuration.GetConnectionString("DefaultConnection");
        var config = context.Configuration;

        services.AddTransient<INotificationService, AzureNotificationService>();
        services.AddScoped<IScheduleNotificationService, ScheduleNotificationService>();
        services.AddSingleton<IConfiguration>(config);
        services.AddDbContext<DropDbContext>(options =>
            options.UseSqlServer(connStr));

        services.AddApplicationInsightsTelemetryWorkerService();
        services.ConfigureFunctionsApplicationInsights();
    })
    .Build();

host.Run();
