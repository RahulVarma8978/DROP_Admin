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
                
                var workItemRows = await workItemsQuery
                    .Where(w => w.RequestId == request.RequestId)
                    .Include(w => w.DataBroker)
                    .Select(w => new
                    {
                        w.DataBroker.Id,
                        w.Status, // tinyint 1..4
                        w.DataBroker.BusinessName,
                        w.CreatedAtUtc,
                        
                    })
                    .ToListAsync(cancellationToken);

                // priority map

                const int PENDING = 1;
                const int EXEMPTED = 2;
                const int DELETED = 3;
                const int OPTED_OUT = 4;
                const int NOT_FOUND = 5;
                

                var perBroker = workItemRows
                    .GroupBy(r => new { r.Id, r.BusinessName })
                    .Select(g =>
                    {
                        var priorityStatus = g.OrderBy(x => x.Status).First(); // lower = higher priority
                        return new
                        {
                            g.Key.Id,
                            g.Key.BusinessName,
                            priorityStatus.Status,
                            priorityStatus.CreatedAtUtc
                            
                        };
                    })
                    .ToList();


                int deletedCount = 0;
                int optedOutCount = 0;
                int notFoundCount = 0;
                int pendingCount = 0;
                int exemptedCount = 0;
                var details = new List<DataBrokerDeletionStatusDetails>();
                var statusText = string.Empty;

                foreach (var b in perBroker)
                {
                    switch (b.Status)
                    {
                        case PENDING: pendingCount++; break;
                        case EXEMPTED: exemptedCount++; break;
                        case DELETED: deletedCount++; break;
                        case OPTED_OUT: optedOutCount++; break;
                        case NOT_FOUND: notFoundCount++; break;
                        
                    }

                     statusText = b.Status switch
                    {
                        PENDING => "Pending",
                        EXEMPTED => "Exempted",
                        DELETED => "Deleted",
                        OPTED_OUT => "Opted Out",
                        NOT_FOUND => "Not Found" 
                    };

                    details.Add(new DataBrokerDeletionStatusDetails
                    {
                        DatabrokerName = b.BusinessName,
                        DeletionStatus = statusText,
                        DateUpdated = b.CreatedAtUtc
                    });
                }

                DataBrokerDeletionStatusCountDto returnObj = new DataBrokerDeletionStatusCountDto
                {
                    RequestId = request.RequestId,
                    TotalDataBrokers = perBroker.Count,
                    Pending = pendingCount,
                    Exempted = exemptedCount,
                    Deleted = deletedCount,
                    OptedOut = optedOutCount,
                    NotFound = notFoundCount,
                    DropStatus= statusText,
                    details = details
                };
                return returnObj;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetDeletionStatusBrokerCounts failed: {Message}", ex.Message);
                throw;
            }
        }
    }
}