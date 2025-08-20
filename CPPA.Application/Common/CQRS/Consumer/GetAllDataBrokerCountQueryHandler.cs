using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.SharedKernel.DTOs.Consumers;
using CPPA.SharedKernel.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CPPA.Application.Common.CQRS.Consumer
{
    public class GetAllDataBrokerCountQueryHandler: IRequestHandler<GetAllDataBrokerCountQuery, DataBrokerTotalCountDto>
    {
        private readonly IGenericRepository<CPPA.Domain.Entities.CpaaAdmin.DataBroker> _dataBrokerRepository;
        private readonly IGenericRepository<DropRequestExcludedDataBroker> _excludedRepository;
        private readonly ILogger<GetAllDataBrokerCountQueryHandler> _logger;

        public GetAllDataBrokerCountQueryHandler(
            IGenericRepository<CPPA.Domain.Entities.CpaaAdmin.DataBroker> dataBrokerRepository,
            IGenericRepository<DropRequestExcludedDataBroker> excludedRepository,
            ILogger<GetAllDataBrokerCountQueryHandler> logger)
        {
            _dataBrokerRepository = dataBrokerRepository;
            _excludedRepository = excludedRepository;
            _logger = logger;
        }

        public async Task<DataBrokerTotalCountDto> Handle(
            GetAllDataBrokerCountQuery request,
            CancellationToken cancellationToken)
        {
            try
            {
                var excludedStatusIds = new Guid[]
                {
                    DataBrokerStatusIds.Inactive,
                    DataBrokerStatusIds.PendingApproval,
                    DataBrokerStatusIds.Suspended
                };

                var dataBrokersQuery = (await _dataBrokerRepository.GetQueryable()).AsNoTracking();
                var excludedDataBrokersQuery = (await _excludedRepository.GetQueryable()).AsNoTracking();

                var eligibleBrokerIds = dataBrokersQuery
                    .Where(db => !excludedStatusIds.Contains(db.StatusCodeId))
                    .Select(db => db.Id);

                var totalEligible = await eligibleBrokerIds.CountAsync(cancellationToken);

                var excludedCount = await excludedDataBrokersQuery
                    .Where(x => x.DropRequestId == request.RequestId)
                    .Select(x => x.DataBrokerId)
                    .Distinct()
                    .CountAsync(cancellationToken);

                return new DataBrokerTotalCountDto
                {
                    TotalDataBrokers = totalEligible,
                    ExcludedDataBrokers = excludedCount
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetDataBrokerCountsForRequestQuery failed: {Message}", ex.Message);
                throw;
            }
        }
    }
}
