using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.SharedKernel.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CPPA.Application.Common.CQRS.DataDownload
{
    public class ValidateApiKeyQueryHandler : IRequestHandler<ValidateApiKeyQuery, Guid?>
    {
        private readonly IGenericRepository<DataBrokerKey> _apiKeyRepository;

        public ValidateApiKeyQueryHandler(IGenericRepository<DataBrokerKey> apiKeyRepository)
        {
            _apiKeyRepository = apiKeyRepository;
        }

        public async Task<Guid?> Handle(ValidateApiKeyQuery request, CancellationToken cancellationToken)
        {
            var query = await _apiKeyRepository.GetQueryable();
            query = query.Include(e => e.DataBrokerKeyPreferences)
                        .Include(e => e.DataBroker).AsNoTracking();

            var todaysDate = DateTime.Now.Date;
            var dataBrokerKey = query.Where(b => b.BrokerKey == request.ApiKey
                && b.StartDate <= todaysDate && b.EndDate >= todaysDate //TODO: update the dates as per grace period requirements
                && (b.DataBroker.StatusCodeId == DataBrokerStatusIds.Approved || b.DataBroker.StatusCodeId == DataBrokerStatusIds.Active) //TODO: update the allowed statuses based on the requirements
                ).FirstOrDefault();

            return dataBrokerKey?.DataBrokerId;
        }
    }
}
