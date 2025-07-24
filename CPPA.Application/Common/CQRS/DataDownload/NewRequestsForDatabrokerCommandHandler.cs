using CPPA.Domain.Entities.Consumer;
using CPPA.Domain.Entities.Consumers;
using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.Persistence.Contexts;
using CPPA.SharedKernel.DTOs.DataBrokers;
using CPPA.SharedKernel.Interfaces;
using EFCore.BulkExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;

namespace CPPA.Application.Common.CQRS.DataDownload
{
    public class NewRequestsForDatabrokerCommandHandler : CommandHandler<NewRequestsForDatabrokerCommand, bool>
    {
        private readonly IGenericRepository<DropRequest> _dropRequestRepository;
        private readonly IGenericRepository<CPPA.Domain.Entities.Consumer.Consumer> _consumerRepository;
        private readonly IGenericRepository<ConsumerDevice> _consumerDeviceRepository;
        private readonly IGenericRepository<ConsumerEmail> _consumerEmailRepository;
        private readonly IGenericRepository<ConsumerName> _consumerNameRepository;
        private readonly IGenericRepository<ConsumerPhone> _consumerPhoneRepository;
        private readonly IGenericRepository<ConsumerZipCode> _consumerZipCodeRepository;
        private readonly IGenericRepository<CPPA.Domain.Entities.CpaaAdmin.DataDownload> _dataDownloadRepository;
        private readonly IGenericRepository<DataBrokerUser> _dataBrokerUserRepository;
        private readonly ILogger<NewRequestsForDatabrokerCommandHandler> _logger;
        private readonly CPPADbContext _dbContext;
        private readonly IMediator _mediator;

        public NewRequestsForDatabrokerCommandHandler(
            IGenericRepository<DropRequest> dropRequestRepository,
            IGenericRepository<CPPA.Domain.Entities.Consumer.Consumer> consumerRepository,
            IGenericRepository<ConsumerDevice> consumerDeviceRepository,
            IGenericRepository<ConsumerEmail> consumerEmailRepository,
            IGenericRepository<ConsumerName> consumerNameRepository,
            IGenericRepository<ConsumerPhone> consumerPhoneRepository,
            IGenericRepository<ConsumerZipCode> consumerZipCodeRepository,
            IGenericRepository<CPPA.Domain.Entities.CpaaAdmin.DataDownload> dataDownloadRepository,
            IGenericRepository<DataBrokerUser> dataBrokerUserRepository,
        ILogger<NewRequestsForDatabrokerCommandHandler> logger,
            CPPADbContext dbContext,
            IMediator mediator)
        {
            _dropRequestRepository = dropRequestRepository;
            _consumerRepository = consumerRepository;
            _consumerDeviceRepository = consumerDeviceRepository;
            _consumerEmailRepository = consumerEmailRepository;
            _consumerNameRepository = consumerNameRepository;
            _consumerPhoneRepository = consumerPhoneRepository;
            _consumerZipCodeRepository = consumerZipCodeRepository;
            _dataDownloadRepository = dataDownloadRepository;
            _dataBrokerUserRepository = dataBrokerUserRepository;
            _logger = logger;
            _dbContext = dbContext;
            _mediator = mediator;
        }

        public override async Task<bool> Handle(NewRequestsForDatabrokerCommand command, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Starting Exporting Data for DataBrokerId={DataBrokerId}, KeyId={KeyId}", command.DatabrokerId, command.DataBrokerKeyId);
            try
            {
                var dataBrokerUser = await _dataBrokerUserRepository.GetTrackedByPredicateAsync(
                   d => d.DatabrokerId == command.DatabrokerId,
                   asNoTracking: false,
                   cancellationToken);

                var userName = dataBrokerUser?.LoginEmail;

                Expression<Func<DataBrokerKey, object>>[] includes =
                {
                    e => e.DataBrokerKeyPreferences
                };

                var dbkQuery = new GetEntityByIdQuery<DataBrokerKey, DataBrokerKeyDto>(command.DataBrokerKeyId, includes);
                var dataBrokerKeyDto = await _mediator.Send(dbkQuery, cancellationToken);

                //DataBroker can pull the DropRequests submitted before API Key Creation time.
                //var snapshotDateTime = dataBrokerKeyDto.CreatedAt;

                var prefs = dataBrokerKeyDto.DataBrokerKeyPreferences.Select(p => p.DataPreferenceCodeId).ToHashSet();
                bool needDevices = prefs.Contains(DataPreferenceCodeIds.MobileAdvertizingId);
                bool needEmails = prefs.Contains(DataPreferenceCodeIds.Email);
                bool needPhones = prefs.Contains(DataPreferenceCodeIds.PhoneNumber);
                bool needName = prefs.Contains(DataPreferenceCodeIds.Name) || prefs.Contains(DataPreferenceCodeIds.NamePhoneNumber);
                bool needNameDOBZip = prefs.Contains(DataPreferenceCodeIds.Name);
                bool needNamePhone = prefs.Contains(DataPreferenceCodeIds.NamePhoneNumber);

                var query = await _dropRequestRepository.GetQueryable();
                var baseQuery = query
                    .AsNoTracking()
                    .Where(d => !d.DropRequestStatuses.Any(s => s.DataBrokerId == command.DatabrokerId) && !d.DropRequestExcludedDataBrokers.Any(e => e.DataBrokerId == command.DatabrokerId)
                        && d.DropRequestStatusId == DropRequestStatusIds.PostedByConsumer)
                        .OrderBy(d => d.Id)
                        .Select(d => new { d.Id, d.ConsumerGuid });

                // Disabling EF Core change - tracking to improve speed and performance
                _dbContext.ChangeTracker.AutoDetectChangesEnabled = false;
                _dbContext.ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;

                //process the data in batches
                await ProcessInBatchesWithRetry(
                baseQuery,
                async batch =>
                {
                    _logger.LogInformation("Processing batch of {Count} requests", batch.Count);
                    await using var txn = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
                    try
                    {
                        var dropStatuses = new List<DropRequestStatus>();
                        var deviceStatuses = new List<ConsumerDeviceDeletionStatus>();
                        var emailStatuses = new List<ConsumerEmailDeletionStatus>();
                        var phoneStatuses = new List<ConsumerPhonesDeletionStatus>();
                        var nameStatuses = new List<ConsumerNamesDeletionStatus>();

                        foreach (var request in batch)
                        {
                            dropStatuses.Add(new DropRequestStatus
                            {
                                Id = Guid.NewGuid(),
                                DataBrokerId = command.DatabrokerId,
                                DropRequestStatusId = DropRequestStatusIds.PostedByConsumer,
                                DropRequestId = request.Id,
                                CreatedBy = userName,
                                CreatedAt = DateTime.UtcNow
                            });

                            // pre-fetch data per consumer
                            List<ConsumerName>? names = null;
                            String? DOB = null;
                            List<string>? zipCodes = null;
                            List<string>? phones = null;

                            if (needName)
                            {
                                names = await (await _consumerNameRepository.GetQueryable())
                                .AsNoTracking()
                                .Where(d => d.ConsumerGuid == request.ConsumerGuid && d.DeletionStatusId == DeletionStatusIds.ReadyForDeletion)
                                .ToListAsync(cancellationToken);
                            }
                            if (needNameDOBZip)
                            {
                                DOB = await (await _consumerRepository.GetQueryable())
                                .AsNoTracking()
                                .Where(c => c.Id == request.ConsumerGuid)
                                .Select(c => c.DateOfBirth)
                                .FirstOrDefaultAsync(cancellationToken);

                                zipCodes = await (await _consumerZipCodeRepository.GetQueryable())
                                    .AsNoTracking()
                                    .Where(d => d.ConsumerGuid == request.ConsumerGuid && d.DeletionStatusId == DeletionStatusIds.ReadyForDeletion)
                                    .Select(d => d.ZipCode)
                                    .ToListAsync(cancellationToken);
                            }
                            if (needPhones || needNamePhone)
                            {
                                phones = await (await _consumerPhoneRepository.GetQueryable())
                                    .AsNoTracking()
                                    .Where(d => d.ConsumerGuid == request.ConsumerGuid && d.DeletionStatusId == DeletionStatusIds.ReadyForDeletion)
                                    .Select(d => d.PhoneNumber)
                                    .ToListAsync(cancellationToken);
                            }

                            // Devices
                            if (needDevices)
                            {
                                var devices = await (await _consumerDeviceRepository.GetQueryable())
                                        .AsNoTracking()
                                        .Where(d => d.ConsumerGuid == request.ConsumerGuid && d.DeletionStatusId == DeletionStatusIds.ReadyForDeletion)
                                        .Select(d => d.DeviceInfo)
                                        .ToListAsync(cancellationToken);

                                deviceStatuses.AddRange(devices.Select(device => new ConsumerDeviceDeletionStatus
                                {
                                    Id = Guid.NewGuid(),
                                    DeletionStatusId = DeletionStatusIds.ReadyForDeletion,
                                    DataBrokerId = command.DatabrokerId,
                                    DeviceInfo = device,
                                    RequestId = request.Id,
                                    CreatedBy = userName,
                                    CreatedAt = DateTime.UtcNow
                                }));
                            }

                            //Emails
                            if (needEmails)
                            {
                                var emails = await (await _consumerEmailRepository.GetQueryable())
                                        .AsNoTracking()
                                        .Where(d => d.ConsumerGuid == request.ConsumerGuid && d.DeletionStatusId == DeletionStatusIds.ReadyForDeletion)
                                        .Select(d => d.Email)
                                        .ToListAsync(cancellationToken);

                                emailStatuses.AddRange(emails.Select(email => new ConsumerEmailDeletionStatus
                                {
                                    Id = Guid.NewGuid(),
                                    DeletionStatusId = DeletionStatusIds.ReadyForDeletion,
                                    DataBrokerId = command.DatabrokerId,
                                    ConsumerEmail = email,
                                    RequestId = request.Id,
                                    CreatedBy = userName,
                                    CreatedAt = DateTime.UtcNow
                                }));
                            }

                            //Phones
                            if (needPhones)
                            {
                                phoneStatuses.AddRange(phones.Select(phone => new ConsumerPhonesDeletionStatus
                                {
                                    Id = Guid.NewGuid(),
                                    DeletionStatusId = DeletionStatusIds.ReadyForDeletion,
                                    DataBrokerId = command.DatabrokerId,
                                    ConsumerPhone = phone,
                                    RequestId = request.Id,
                                    CreatedBy = userName,
                                    CreatedAt = DateTime.UtcNow
                                }));
                            }

                            //Name+DOB+ZipCode
                            if (needNameDOBZip && names != null && DOB != null && zipCodes != null)
                            {
                                foreach (var name in names)
                                {
                                    var fullName = string.IsNullOrEmpty(name.MiddleName)
                                        ? $"{name.FirstName}{name.LastName}"
                                        : $"{name.FirstName}{name.MiddleName}{name.LastName}";

                                    foreach (var zip in zipCodes)
                                    {
                                        string concatenatedHash = $"{fullName}{DOB}{zip}";

                                        nameStatuses.Add(new ConsumerNamesDeletionStatus
                                        {
                                            Id = Guid.NewGuid(),
                                            DeletionStatusId = DeletionStatusIds.ReadyForDeletion,
                                            DataBrokerId = command.DatabrokerId,
                                            ConsumerName = concatenatedHash,
                                            HashTypeId = ConcatenatedHashCodeIds.NameDOBZip,
                                            RequestId = request.Id,
                                            CreatedBy = userName,
                                            CreatedAt = DateTime.UtcNow
                                        });
                                    }
                                }
                            }

                            if (needNamePhone && names != null && phones != null)
                            {
                                foreach (var name in names)
                                {
                                    var fullName = string.IsNullOrEmpty(name.MiddleName)
                                        ? $"{name.FirstName}{name.LastName}"
                                        : $"{name.FirstName}{name.MiddleName}{name.LastName}";

                                    foreach (var phone in phones)
                                    {
                                        nameStatuses.Add(new ConsumerNamesDeletionStatus
                                        {
                                            Id = Guid.NewGuid(),
                                            DeletionStatusId = DeletionStatusIds.ReadyForDeletion,
                                            DataBrokerId = command.DatabrokerId,
                                            ConsumerName = $"{fullName}{phone}",
                                            HashTypeId = ConcatenatedHashCodeIds.NamePhoneNumber,
                                            RequestId = request.Id,
                                            CreatedBy = userName,
                                            CreatedAt = DateTime.UtcNow
                                        });
                                    }
                                }
                            }
                        }

                        // Bulk-insert lists
                        if (dropStatuses.Count > 0) await _dbContext.BulkInsertAsync(dropStatuses, cancellationToken: cancellationToken);
                        if (deviceStatuses.Count > 0) await _dbContext.BulkInsertAsync(deviceStatuses, cancellationToken: cancellationToken);
                        if (emailStatuses.Count > 0) await _dbContext.BulkInsertAsync(emailStatuses, cancellationToken: cancellationToken);
                        if (phoneStatuses.Count > 0) await _dbContext.BulkInsertAsync(phoneStatuses, cancellationToken: cancellationToken);
                        if (nameStatuses.Count > 0) await _dbContext.BulkInsertAsync(nameStatuses, cancellationToken: cancellationToken);

                        // Commit this batch
                        await txn.CommitAsync(cancellationToken);
                        _logger.LogInformation("Batch committed successfully");
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error processing batch; rolling back.");
                        await txn.RollbackAsync(cancellationToken);
                        throw;
                    }
                },
                cancellationToken);

                // Clear tracked state to avoid memory overhead
                _dbContext.ChangeTracker.Clear();

                _logger.LogInformation("Data inserted into Status Tables Successfully");
                return true;
            }
            catch (Exception ex)
            {
                var updated = await UpdateDownloadStatus(command.DataBrokerKeyId, command.DatabrokerId, DownloadStatusIds.ExportFailed, cancellationToken);

                _logger.LogError(ex, "Failed inserting data into status tables");
                throw;
            }
        }

        private async Task ProcessInBatchesWithRetry<T>(
        IQueryable<T> query,
        Func<List<T>, Task> processBatch,
        CancellationToken cancellationToken)
        where T : class
        {
            const int BatchSize = 1000;
            const int MaxRetries = 3;
            const int RetryDelayMs = 1000;

            var idProp = typeof(T).GetProperty("Id");
            if (idProp == null || idProp.PropertyType != typeof(Guid))
                throw new InvalidOperationException($"Type {typeof(T).Name} must have a Guid Id property.");

            Guid? lastId = null;
            bool hasMore = true;

            while (hasMore)
            {
                IQueryable<T> pageQ = query
                    .OrderBy(e => EF.Property<Guid>(e, "Id"));
                if (lastId.HasValue)
                {
                    var cursor = lastId.Value;
                    pageQ = pageQ.Where(e => EF.Property<Guid>(e, "Id") > cursor);
                }

                List<T> batch = null;
                int attempt = 0;
                while (true)
                {
                    try
                    {
                        batch = await pageQ
                            .Take(BatchSize)
                            .ToListAsync(cancellationToken);
                        break;
                    }
                    catch (Exception ex) when (++attempt <= MaxRetries)
                    {
                        _logger.LogWarning(
                            ex,
                            "Error fetching batch {Attempt}/{MaxRetries}, retrying in {Delay}ms…",
                            attempt, MaxRetries, RetryDelayMs);
                        await Task.Delay(RetryDelayMs, cancellationToken);
                    }
                }

                if (batch == null || batch.Count == 0)
                {
                    _logger.LogInformation("No more records after Id={LastId}", lastId);
                    break;
                }

                _logger.LogInformation(
                    "Processing batch of {Count} items (after Id={LastId})",
                    batch.Count, lastId);
                await processBatch(batch);

                var lastItem = batch.Last();
                lastId = (Guid)idProp.GetValue(lastItem);

                hasMore = (batch.Count == BatchSize);
            }
        }

        private async Task<bool> UpdateDownloadStatus(Guid dataBrokerKeyId, Guid dataBrokerId, Guid status, CancellationToken cancellationToken)
        {
            var dataBrokerUser = await _dataBrokerUserRepository.GetTrackedByPredicateAsync(
                   d => d.DatabrokerId == dataBrokerId,
                   asNoTracking: false,
                   cancellationToken);

            var userName = dataBrokerUser?.LoginEmail;

            var updated = await _dataDownloadRepository.UpdateSingleAsync(
                    d => d.DataBrokerKeyId == dataBrokerKeyId,
                    d =>
                    {
                        d.StatusId = status;
                        d.UpdatedBy = userName;
                        d.UpdatedAt = DateTime.UtcNow;
                    }, cancellationToken
                    );

            return true;
        }
    }
}
