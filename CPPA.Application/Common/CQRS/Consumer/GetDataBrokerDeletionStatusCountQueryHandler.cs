using CPPA.Domain.Entities.Consumer;
using CPPA.Domain.Entities.Consumers;
using CPPA.SharedKernel.DTOs.Consumers;
using CPPA.SharedKernel.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CPPA.Application.Common.CQRS.Consumer
{
    public class GetDataBrokerDeletionStatusCountQueryHandler : IRequestHandler<GetDataBrokerDeletionStatusCountQuery, List<DataBrokerDeletionStatusCountDto>>
    {
        private readonly IGenericRepository<ConsumerDeviceDeletionStatus> _consumerDeviceDeletionStatusRepository;
        private readonly IGenericRepository<ConsumerEmailDeletionStatus> _consumerEmailDeletionStatusRepository;
        private readonly IGenericRepository<ConsumerNamesDeletionStatus> _consumerNamesDeletionStatusRepository;
        private readonly IGenericRepository<ConsumerPhonesDeletionStatus> _consumerPhonesDeletionStatusRepository;
        private readonly IGenericRepository<DeletionStatus> _deletionStatusRepository;
        private readonly ILogger<GetDataBrokerDeletionStatusCountQueryHandler> _logger;
        public GetDataBrokerDeletionStatusCountQueryHandler(
            IGenericRepository<ConsumerDeviceDeletionStatus> consumerDeviceDeletionStatusRepository,
            IGenericRepository<ConsumerEmailDeletionStatus> consumerEmailDeletionStatusRepository,
            IGenericRepository<ConsumerNamesDeletionStatus> consumerNamesDeletionStatusRepository,
            IGenericRepository<ConsumerPhonesDeletionStatus> consumerPhonesDeletionStatusRepository,
            IGenericRepository<DeletionStatus> deletionStatusRepository,
            ILogger<GetDataBrokerDeletionStatusCountQueryHandler> logger) 
        { 
            _consumerEmailDeletionStatusRepository = consumerEmailDeletionStatusRepository;
            _consumerDeviceDeletionStatusRepository = consumerDeviceDeletionStatusRepository;
            _consumerNamesDeletionStatusRepository = consumerNamesDeletionStatusRepository;
            _consumerPhonesDeletionStatusRepository = consumerPhonesDeletionStatusRepository;
            _deletionStatusRepository = deletionStatusRepository;
            _logger = logger;
        }

        public async Task<List<DataBrokerDeletionStatusCountDto>> Handle(GetDataBrokerDeletionStatusCountQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var deviceQuery = await _consumerDeviceDeletionStatusRepository.GetQueryable();
                var emailQuery = await _consumerEmailDeletionStatusRepository.GetQueryable();
                var namesQuery = await _consumerNamesDeletionStatusRepository.GetQueryable();
                var phonesQuery = await _consumerPhonesDeletionStatusRepository.GetQueryable();
                var statusQuery = await _deletionStatusRepository.GetQueryable();

                var deviceDeletionStatusPairs = await deviceQuery
                    .Where(x => x.RequestId == request.RequestId)
                    .Select(x => new { x.DeletionStatusId, x.DataBrokerId })
                    .Distinct()
                    .ToListAsync(cancellationToken);

                var emailDeletionStatusPairs = await emailQuery
                    .Where(x => x.RequestId == request.RequestId)
                    .Select(x => new { x.DeletionStatusId, x.DataBrokerId })
                    .Distinct()
                    .ToListAsync(cancellationToken);

                var namesDeletionStatusPairs = await namesQuery
                    .Where(x => x.RequestId == request.RequestId)
                    .Select(x => new { x.DeletionStatusId, x.DataBrokerId })
                    .Distinct()
                    .ToListAsync(cancellationToken);

                var phonesDeletionStatusPairs = await phonesQuery
                    .Where(x => x.RequestId == request.RequestId)
                    .Select(x => new { x.DeletionStatusId, x.DataBrokerId })
                    .Distinct()
                    .ToListAsync(cancellationToken);

                var statusToBrokers = new Dictionary<Guid, HashSet<Guid>>();
                void AddPairs(IEnumerable<dynamic> pairs)
                {
                    foreach (var p in pairs)
                    {
                        var statusId = (Guid)p.DeletionStatusId;
                        var brokerId = (Guid)p.DataBrokerId;

                        if (!statusToBrokers.TryGetValue(statusId, out var set))
                        {
                            set = new HashSet<Guid>();
                            statusToBrokers[statusId] = set;
                        }
                        set.Add(brokerId);
                    }
                }

                AddPairs(deviceDeletionStatusPairs);
                AddPairs(emailDeletionStatusPairs);
                AddPairs(namesDeletionStatusPairs);
                AddPairs(phonesDeletionStatusPairs);

                var result = statusToBrokers
                    .Select(kvp => new DataBrokerDeletionStatusCountDto
                    {
                        StatusId = kvp.Key,
                        Count = kvp.Value.Count
                    })
                    .ToList();

                return result;
            }
            catch (Exception ex) {
                _logger.LogError(ex, "GetDeletionStatusBrokerCounts failed: {Message}", ex.Message);
                throw;
            }
        }
    }
}
