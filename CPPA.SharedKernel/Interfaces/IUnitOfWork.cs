using System.Threading;
using System.Threading.Tasks;

namespace CPPA.SharedKernel.Interfaces
{
    public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
