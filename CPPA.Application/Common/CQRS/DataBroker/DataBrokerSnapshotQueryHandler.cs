using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CPPA.SharedKernel.DTOs.DataBrokers;
using CPPA.SharedKernel.Interfaces;
using CPPA.SharedKernel.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CPPA.Application.Common.CQRS.DataBroker
{
    public class DataBrokerSnapshotQueryHandler : IRequestHandler<DataBrokerSnapshotQuery, DataBrokerSnapshotDto>
    {
        private readonly IGenericRepository<CPPA.Domain.Entities.CpaaAdmin.DataBroker> _dataBrokerRepository;
        private readonly IGenericRepository<CPPA.Domain.Entities.CpaaAdmin.FinancialYear> _financialYearRepository;
        private readonly IMapper _mapper;

        public DataBrokerSnapshotQueryHandler(
            IGenericRepository<CPPA.Domain.Entities.CpaaAdmin.DataBroker> dataBrokerRepository,
            IGenericRepository<CPPA.Domain.Entities.CpaaAdmin.FinancialYear> financialYearRepository,
            IMapper mapper)
        {
            _dataBrokerRepository = dataBrokerRepository;
            _financialYearRepository = financialYearRepository;
            _mapper = mapper;
        }

        public async Task<DataBrokerSnapshotDto> Handle(
            DataBrokerSnapshotQuery request,
            CancellationToken cancellationToken)
        {
            var dbQuery = await _dataBrokerRepository.GetQueryable();
            dbQuery = dbQuery.Include(e => e.StatusCode)
                .Include(e => e.DataBrokerQuestionAnswers)
                    .ThenInclude(e => e.Question)
                        .ThenInclude(e => e.FinancialYear)
                .Include(e => e.DataBrokerKeys)
                .Include(e => e.DatabrokerPayments)
                    .ThenInclude(e => e.PaymentType)
                .Include(e => e.FinancialYear);

            var entity = await dbQuery.Where(x => x.Id == request.BrokerId).FirstOrDefaultAsync();

            if (entity == null)
                throw new Exception($"{typeof(CPPA.Domain.Entities.CpaaAdmin.DataBroker).Name} with Id {request.BrokerId} not found.");

            var finYears = await _financialYearRepository.ListAsync(cancellationToken);

            if (finYears == null)
                throw new Exception($"Financial Years not found.");

            //calculate balance fee amount
            var regDate = entity.RegistrationDate ?? entity.CreatedAt;
            decimal totalAmount = 0;
            decimal totalPaid = 0;

            //Step 1 - get the prorated fee for the registered year
            var firstYearAmount = finYears.FirstOrDefault(x => x.Year == regDate.Year)?.Amount;
            if (firstYearAmount == null)
                throw new Exception($"Financial Year not found for year {regDate.Year}.");

            totalAmount += (firstYearAmount.Value / 12) * (12 - regDate.Month - 1);

            //Step 2 - calculate the balance for remaining years
            var payUntilYear = DateTime.Now.Month == 12 ? DateTime.Now.Year + 1 : DateTime.Now.Year;
            totalAmount += finYears.Where(x => x.Year > regDate.Year && x.Year <= payUntilYear).Sum(x => x.Amount);

            //Step 3 - calculate the fee already paid
            if (entity.DatabrokerPayments.Count > 0)
                totalPaid += entity.DatabrokerPayments.Sum(x => x.Amount ?? 0);

            var balance = totalAmount - totalPaid;

            //Find Due date
            var dueDateFinYear = finYears.Where(x => x.Year == payUntilYear || x.Year == DateTime.Now.Year)
                .OrderByDescending(x => x.Year)
                .FirstOrDefault();

            if (dueDateFinYear == null)
                throw new Exception($"Due Date could not be determined for Data broker {request.BrokerId}.");

            var currentYear = finYears.FirstOrDefault(x => x.Year == DateTime.Now.Year);
            var annualRegistration = entity.DataBrokerQuestionAnswers.FirstOrDefault(x => x.Question.FinancialYearId == currentYear.Id);
            var lastPayment = entity.DatabrokerPayments.OrderByDescending(x => x.FinancialYear).FirstOrDefault();

            // check if last payment was within current financial year
            var paymentMadeInCurrentFinYear = false;
            if (currentYear != null && lastPayment != null)
            {
                paymentMadeInCurrentFinYear = (lastPayment.FinancialYearId == currentYear.Id);
            }

            var isCurrentYearPaymentComplete = lastPayment?.PaymentDate.Year == DateTime.UtcNow.Year;

            var dataBrokerSnapshot = new DataBrokerSnapshotDto
            {
                AccountStatus = entity.StatusCode.CodeName,
                AccountStatusId = entity.StatusCodeId,
                AnnualRegistrationComplete = annualRegistration != null,
                AnnualRegistrationDate = annualRegistration?.CreatedAt,
                DownloadDate = entity.UpdatedAt, //TODO: change to actual download date
                UploadDate = entity.UpdatedAt, //TODO: change to actual upload date
                RegistrationDate = entity.RegistrationDate,
                PaymentAmount = isCurrentYearPaymentComplete ? 0: balance,
                PaymentDueDate = isCurrentYearPaymentComplete ? new DateTime(lastPayment.PaymentDate.Year + 1, 1, 31) : dueDateFinYear.DueDate,
                LastPaymentDate = lastPayment?.PaymentDate,
                LastPayment = lastPayment?.Amount,
                LastPaymentMethod = lastPayment?.PaymentType?.CodeName ?? "",
                LastPaymentId = lastPayment?.Id.ToString() ?? "",
                LastPaymentReceiptNumber = lastPayment?.ReceiptNumber ?? "",
                CurrentFinYearPaymentMade = paymentMadeInCurrentFinYear
            };

            return dataBrokerSnapshot;
        }
    }
}
