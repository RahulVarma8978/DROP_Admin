using CPPA.Persistence.Contexts;
using CPPA.SharedKernel.Interfaces;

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

        public async Task ExecuteInTransactionAsync(Func<Task> action, CancellationToken cancellationToken = default)
        {
            using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                await action(); // perform staged inserts/updates
                await _context.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }
    }
}
