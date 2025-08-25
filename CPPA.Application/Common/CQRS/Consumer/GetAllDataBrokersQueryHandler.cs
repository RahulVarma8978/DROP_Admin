using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CPPA.SharedKernel.DTOs.Consumers;
using CPPA.SharedKernel.Interfaces;
using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.Domain.Entities.Consumer;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CPPA.Application.Common.CQRS.Consumer
{
    public class GetAllDataBrokersQueryHandler : IRequestHandler<GetAllDataBrokersQuery, List<GetAllDataBrokersDto>>
    {
        private readonly IGenericRepository<CPPA.Domain.Entities.CpaaAdmin.DataBroker> _dataBrokerRepository;
        private readonly IGenericRepository<DropRequestStatus> _dropRequestStatusRepository;
        private readonly IGenericRepository<Status> _statusRepository;
        private readonly IGenericRepository<DropRequestExcludedDataBroker> _dropRequestExcludedDataBrokerRepository;
        private readonly ILogger<GetAllDataBrokersQueryHandler> _logger;

        public GetAllDataBrokersQueryHandler(
            IGenericRepository<CPPA.Domain.Entities.CpaaAdmin.DataBroker> dataBrokerRepository,
            IGenericRepository<DropRequestStatus> dropRequestStatusRepository,
            IGenericRepository<Status> statusRepository,
            IGenericRepository<DropRequestExcludedDataBroker> dropRequestExcludedDataBrokerRepository,
            ILogger<GetAllDataBrokersQueryHandler> logger)
        {
            _dataBrokerRepository = dataBrokerRepository;
            _dropRequestStatusRepository = dropRequestStatusRepository;
            _statusRepository = statusRepository;
            _dropRequestExcludedDataBrokerRepository = dropRequestExcludedDataBrokerRepository;
            _logger = logger;
        }

        public async Task<List<GetAllDataBrokersDto>> Handle(GetAllDataBrokersQuery request, CancellationToken cancellationToken)
        {
            try
            {
                // First get the status IDs we want to exclude
                var excludedStatusIds = new List<Guid>
                {
                    DataBrokerStatusIds.Inactive,
                    DataBrokerStatusIds.Suspended,
                    DataBrokerStatusIds.PendingApproval
                };
                List<GetAllDataBrokersDto> formattedList;

                // Get all data brokers with their related data, excluding the unwanted statuses
                var dataBrokerQuery = await _dataBrokerRepository.GetQueryable();
                var dropRequestStatusQuery = await _dropRequestStatusRepository.GetQueryable();
                var statusQuery = await _statusRepository.GetQueryable();
                var dropRequestExcludedQuery = await _dropRequestExcludedDataBrokerRepository.GetQueryable();

                var databrokersList = await dataBrokerQuery
                    .Select(db => new
                    {
                        DatabrokerId = db.Id,
                        DatabrokerName = db.OrganizationName,
                        PrimaryWebsite = db.PrimaryWebSite,
                        DropRequestStatus = dropRequestStatusQuery
                            .Where(drs => drs.DataBrokerId == db.Id)
                            .OrderByDescending(drs => drs.UpdatedAt)
                            .FirstOrDefault(),
                        StatusCodeDescription = statusQuery
                            .Where(s => s.Id == dropRequestStatusQuery
                                .Where(drs => drs.DataBrokerId == db.Id)
                                .OrderByDescending(drs => drs.UpdatedAt)
                                .Select(drs => drs.DropRequestStatusId)
                                .FirstOrDefault())
                            .Select(s => s.StatusDescription)
                            .FirstOrDefault(),
                        StatusId = dropRequestStatusQuery
                            .Where(drs => drs.DataBrokerId == db.Id)
                            .OrderByDescending(drs => drs.UpdatedAt)
                            .Select(drs => drs.DropRequestStatusId)
                            .FirstOrDefault(),
                        DropRequestExcludedDataBroker = dropRequestExcludedQuery
                            .Where(d => d.DataBrokerId == db.Id)
                            .OrderByDescending(d => d.UpdatedAt)
                            .FirstOrDefault()
                    })
                    // Filter out unwanted statuses
                    .Where(db => !excludedStatusIds.Contains(db.StatusId))
                    .ToListAsync(cancellationToken);

                // Rest of your existing code...
                if (request.RequestId != Guid.Empty)
                {
                    var excludedPairs = await dropRequestExcludedQuery
                        .Where(dred => dred.DropRequestId == request.RequestId)
                        .Select(dred => new { DropRequestId = dred.DropRequestId, DataBrokerId = dred.DataBrokerId })
                        .ToListAsync(cancellationToken);

                    formattedList = databrokersList.Select(db => new GetAllDataBrokersDto
                    {
                        DatabrokerId = db.DatabrokerId,
                        DatabrokerName = db.DatabrokerName,
                        PrimaryWebsite = db.PrimaryWebsite,
                        RequestId = db.DropRequestStatus?.DropRequestId,
                        StatusCodeId = db.DropRequestStatus?.DropRequestStatusId,
                        Status = db.StatusCodeDescription ?? "N/A",
                        UpdatedAt = db.DropRequestStatus?.UpdatedAt,
                        IsSelected = !excludedPairs.Any(ep =>
                            ep.DropRequestId == db.DropRequestExcludedDataBroker?.DropRequestId &&
                            ep.DataBrokerId == db.DatabrokerId)
                    }).ToList();
                }
                else
                {
                    formattedList = databrokersList.Select(db => new GetAllDataBrokersDto
                    {
                        DatabrokerId = db.DatabrokerId,
                        DatabrokerName = db.DatabrokerName,
                        PrimaryWebsite = db.PrimaryWebsite,
                        RequestId = db.DropRequestStatus?.DropRequestId,
                        StatusCodeId = db.DropRequestStatus?.DropRequestStatusId,
                        Status = db.StatusCodeDescription ?? "N/A",
                        UpdatedAt = db.DropRequestStatus?.UpdatedAt,
                        IsSelected = true
                    }).ToList();
                }

                return formattedList;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetAllDataBrokers failed: {Message}", ex.Message);
                throw;
            }
        }
    }
}