using CPPA.Domain.Entities.Consumer;
using CPPA.Persistence.Contexts;
using CPPA.SharedKernel.DTOs.Consumers;
using MediatR;

namespace CPPA.Application.Common.CQRS.Consumer
{
    public class SaveSubscriptionEmailCommandHandler : IRequestHandler<SaveSubscriptionEmailCommand, int>
    {
        private readonly CPPADbContext _context;

        public SaveSubscriptionEmailCommandHandler(CPPADbContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(SaveSubscriptionEmailCommand request, CancellationToken cancellationToken)
        {
            var subscriptionEmail = new Subscriptionemail
            {
                EmailAddress = request.SubscriptionEmail.EmailAddress,
                Active = request.SubscriptionEmail.Active
            };

            // Add the entity directly to DbContext (no duplicate checks as requested)
            _context.Set<Subscriptionemail>().Add(subscriptionEmail);
            await _context.SaveChangesAsync(cancellationToken);

            // Return the generated ID (auto-increment int)
            return subscriptionEmail.Id;
        }
    }
}