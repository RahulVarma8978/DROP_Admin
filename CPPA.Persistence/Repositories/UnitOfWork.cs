using CPPA.SharedKernel.Interfaces;
using CPPA.Persistence.Contexts;
using System.Threading;
using System.Threading.Tasks;

namespace CPPA.Persistence.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly CPPADbContext _context;

        public UnitOfWork(CPPADbContext context)
        {
            _context = context;
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
