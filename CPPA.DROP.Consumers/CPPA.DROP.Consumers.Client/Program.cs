using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

namespace CPPA.DROP.Consumers.Client
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);

            await builder.Build().RunAsync();
        }
    }
}
