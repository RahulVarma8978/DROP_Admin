using CPPA.DROP.Admin.UI.Components;
using CPPA.DROP.Admin.UI.Services;
using Microsoft.AspNetCore.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddScoped<DropAdminApiCaller>(sp =>
{
    var httpClientFactory = sp.GetRequiredService<IHttpClientFactory>();
    var config = sp.GetRequiredService<IConfiguration>();
    var navigation = sp.GetRequiredService<NavigationManager>();

    return new DropAdminApiCaller(httpClientFactory, config, navigation);
});

// Register typed HTTP client with access token injection
builder.Services.AddHttpClient(); // If you use HttpClient
builder.Services.AddHttpClient("CppaDropAdminApiClient", client =>
{
    //client.BaseAddress = new Uri("https://localhost:5001/");
    client.BaseAddress = new Uri(builder.Configuration["Api:BaseUrl"] ?? "https://localhost:5001/");
});


// Provide default HttpClient using authorized one
builder.Services.AddScoped(sp =>
    sp.GetRequiredService<IHttpClientFactory>().CreateClient("CPPAAPI"));


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
