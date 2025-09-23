//using CPPA.Domain.Entities.Consumer;
//using CPPA.Domain.Entities.Consumers;
//using CPPA.Domain.Entities.CpaaAdmin;
//using CPPA.SharedKernel.DTOs.Consumers;
//using CPPA.SharedKernel.Interfaces;
//using MediatR;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Logging;

//namespace CPPA.Application.Common.CQRS.Consumer
//{
//    public class GetDataBrokerDeletionStatusCountQueryHandler : IRequestHandler<GetDataBrokerDeletionStatusCountQuery, DataBrokerDeletionStatusCountDto>
//    {
//        private readonly IGenericRepository<ConsumerDeviceDeletionStatus> _consumerDeviceDeletionStatusRepository;
//        private readonly IGenericRepository<ConsumerEmailDeletionStatus> _consumerEmailDeletionStatusRepository;
//        private readonly IGenericRepository<ConsumerNamesDeletionStatus> _consumerNamesDeletionStatusRepository;
//        private readonly IGenericRepository<ConsumerPhonesDeletionStatus> _consumerPhonesDeletionStatusRepository;
//        private readonly IGenericRepository<DeletionStatus> _deletionStatusRepository;
//        private readonly IGenericRepository<DropRequestExcludedDataBroker> _dropRequestExcludedDataBrokerRepository;
//        private readonly ILogger<GetDataBrokerDeletionStatusCountQueryHandler> _logger;

//        public GetDataBrokerDeletionStatusCountQueryHandler(
//            IGenericRepository<ConsumerDeviceDeletionStatus> consumerDeviceDeletionStatusRepository,
//            IGenericRepository<ConsumerEmailDeletionStatus> consumerEmailDeletionStatusRepository,
//            IGenericRepository<ConsumerNamesDeletionStatus> consumerNamesDeletionStatusRepository,
//            IGenericRepository<ConsumerPhonesDeletionStatus> consumerPhonesDeletionStatusRepository,
//            IGenericRepository<DeletionStatus> deletionStatusRepository,
//            IGenericRepository<DropRequestExcludedDataBroker> dropRequestExcludedDataBrokerRepository,
//            ILogger<GetDataBrokerDeletionStatusCountQueryHandler> logger)
//        {
//            _consumerEmailDeletionStatusRepository = consumerEmailDeletionStatusRepository;
//            _consumerDeviceDeletionStatusRepository = consumerDeviceDeletionStatusRepository;
//            _consumerNamesDeletionStatusRepository = consumerNamesDeletionStatusRepository;
//            _consumerPhonesDeletionStatusRepository = consumerPhonesDeletionStatusRepository;
//            _deletionStatusRepository = deletionStatusRepository;
//            _dropRequestExcludedDataBrokerRepository = dropRequestExcludedDataBrokerRepository;
//            _logger = logger;
//        }

//        public async Task<DataBrokerDeletionStatusCountDto> Handle(GetDataBrokerDeletionStatusCountQuery request, CancellationToken cancellationToken)
//        {
//            try
//            {
//                var deviceQuery = await _consumerDeviceDeletionStatusRepository.GetQueryable();
//                var emailQuery = await _consumerEmailDeletionStatusRepository.GetQueryable();
//                var namesQuery = await _consumerNamesDeletionStatusRepository.GetQueryable();
//                var phonesQuery = await _consumerPhonesDeletionStatusRepository.GetQueryable();
//                var statusQuery = await _deletionStatusRepository.GetQueryable();
//                var excludedDataBrokerQuery = await _dropRequestExcludedDataBrokerRepository.GetQueryable();

//                var deviceDeletionStatusPairs = await deviceQuery
//                    .Where(x => x.RequestId == request.RequestId)
//                    .Include(x => x.DataBroker)
//                    .Include(x => x.DeletionStatus)
//                    .Select(x => new { x.DeletionStatusId, x.DataBrokerId, x.DataBroker.OrganizationName, x.DeletionStatus.StatusDescription, x.UpdatedAt, x.CreatedAt })
//                    .ToListAsync(cancellationToken);

//                var emailDeletionStatusPairs = await emailQuery
//                    .Where(x => x.RequestId == request.RequestId)
//                    .Include(x => x.DataBroker)
//                    .Include(x => x.DeletionStatus)
//                    .Select(x => new { x.DeletionStatusId, x.DataBrokerId, x.DataBroker.OrganizationName, x.DeletionStatus.StatusDescription, x.UpdatedAt, x.CreatedAt })
//                    .ToListAsync(cancellationToken);

//                var namesDeletionStatusPairs = await namesQuery
//                    .Where(x => x.RequestId == request.RequestId)
//                    .Include(x => x.DataBroker)
//                    .Include(x => x.DeletionStatus)
//                    .Select(x => new { x.DeletionStatusId, x.DataBrokerId, x.DataBroker.OrganizationName, x.DeletionStatus.StatusDescription, x.UpdatedAt, x.CreatedAt })
//                    .ToListAsync(cancellationToken);

//                var phonesDeletionStatusPairs = await phonesQuery
//                    .Where(x => x.RequestId == request.RequestId)
//                    .Include(x => x.DataBroker)
//                    .Include(x => x.DeletionStatus)
//                    .Select(x => new { x.DeletionStatusId, x.DataBrokerId, x.DataBroker.OrganizationName, x.DeletionStatus.StatusDescription, x.UpdatedAt, x.CreatedAt })
//                    .ToListAsync(cancellationToken);

//                // Get excluded data brokers
//                var excludedDataBrokers = await excludedDataBrokerQuery
//                    .Where(x => x.DropRequestId == request.RequestId)
//                    .Include(x => x.DataBroker)
//                    .Select(x => new { x.DataBrokerId, x.DataBroker.OrganizationName, x.UpdatedAt, x.CreatedAt })
//                    .ToListAsync(cancellationToken);

//                // Get the exempted status description
//                var exemptedStatusDescription = await statusQuery
//                    .Where(s => s.Id == DeletionStatusIds.Exempted)
//                    .Select(s => s.StatusDescription)
//                    .FirstOrDefaultAsync(cancellationToken);

//                var allPairs = deviceDeletionStatusPairs
//                    .Concat(emailDeletionStatusPairs)
//                    .Concat(namesDeletionStatusPairs)
//                    .Concat(phonesDeletionStatusPairs);

//                var statusesByBroker = allPairs
//                    .GroupBy(p => p.DataBrokerId)
//                    .ToDictionary(
//                        g => g.Key,
//                        g => g.Select(p => new { p.DeletionStatusId, p.OrganizationName, p.StatusDescription, p.UpdatedAt, p.CreatedAt }).ToList()
//                    );

//                // priority map

//                const int DELETED = 1;
//                const int OPTED_OUT = 2;
//                const int NOT_FOUND = 3;
//                const int PENDING = 4;

//                int? MapToPriority(Guid id)
//                {

//                    if (id == DeletionStatusIds.DeletionCompleted) return DELETED;
//                    if (id == DeletionStatusIds.OptedOut) return OPTED_OUT;
//                    if (id == DeletionStatusIds.NotFound) return NOT_FOUND;
//                    if (id == DeletionStatusIds.ReadyForDeletion) return PENDING;    // pending if status is ReadyForDeletion
//                    return null;
//                }


//                int deletedCount = 0;
//                int optedOutCount = 0;
//                int notFoundCount = 0;
//                int pendingCount = 0;
//                var details = new List<DataBrokerDeletionStatusDetails>();

//                foreach (var eachDataBroker in statusesByBroker)
//                {
//                    var dataBrokerId = eachDataBroker.Key;
//                    var dataBrokerStatusList = eachDataBroker.Value;

//                    var status = dataBrokerStatusList
//                        .Select(s => MapToPriority(s.DeletionStatusId))
//                        .Where(p => p.HasValue)
//                        .Select(p => p.Value)
//                        .Min();

//                    // Get the status details for this data broker
//                    var statusDetails = dataBrokerStatusList
//                        .Where(s => MapToPriority(s.DeletionStatusId) == status)
//                        .FirstOrDefault();

//                    if (statusDetails != null)
//                    {
//                        details.Add(new DataBrokerDeletionStatusDetails
//                        {
//                            DatabrokerName = statusDetails.OrganizationName,
//                            DeletionStatus = statusDetails.StatusDescription,
//                            DateUpdated = statusDetails.UpdatedAt ?? statusDetails.CreatedAt
//                        });
//                    }

//                    switch (status)
//                    {

//                        case DELETED: deletedCount++; break;
//                        case OPTED_OUT: optedOutCount++; break;
//                        case NOT_FOUND: notFoundCount++; break;
//                        case PENDING: pendingCount++; break;
//                    }
//                }


//                foreach (var excludedBroker in excludedDataBrokers)
//                {
//                    details.Add(new DataBrokerDeletionStatusDetails
//                    {
//                        DatabrokerName = excludedBroker.OrganizationName,
//                        DeletionStatus = exemptedStatusDescription,
//                        DateUpdated = excludedBroker.UpdatedAt ?? excludedBroker.CreatedAt
//                    });
//                }

//                return new DataBrokerDeletionStatusCountDto
//                {
//                    RequestId = request.RequestId,
//                    TotalDataBrokers = statusesByBroker.Count,
//                    Deleted = deletedCount,
//                    OptedOut = optedOutCount,
//                    NotFound = notFoundCount,
//                    Pending = pendingCount,
//                    details = details
//                };

//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "GetDeletionStatusBrokerCounts failed: {Message}", ex.Message);
//                throw;
//            }
//        }
//    }
//}


using CPPA.Domain.Entities.Consumer;
using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.SharedKernel.DTOs.Consumers;
using CPPA.SharedKernel.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CPPA.Application.Common.CQRS.Consumer
{
    public class GetDataBrokerDeletionStatusCountQueryHandler : IRequestHandler<GetDataBrokerDeletionStatusCountQuery, DataBrokerDeletionStatusCountDto>
    {
        private readonly IGenericRepository<BrokerWorkItem> _workItemsRepository;
        private readonly IGenericRepository<DeletionStatus> _deletionStatusRepository;
        private readonly IGenericRepository<DropRequestExcludedDataBroker> _dropRequestExcludedDataBrokerRepository;
        
        private readonly ILogger<GetDataBrokerDeletionStatusCountQueryHandler> _logger;

        public GetDataBrokerDeletionStatusCountQueryHandler(
            IGenericRepository<BrokerWorkItem> workItemsRepository,
            IGenericRepository<DeletionStatus> deletionStatusRepository,
            IGenericRepository<DropRequestExcludedDataBroker> dropRequestExcludedDataBrokerRepository,
            
            ILogger<GetDataBrokerDeletionStatusCountQueryHandler> logger)
        {
            _workItemsRepository = workItemsRepository;
            _deletionStatusRepository = deletionStatusRepository;
            _dropRequestExcludedDataBrokerRepository = dropRequestExcludedDataBrokerRepository;
           
            _logger = logger;
        }

        public async Task<DataBrokerDeletionStatusCountDto> Handle(GetDataBrokerDeletionStatusCountQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var workItemsQuery = await _workItemsRepository.GetQueryable();
                var statusQuery = await _deletionStatusRepository.GetQueryable();
                var excludedDataBrokerQuery = await _dropRequestExcludedDataBrokerRepository.GetQueryable();
                

                var workItemRows = await workItemsQuery
                    .Where(w => w.RequestId == request.RequestId)
                    .Include(w => w.DataBroker)
                    .Select(w => new
                    {
                        w.DataBroker.Id,
                        w.Status, // tinyint 1..4
                        w.DataBroker.OrganizationName,
                        w.CreatedAtUtc,
                        
                    })
                    .ToListAsync(cancellationToken);

                // Get excluded data brokers
                var excludedDataBrokers = await excludedDataBrokerQuery
                    .Where(x => x.DropRequestId == request.RequestId)
                    .Include(x => x.DataBroker)
                    .Select(x => new { x.DataBrokerId, x.DataBroker.OrganizationName, x.UpdatedAt, x.CreatedAt })
                    .ToListAsync(cancellationToken);

                //// Get the exempted status description
                var exemptedStatusDescription = await statusQuery
                    .Where(s => s.Id == DeletionStatusIds.Exempted)
                    .Select(s => s.StatusDescription)
                    .FirstOrDefaultAsync(cancellationToken);





                // priority map

                const int DELETED = 1;
                const int OPTED_OUT = 2;
                const int NOT_FOUND = 3;
                const int PENDING = 4;

                var perBroker = workItemRows
                    .GroupBy(r => new { r.Id, r.OrganizationName })
                    .Select(g =>
                    {
                        var priorityStatus = g.OrderBy(x => x.Status).First(); // lower = higher priority
                        return new
                        {
                            g.Key.Id,
                            g.Key.OrganizationName,
                            priorityStatus.Status,
                            priorityStatus.CreatedAtUtc
                            
                        };
                    })
                    .ToList();


                int deletedCount = 0;
                int optedOutCount = 0;
                int notFoundCount = 0;
                int pendingCount = 0;
                var details = new List<DataBrokerDeletionStatusDetails>();


                foreach (var b in perBroker)
                {
                    switch (b.Status)
                    {
                        case DELETED: deletedCount++; break;
                        case OPTED_OUT: optedOutCount++; break;
                        case NOT_FOUND: notFoundCount++; break;
                        case PENDING: pendingCount++; break;
                    }

                    var statusText = b.Status switch
                    {
                        DELETED => "Deleted",
                        OPTED_OUT => "Opted Out",
                        NOT_FOUND => "Not Found",
                        PENDING => "Pending",
                        
                    };

                    details.Add(new DataBrokerDeletionStatusDetails
                    {
                        DatabrokerName = b.OrganizationName,
                        DeletionStatus = statusText,
                        DateUpdated = b.CreatedAtUtc
                    });
                }




                foreach (var excludedBroker in excludedDataBrokers)
                {
                    details.Add(new DataBrokerDeletionStatusDetails
                    {
                        DatabrokerName = excludedBroker.OrganizationName,
                        DeletionStatus = exemptedStatusDescription,
                        DateUpdated = excludedBroker.UpdatedAt ?? excludedBroker.CreatedAt
                    });
                }

                return new DataBrokerDeletionStatusCountDto
                {
                    RequestId = request.RequestId,
                    TotalDataBrokers = perBroker.Count,
                    Deleted = deletedCount,
                    OptedOut = optedOutCount,
                    NotFound = notFoundCount,
                    Pending = pendingCount,
                    details = details
                };

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetDeletionStatusBrokerCounts failed: {Message}", ex.Message);
                throw;
            }
        }
    }
}