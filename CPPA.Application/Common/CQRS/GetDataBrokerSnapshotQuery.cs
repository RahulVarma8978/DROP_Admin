using AutoMapper;
using AutoMapper.QueryableExtensions;
using CPPA.Persistence.Contexts;
using CPPA.SharedKernel.DTOs.DataBrokers;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace CPPA.Application.Common.CQRS
{
    // Query to fetch a single DataBroker by ID
    public class GetDataBrokerSnapshotQuery : IRequest<DataBrokerSnapshotDto>
    {
        public Guid Id { get; }

        public GetDataBrokerSnapshotQuery(Guid id)
        {
            Id = id;
        }
    }

    // Handler to process the query
    public class GetDataBrokerSnapshotQueryHandler : IRequestHandler<GetDataBrokerSnapshotQuery, DataBrokerSnapshotDto>
    {
        private readonly CPPADbContext _context;
        private readonly IMapper _mapper;

        public GetDataBrokerSnapshotQueryHandler(CPPADbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<DataBrokerSnapshotDto> Handle(GetDataBrokerSnapshotQuery request, CancellationToken cancellationToken)
        {
            var dataBroker = await _context.DataBrokers
                 .Include(db => db.StatusCode)
                 .FirstOrDefaultAsync(db => db.Id == request.Id, cancellationToken);

            if (dataBroker == null)
            {
                throw new ArgumentException($"DataBroker with ID {request.Id} not found");
            }


            return new DataBrokerSnapshotDto
            {
                AccountStatus = dataBroker.StatusCode?.Description ?? string.Empty,
                RegistrationStatus = dataBroker.StatusCode?.Description ?? string.Empty,
                PaymentStatus = "Not paid",
                PaymentAmount =  0,
                RegistrationDate = DateTime.UtcNow,
                PaymentDueDate = DateTime.UtcNow,
                LastActive = dataBroker.UpdatedAt,
                DownloadDate = dataBroker.UpdatedAt,
                UploadDate = dataBroker.UpdatedAt
            };
        }
    }
}