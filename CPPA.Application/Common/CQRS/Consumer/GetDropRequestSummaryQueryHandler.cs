using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.SharedKernel.DTOs.Consumers;
using CPPA.SharedKernel.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CPPA.Application.Common.CQRS.Consumer
{
    public class GetDropRequestSummaryQueryHandler : IRequestHandler<GetDropRequestSummaryQuery, DropRequestSummaryDto>
    {
        private readonly IGenericRepository<DropRequest> _dropRequestRepository;
        private readonly IGenericRepository<DropRequestStatus> _dropRequestStatusRepository;

        public GetDropRequestSummaryQueryHandler(
            IGenericRepository<DropRequest> dropRequestRepository,
            IGenericRepository<DropRequestStatus> dropRequestStatusRepository)
        {
            _dropRequestRepository = dropRequestRepository;
            _dropRequestStatusRepository = dropRequestStatusRepository;
        }

        public async Task<DropRequestSummaryDto> Handle(GetDropRequestSummaryQuery request, CancellationToken cancellationToken)
        {
            // Get the DropRequest by ConsumerGuid
            var dropRequestQueryable = await _dropRequestRepository.GetQueryable();
            var dropRequest = await dropRequestQueryable
                .Include(dr => dr.Status)
                .FirstOrDefaultAsync(dr => dr.ConsumerGuid == request.ConsumerGuid, cancellationToken);

            if (dropRequest == null)
            {
                return null;
            }

            // Get the status description from the Status table
            var dropRequestStatus = dropRequest.Status?.StatusDescription ?? "N/A";

            // Determine DropRequestDate (UpdatedAt if available, otherwise CreatedAt)
            DateTime dropRequestDate = dropRequest.UpdatedAt ?? dropRequest.CreatedAt;

            // Get status data with all information in one query
            var dropRequestStatusQueryable = await _dropRequestStatusRepository.GetQueryable();
            var statusData = await dropRequestStatusQueryable
                .Where(drs => drs.DropRequestId == dropRequest.Id)
                .Include(drs => drs.Status)
                .GroupBy(drs => new { drs.DropRequestStatusId, drs.Status.StatusDescription })
                .Select(g => new StatusCountDto
                {
                    StatusId = g.Key.DropRequestStatusId,
                    Status = g.Key.StatusDescription.Replace(" ", ""), // Remove spaces
                    Count = g.Count()
                })
                .ToListAsync(cancellationToken);

            // Get total data brokers
            var dropRequestStatusQueryableForCount = await _dropRequestStatusRepository.GetQueryable();
            var totalDataBrokers = await dropRequestStatusQueryableForCount
                .Where(drs => drs.DropRequestId == dropRequest.Id)
                .CountAsync(cancellationToken);

            // Create status dictionary using normalized status names (no spaces)
            var statusWiseCount = statusData.ToDictionary(
                s => s.Status,
                s => s.Count
            );

            var response = new DropRequestSummaryDto
            {
                ConsumerGuid = request.ConsumerGuid,
                RequestId = dropRequest.Id,
                DropRequestStatus = dropRequestStatus.Replace(" ", ""), // Normalize status name
                DropRequestDate = dropRequestDate.ToString("MM/dd/yyyy"),
                TotalDataBrokers = totalDataBrokers,
                StatusWiseCount = statusWiseCount,
                StatusCounts = statusData
            };

            return response;
        }
    }
}