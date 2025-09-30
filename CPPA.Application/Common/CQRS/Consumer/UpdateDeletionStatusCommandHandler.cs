using CPPA.Domain.Entities.Consumer;
using CPPA.SharedKernel.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace CPPA.Application.Common.CQRS.Consumer
{
    public class UpdateDeletionStatusCommandHandler : IRequestHandler<UpdateDeletionStatusCommand, bool>
    {
        private readonly IGenericRepository<ConsumerName> _nameRepository;
        private readonly IGenericRepository<ConsumerEmail> _emailRepository;
        private readonly IGenericRepository<ConsumerPhone> _phoneRepository;
        private readonly IGenericRepository<ConsumerZipCode> _zipCodeRepository;
        private readonly IGenericRepository<ConsumerMAID> _maidRepository;
        private readonly IGenericRepository<ConsumerTVID> _tvidRepository;
        private readonly IGenericRepository<ConsumerVIN> _vinRepository;
        private readonly ILogger<UpdateDeletionStatusCommandHandler> _logger;

        public UpdateDeletionStatusCommandHandler(
            IGenericRepository<ConsumerName> nameRepository,
            IGenericRepository<ConsumerEmail> emailRepository,
            IGenericRepository<ConsumerPhone> phoneRepository,
            IGenericRepository<ConsumerZipCode> zipCodeRepository,
            IGenericRepository<ConsumerMAID> maidRepository,
            IGenericRepository<ConsumerTVID> tvidRepository,
            IGenericRepository<ConsumerVIN> vinRepository,
            ILogger<UpdateDeletionStatusCommandHandler> logger)
        {
            _nameRepository = nameRepository;
            _emailRepository = emailRepository;
            _phoneRepository = phoneRepository;
            _zipCodeRepository = zipCodeRepository;
            _maidRepository = maidRepository;
            _tvidRepository = tvidRepository;
            _vinRepository = vinRepository;
            _logger = logger;
        }

        public async Task<bool> Handle(UpdateDeletionStatusCommand request, CancellationToken cancellationToken)
        {
            try
            {
                return request.EntityType.ToUpper() switch
                {
                    "NAME" => await UpdateNameDeletionStatus(request.ItemId, request.DeletionStatusId, cancellationToken),
                    "EMAIL" => await UpdateEmailDeletionStatus(request.ItemId, request.DeletionStatusId, cancellationToken),
                    "PHONE" => await UpdatePhoneDeletionStatus(request.ItemId, request.DeletionStatusId, cancellationToken),
                    "ZIPCODE" => await UpdateZipCodeDeletionStatus(request.ItemId, request.DeletionStatusId, cancellationToken),
                    "MAID" => await UpdateMAIDDeletionStatus(request.ItemId, request.DeletionStatusId, cancellationToken),
                    "TVID" => await UpdateTVIDDeletionStatus(request.ItemId, request.DeletionStatusId, cancellationToken),
                    "VIN" => await UpdateVINDeletionStatus(request.ItemId, request.DeletionStatusId, cancellationToken),
                    _ => throw new ArgumentException($"Unknown entity type: {request.EntityType}")
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating deletion status for {request.EntityType} with ID {request.ItemId}");
                return false;
            }
        }

        private async Task<bool> UpdateNameDeletionStatus(Guid id, Guid deletionStatusId, CancellationToken cancellationToken)
        {
            return await _nameRepository.UpdateSingleAsync(
                n => n.Id == id,
                name =>
                {
                    name.DeletionStatusId = deletionStatusId;
                    name.UpdatedAt = DateTime.UtcNow;
                },
                cancellationToken);
        }

        private async Task<bool> UpdateEmailDeletionStatus(Guid id, Guid deletionStatusId, CancellationToken cancellationToken)
        {
            return await _emailRepository.UpdateSingleAsync(
                e => e.Id == id,
                email =>
                {
                    email.DeletionStatusId = deletionStatusId;
                    email.UpdatedAt = DateTime.UtcNow;
                },
                cancellationToken);
        }

        private async Task<bool> UpdatePhoneDeletionStatus(Guid id, Guid deletionStatusId, CancellationToken cancellationToken)
        {
            return await _phoneRepository.UpdateSingleAsync(
                p => p.Id == id,
                phone =>
                {
                    phone.DeletionStatusId = deletionStatusId;
                    phone.UpdatedAt = DateTime.UtcNow;
                },
                cancellationToken);
        }

        private async Task<bool> UpdateZipCodeDeletionStatus(Guid id, Guid deletionStatusId, CancellationToken cancellationToken)
        {
            return await _zipCodeRepository.UpdateSingleAsync(
                z => z.Id == id,
                zipCode =>
                {
                    zipCode.DeletionStatusId = deletionStatusId;
                    zipCode.UpdatedAt = DateTime.UtcNow;
                },
                cancellationToken);
        }

        private async Task<bool> UpdateMAIDDeletionStatus(Guid id, Guid deletionStatusId, CancellationToken cancellationToken)
        {
            return await _maidRepository.UpdateSingleAsync(
                m => m.Id == id,
                maid =>
                {
                    maid.DeletionStatusId = deletionStatusId;
                    maid.UpdatedAt = DateTime.UtcNow;
                },
                cancellationToken);
        }

        private async Task<bool> UpdateTVIDDeletionStatus(Guid id, Guid deletionStatusId, CancellationToken cancellationToken)
        {
            return await _tvidRepository.UpdateSingleAsync(
                t => t.Id == id,
                tvid =>
                {
                    tvid.DeletionStatusId = deletionStatusId;
                    tvid.UpdatedAt = DateTime.UtcNow;
                },
                cancellationToken);
        }

        private async Task<bool> UpdateVINDeletionStatus(Guid id, Guid deletionStatusId, CancellationToken cancellationToken)
        {
            return await _vinRepository.UpdateSingleAsync(
                v => v.Id == id,
                vin =>
                {
                    vin.DeletionStatusId = deletionStatusId;
                    vin.UpdatedAt = DateTime.UtcNow;
                },
                cancellationToken);
        }
    }
}