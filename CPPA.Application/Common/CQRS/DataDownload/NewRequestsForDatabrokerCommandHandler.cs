using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CPPA.Domain.Entities.Consumer;
using CPPA.Domain.Entities.Consumers;
using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.SharedKernel.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CPPA.Application.Common.CQRS.DataDownload
{
    public class NewRequestsForDatabrokerCommandHandler : CommandHandler<NewRequestsForDatabrokerCommand, bool>
    {
        private readonly IGenericRepository<DropRequest> _dropRequestRepository;
        private readonly IGenericRepository<DropRequestStatus> _dropRequestStatusRepository;

        private readonly IGenericRepository<ConsumerDeviceDeletionStatus> _consumerDeviceStatusRepository;
        private readonly IGenericRepository<ConsumerEmailDeletionStatus> _consumerEmailStatusRepository;
        private readonly IGenericRepository<ConsumerNamesDeletionStatus> _consumerNamesStatusRepository;
        private readonly IGenericRepository<ConsumerPhonesDeletionStatus> _consumerPhonesStatusRepository;
        private readonly IGenericRepository<ConsumerZipCodesDeletionStatus> _consumerZipCodesStatusRepository;

        private readonly IGenericRepository<ConsumerDevice> _consumerDeviceRepository;
        private readonly IGenericRepository<ConsumerEmail> _consumerEmailRepository;
        private readonly IGenericRepository<ConsumerName> _consumerNameRepository;
        private readonly IGenericRepository<ConsumerPhone> _consumerPhoneRepository;
        private readonly IGenericRepository<ConsumerZipCode> _consumerZipCodeRepository;
        private readonly IMapper _mapper;

        public NewRequestsForDatabrokerCommandHandler(
            IGenericRepository<DropRequest> dropRequestRepository,
            IGenericRepository<DropRequestStatus> dropRequestStatusRepository,
            IGenericRepository<ConsumerDeviceDeletionStatus> consumerDeviceStatusRepository,
            IGenericRepository<ConsumerEmailDeletionStatus> consumerEmailStatusRepository,
            IGenericRepository<ConsumerNamesDeletionStatus> consumerNamesStatusRepository,
            IGenericRepository<ConsumerPhonesDeletionStatus> consumerPhonesStatusRepository,
            IGenericRepository<ConsumerZipCodesDeletionStatus> consumerZipCodesStatusRepository,
            IGenericRepository<ConsumerDevice> consumerDeviceRepository,
            IGenericRepository<ConsumerEmail> consumerEmailRepository,
            IGenericRepository<ConsumerName> consumerNameRepository,
            IGenericRepository<ConsumerPhone> consumerPhoneRepository,
            IGenericRepository<ConsumerZipCode> consumerZipCodeRepository,
            IMapper mapper)
        {
            _dropRequestRepository = dropRequestRepository;
            _dropRequestStatusRepository = dropRequestStatusRepository;

            _consumerDeviceStatusRepository = consumerDeviceStatusRepository;
            _consumerEmailStatusRepository = consumerEmailStatusRepository;
            _consumerNamesStatusRepository = consumerNamesStatusRepository;
            _consumerPhonesStatusRepository = consumerPhonesStatusRepository;
            _consumerZipCodesStatusRepository = consumerZipCodesStatusRepository;

            _consumerDeviceRepository = consumerDeviceRepository;
            _consumerEmailRepository = consumerEmailRepository;
            _consumerNameRepository = consumerNameRepository;
            _consumerPhoneRepository = consumerPhoneRepository;
            _consumerZipCodeRepository = consumerZipCodeRepository;

            _mapper = mapper;
        }

        public override async Task<bool> Handle(NewRequestsForDatabrokerCommand command, CancellationToken cancellationToken)
        {
            //Identify new Drop requests and insert into Drop Request Status table
            var query = await _dropRequestRepository.GetQueryable();
            var requests = query.Where(d => !d.DropRequestStatuses.Any(s => s.DataBrokerId == command.DatabrokerId)
                && d.DropRequestStatusId == DropRequestStatusIds.PostedByConsumer)
                .ToList();

            //Insert the missing drop request for the data broker
            foreach (var request in requests)
            {
                await _dropRequestStatusRepository.AddAsync(new DropRequestStatus
                {
                    DataBrokerId = command.DatabrokerId,
                    DropRequestStatusId = DropRequestStatusIds.PostedByConsumer,
                    DropRequestId = request.Id
                }, cancellationToken);

                //Insert into ConsumerDeviceDeletionStatus tables
                var devices = await (await _consumerDeviceRepository.GetQueryable())
                    .Where(d => d.ConsumerGuid == request.ConsumerGuid && d.DeletionStatusId == DeletionStatusIds.ReadyForDeletion)
                    .ToListAsync();

                foreach (var device in devices)
                {
                    await _consumerDeviceStatusRepository.AddAsync(new ConsumerDeviceDeletionStatus
                    {
                        DeletionStatusId = DeletionStatusIds.ReadyForDeletion,
                        DataBrokerId = command.DatabrokerId,
                        DeviceInfo = device.DeviceInfo,
                        RequestId = request.Id,
                    }, cancellationToken);
                }

                //Insert into ConsumerEmailDeletionStatus tables
                var emails = await (await _consumerEmailRepository.GetQueryable())
                    .Where(d => d.ConsumerGuid == request.ConsumerGuid && d.DeletionStatusId == DeletionStatusIds.ReadyForDeletion)
                    .ToListAsync();

                foreach (var email in emails)
                {
                    await _consumerEmailStatusRepository.AddAsync(new ConsumerEmailDeletionStatus
                    {
                        DeletionStatusId = DeletionStatusIds.ReadyForDeletion,
                        DataBrokerId = command.DatabrokerId,
                        ConsumerEmail = email.Email,
                        RequestId = request.Id,
                    }, cancellationToken);
                }

                //Insert into ConsumerNameDeletionStatus tables
                var names = await (await _consumerNameRepository.GetQueryable())
                    .Where(d => d.ConsumerGuid == request.ConsumerGuid && d.DeletionStatusId == DeletionStatusIds.ReadyForDeletion)
                    .ToListAsync();

                foreach (var name in names)
                {
                    await _consumerNamesStatusRepository.AddAsync(new ConsumerNamesDeletionStatus
                    {
                        DeletionStatusId = DeletionStatusIds.ReadyForDeletion,
                        DataBrokerId = command.DatabrokerId,
                        ConsumerName = string.IsNullOrEmpty(name.MiddleName) ? $"{name.FirstName} {name.LastName}" : $"{name.FirstName} {name.MiddleName} {name.LastName}",
                        RequestId = request.Id,
                    }, cancellationToken);
                }

                //Insert into ConsumerPhonesDeletionStatus tables
                var phones = await (await _consumerPhoneRepository.GetQueryable())
                    .Where(d => d.ConsumerGuid == request.ConsumerGuid && d.DeletionStatusId == DeletionStatusIds.ReadyForDeletion)
                    .ToListAsync();

                foreach (var phone in phones)
                {
                    await _consumerPhonesStatusRepository.AddAsync(new ConsumerPhonesDeletionStatus
                    {
                        DeletionStatusId = DeletionStatusIds.ReadyForDeletion,
                        DataBrokerId = command.DatabrokerId,
                        ConsumerPhone = phone.PhoneNumber,
                        RequestId = request.Id,
                    }, cancellationToken);
                }

                //Insert into ConsumerZipCodesDeletionStatus tables
                var zipCodes = await (await _consumerZipCodeRepository.GetQueryable())
                    .Where(d => d.ConsumerGuid == request.ConsumerGuid && d.DeletionStatusId == DeletionStatusIds.ReadyForDeletion)
                    .ToListAsync();

                foreach (var zipCode in zipCodes)
                {
                    await _consumerZipCodesStatusRepository.AddAsync(new ConsumerZipCodesDeletionStatus
                    {
                        DeletionStatusId = DeletionStatusIds.ReadyForDeletion,
                        DataBrokerId = command.DatabrokerId,
                        RequestId = request.Id,
                        ConsumerZipCode = zipCode.ZipCode
                    }, cancellationToken);
                }
            }

            return true;
        }
    }
}
