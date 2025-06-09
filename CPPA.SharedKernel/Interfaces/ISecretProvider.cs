using System.Threading.Tasks;

namespace CPPA.SharedKernel.Interfaces
{
    public interface ISecretProvider
    {
        Task<string?> GetSecretAsync(string secretName);
    }
}
