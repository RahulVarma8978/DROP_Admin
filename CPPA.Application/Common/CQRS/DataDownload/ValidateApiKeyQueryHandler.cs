using AutoMapper;
using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.SharedKernel.DTOs.DataBrokers;
using CPPA.SharedKernel.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CPPA.Application.Common.CQRS.DataDownload
{
    public class ValidateApiKeyQueryHandler : IRequestHandler<ValidateApiKeyQuery, DataBrokerKeyDto?>
    {
        private readonly IGenericRepository<DataBrokerKey> _apiKeyRepository;
        private readonly IGenericRepository<DatabrokerPayment> _paymentRepository;
        private readonly IMapper _mapper;

        public ValidateApiKeyQueryHandler(IGenericRepository<DataBrokerKey> apiKeyRepository, IMapper mapper, IGenericRepository<DatabrokerPayment> paymentRepository)
        {
            _apiKeyRepository = apiKeyRepository;
            _mapper = mapper;
            _paymentRepository = paymentRepository;
        }

        public async Task<DataBrokerKeyDto?> Handle(ValidateApiKeyQuery request, CancellationToken cancellationToken)
        {
            var query = await _apiKeyRepository.GetQueryable();
            query = query.Include(e => e.DataBrokerKeyPreferences)
                        .Include(e => e.DataBroker).AsNoTracking();

            var todaysDate = DateTime.UtcNow;
            var dataBrokerKey = query.Where(b => b.BrokerKey == request.ApiKey
                && b.StartDate.Date <= todaysDate.Date && b.EndDate.Date >= todaysDate.Date
                //&& (b.DataBroker.StatusCodeId == DataBrokerStatusIds.Paid) //TODO: update the allowed statuses based on the requirements
                ).OrderByDescending(k => k.CreatedAt).FirstOrDefault();

            var dataBrokerKeyDto = _mapper.Map<DataBrokerKeyDto>(dataBrokerKey);

            var query2 = await _paymentRepository.GetQueryable();
            bool hasPaid =await query2.AnyAsync(p => p.FinancialYear.Year == DateTime.UtcNow.Year && p.DatabrokerId == dataBrokerKeyDto.DataBrokerId && p.PaymentStatusId == DataBrokerPaymentStatusIds.Paid);

            if (hasPaid)
            {
                return dataBrokerKeyDto;
            }

            return null;
        }
    }
}
