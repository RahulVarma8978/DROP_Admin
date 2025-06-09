using CPPA.DROP.Consumer.UI;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;
using Radzen;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

// Root Components
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Configure OIDC Authentication
builder.Services.AddOidcAuthentication(options =>
{
    options.ProviderOptions.Authority = "https://dev.auth.cdt.cargrgr.gorfv";
    options.ProviderOptions.ClientId = "7e39e4f2-bce2-4f87-8503-94cb43027245";
    options.ProviderOptions.ResponseType = "code";
    options.ProviderOptions.RedirectUri = "https://localhost:7235/authentication/login-callback";
    options.ProviderOptions.PostLogoutRedirectUri = "https://localhost:7235/";

    // Scopes
    options.ProviderOptions.DefaultScopes.Clear();
    var scopes = "openid profile:drop drop.reader drop.writer drop.updater drop.deleter offline_access residency:us_ca";
    foreach (var scope in scopes.Split(' ', StringSplitOptions.RemoveEmptyEntries))
    {
        options.ProviderOptions.DefaultScopes.Add(scope);
    }
});

// Register typed HTTP client with access token injection
builder.Services.AddHttpClient("CPPAAPI", client =>
{
    client.BaseAddress = new Uri("https://localhost:5001/");
}).AddHttpMessageHandler<BaseAddressAuthorizationMessageHandler>();

// Provide default HttpClient using authorized one
builder.Services.AddScoped(sp =>
    sp.GetRequiredService<IHttpClientFactory>().CreateClient("CPPAAPI"));

// Register Radzen Services
builder.Services.AddScoped<DialogService>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<TooltipService>();
builder.Services.AddScoped<ContextMenuService>();

await builder.Build().RunAsync();
