using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using CPPA.SharedKernel.Interfaces;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;

namespace CPPA.Infrastructure.Secrets
{
    public class AzureKeyVaultProvider : ISecretProvider
    {
        private readonly SecretClient _secretClient;

        public AzureKeyVaultProvider(IConfiguration configuration)
        {
            var keyVaultUri = configuration["AzureKeyVaultUri"];
            if (string.IsNullOrEmpty(keyVaultUri))
                throw new InvalidOperationException("AzureKeyVaultUri configuration is missing.");

            _secretClient = new SecretClient(new Uri(keyVaultUri), new DefaultAzureCredential());
        }

        public async Task<string?> GetSecretAsync(string secretName)
        {
            try
            {
                var secret = await _secretClient.GetSecretAsync(secretName);
                return secret.Value.Value;
            }
            catch
            {
                // You could log here or throw custom exceptions
                return null;
            }
        }
    }
}
