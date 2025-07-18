using CPPA.Domain.Entities.Consumer;
using CPPA.Domain.Entities.Consumers;
using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.SharedKernel.DTOs.DataBrokers;
using CPPA.SharedKernel.Filtering;
using CPPA.SharedKernel.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;
using System.Text;

namespace CPPA.Application.Common.CQRS.DataDownload
{
    public class UploadJsonAndCsvToAdlsCommandHandler : CommandHandler<UploadJsonAndCsvToAdlsCommand, bool>
    {
        private readonly IMediator _mediator;
        private readonly IBlobStorageService _blobStorageService;
        private readonly ILogger<UploadJsonAndCsvToAdlsCommandHandler> _logger;
        private readonly IGenericRepository<CPPA.Domain.Entities.CpaaAdmin.DataDownload> _dataDownloadRepository;
        private readonly IGenericRepository<DropRequestStatus> _dropRequestStatusRepository;
        private readonly IGenericRepository<DataBrokerUser> _dataBrokerUserRepository;
        private const string EMAILS = "Emails";
        private const string PHONES = "Phones";
        private const string DEVICES = "Devices";
        private const string NAMES_DOB_ZIPCODES = "NamesDOBZipCodes";
        private const string NAMES_PHONENUMBERS = "NamesPhoneNumbers";
        public UploadJsonAndCsvToAdlsCommandHandler(IMediator mediator, IBlobStorageService blobStorageService,
            ILogger<UploadJsonAndCsvToAdlsCommandHandler> logger,
            IGenericRepository<CPPA.Domain.Entities.CpaaAdmin.DataDownload> dataDownloadRepository,
            IGenericRepository<DropRequestStatus> dropRequestStatusRepository,
            IGenericRepository<DataBrokerUser> dataBrokerUserRepository)
        {
            _logger = logger;
            _mediator = mediator;
            _blobStorageService = blobStorageService;
            _dataDownloadRepository = dataDownloadRepository;
            _dropRequestStatusRepository = dropRequestStatusRepository;
            _dataBrokerUserRepository = dataBrokerUserRepository;
        }
        public override async Task<bool> Handle(UploadJsonAndCsvToAdlsCommand command, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Starting ADLS upload for DataBrokerKeyId={KeyId}", command.DatabrokerKeyId);
            try
            {
                // Fetch DataBrokerKey preferences
                _logger.LogDebug("Fetching DataBrokerKeyDto for KeyId={KeyId}", command.DatabrokerKeyId);
                Expression<Func<DataBrokerKey, object>>[] includes =
                {
                    e => e.DataBrokerKeyPreferences
                };

                var dbkQuery = new GetEntityByIdQuery<DataBrokerKey, DataBrokerKeyDto>(command.DatabrokerKeyId, includes);
                var dataBrokerKeyDto = await _mediator.Send(dbkQuery, cancellationToken);

                var dataDictionary = new Dictionary<string, List<DataDownloadDto>>();

                var dataFilters = new List<FilterCondition>
                {
                    new FilterCondition
                    {
                        PropertyName = "DataBrokerId",
                        Operator = FilterOperator.Equals,
                        Value = dataBrokerKeyDto.DataBrokerId,
                        LogicalConnector = "AND"
                    },
                    new FilterCondition
                    {
                        PropertyName = "DropRequestStatusId",
                        Operator = FilterOperator.Equals,
                        Value = DropRequestStatusIds.PostedByConsumer,
                    }
                };

                // Determine Name-type preferences
                var prefs = dataBrokerKeyDto.DataBrokerKeyPreferences.Select(p => p.DataPreferenceCodeId).ToHashSet();
                bool wantNameDOBZip = prefs.Contains(DataPreferenceCodeIds.Name);
                bool wantNamePhoneNumber = prefs.Contains(DataPreferenceCodeIds.NamePhoneNumber);

                try
                {
                    //Get Consumer devices
                    if (dataBrokerKeyDto.DataBrokerKeyPreferences.Any(p => p.DataPreferenceCodeId == DataPreferenceCodeIds.MobileAdvertizingId))
                    {
                        var devices = await FetchAllAsync<ConsumerDeviceDeletionStatus>(command.DataBrokerId, cancellationToken);

                        dataDictionary[DEVICES] = devices;
                    }

                    //Get Consumer emails
                    if (dataBrokerKeyDto.DataBrokerKeyPreferences.Any(p => p.DataPreferenceCodeId == DataPreferenceCodeIds.Email))
                    {
                        var emails = await FetchAllAsync<ConsumerEmailDeletionStatus>(command.DataBrokerId, cancellationToken);

                        dataDictionary[EMAILS] = emails;
                    }

                    if (wantNameDOBZip || wantNamePhoneNumber)
                    {
                        if (wantNameDOBZip)
                        {
                            var nameDobZipFilters = new List<FilterCondition>(dataFilters)
                            {
                                new FilterCondition { PropertyName = "HashTypeId", Operator = FilterOperator.Equals, Value = ConcatenatedHashCodeIds.NameDOBZip, LogicalConnector = "AND"}
                            };
                            var namesDOBZipCodes = await FetchAllAsync<ConsumerNamesDeletionStatus>(command.DataBrokerId, cancellationToken);
                            dataDictionary[NAMES_DOB_ZIPCODES] = namesDOBZipCodes;
                        }

                        if (wantNamePhoneNumber)
                        {
                            var namePhoneNumberFilters = new List<FilterCondition>(dataFilters)
                            {
                                new FilterCondition { PropertyName = "HashTypeId", Operator = FilterOperator.Equals, Value = ConcatenatedHashCodeIds.NamePhoneNumber, LogicalConnector = "AND"}
                            };
                            var namesPhoneNumbers = await FetchAllAsync<ConsumerNamesDeletionStatus>(command.DataBrokerId, cancellationToken);
                            dataDictionary[NAMES_PHONENUMBERS] = namesPhoneNumbers;
                        }
                    }

                    //Get consumer phones
                    if (dataBrokerKeyDto.DataBrokerKeyPreferences.Any(p => p.DataPreferenceCodeId == DataPreferenceCodeIds.PhoneNumber))
                    {
                        var phones = await FetchAllAsync<ConsumerPhonesDeletionStatus>(command.DataBrokerId, cancellationToken);
                        dataDictionary[PHONES] = phones;
                    }
                }
                catch (OperationCanceledException)
                {
                    _logger.LogWarning("Data fetch canceled for KeyId={KeyId}", command.DatabrokerKeyId);
                    throw;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error fetching data for KeyId={KeyId}", command.DatabrokerKeyId);
                    throw;
                }

                // Generate and Upload Files To ADLS
                try
                {
                    _logger.LogInformation("Generating and uploading ZIP for KeyId={KeyId}", command.DatabrokerKeyId);
                    await GenerateZipFileAndUploadToAdls(dataDictionary, dataBrokerKeyDto, cancellationToken);
                    _logger.LogInformation("ZIP uploaded successfully for KeyId={KeyId}", command.DatabrokerKeyId);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "ZIP generation/upload failed for KeyId={KeyId}", command.DatabrokerKeyId);
                    throw;
                }

                try
                {
                    _logger.LogInformation("Generating and uploading JSON for KeyId={KeyId}", command.DatabrokerKeyId);
                    await GenerateJsonFileAndUploadToAdls(dataDictionary, dataBrokerKeyDto, cancellationToken);
                    _logger.LogInformation("JSON uploaded successfully for KeyId={KeyId}", command.DatabrokerKeyId);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "JSON generation/upload failed for KeyId={KeyId}", command.DatabrokerKeyId);
                    throw;
                }

                //update the  DropRequestStatuses
                await UpdateDropRequestStatuses(command.DataBrokerId, cancellationToken);

                var updated = await UpdateDownloadStatus(command.DatabrokerKeyId, command.DataBrokerId, DownloadStatusIds.ReadyForDownload, cancellationToken);

                _logger.LogInformation("ADLS upload completed successfully for KeyId={KeyId}", command.DatabrokerKeyId);

                return true;
            }
            catch (Exception ex)
            {
                var updated = await UpdateDownloadStatus(command.DatabrokerKeyId, command.DataBrokerId, DownloadStatusIds.ExportFailed, cancellationToken);

                _logger.LogError(ex, "ADLS upload failed for KeyId={KeyId}", command.DatabrokerKeyId);
                throw;
            }
        }

        private async Task<bool> GenerateZipFileAndUploadToAdls(Dictionary<string, List<DataDownloadDto>> dataDictionary, DataBrokerKeyDto dataBrokerKeyDto, CancellationToken cancellationToken)
        {
            _logger.LogDebug("Starting ZIP stream creation");
            using var zipStream = new MemoryStream();
            using (var archive = new System.IO.Compression.ZipArchive(zipStream, System.IO.Compression.ZipArchiveMode.Create, true))
            {
                foreach (var entry in dataDictionary)
                {
                    var csv = GenerateCsv(entry.Value);
                    var csvBytes = Encoding.UTF8.GetBytes(csv);

                    var zipEntry = archive.CreateEntry($"{entry.Key}_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.csv");

                    using var entryStream = zipEntry.Open();
                    await entryStream.WriteAsync(csvBytes, 0, csvBytes.Length);
                }
            }

            zipStream.Position = 0;

            var zipName = $"{dataBrokerKeyDto.Id}_{DateTime.UtcNow:yyyy-MM-dd_HH-mm-ss}.zip";
            _logger.LogInformation("Uploading ZIP as {ZipName}", zipName);
            await _blobStorageService.UploadAsync(zipName, zipStream, cancellationToken);

            return true;
        }

        private async Task<bool> GenerateJsonFileAndUploadToAdls(Dictionary<string, List<DataDownloadDto>> dataDictionary, DataBrokerKeyDto dataBrokerKeyDto, CancellationToken cancellationToken)
        {
            _logger.LogDebug("Serializing JSON payload");
            var jsonContent = System.Text.Json.JsonSerializer.Serialize(dataDictionary, new System.Text.Json.JsonSerializerOptions
            {
                WriteIndented = true
            });

            var jsonBytes = Encoding.UTF8.GetBytes(jsonContent);
            using var jsonStream = new MemoryStream(jsonBytes);

            var jsonName = $"{dataBrokerKeyDto.Id}_{DateTime.UtcNow:yyyy-MM-dd_HH-mm-ss}.json";
            _logger.LogInformation("Uploading JSON as {JsonName}", jsonName);
            await _blobStorageService.UploadAsync(jsonName, jsonStream, cancellationToken);

            return true;
        }

        private string GenerateCsv(IEnumerable<DataDownloadDto> data)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Id,HashedData,DataType"); // header

            foreach (var item in data)
            {
                sb.AppendLine($"{item.Id},{item.HashedData},{item.DataType}");
            }

            return sb.ToString();
        }

        private async Task<List<DataDownloadDto>> FetchAllAsync<TEntity>(
            Guid dataBrokerId,
            CancellationToken ct) where TEntity : class
        {
            const int pageSize = 1000;
            var allItems = new List<DataDownloadDto>();
            int page = 1;

            try
            {
                while (true)
                {
                    _logger.LogInformation("Fetching page {Page} with size {Size}", page, pageSize);

                    var pageResult = await _mediator.Send(
                        new ListDeletionDataQuery<TEntity>(
                            page,
                            DropRequestStatusIds.PostedByConsumer,
                            pageSize,
                            dataBrokerId
                    ));

                    if (pageResult.Items == null || pageResult.Items.Count == 0 || pageResult.Items.Count == 100000)
                    {
                        _logger.LogInformation("No more items after page {Page}", page);
                        break;
                    }

                    allItems.AddRange(pageResult.Items);
                    // if we got fewer than pageSize on this page, we're done
                    if (pageResult.Items.Count < pageSize)
                    {
                        _logger.LogInformation("Last page {Page} fetched with {Count} items", page, pageResult.Items.Count);
                        break;
                    }

                    page++;
                }
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("FetchAllAsync canceled at page {Page}", page);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching data at page {Page}", page);
                throw;
            }

            return allItems;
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

        private async Task<bool> UpdateDropRequestStatuses(Guid dataBrokerId, CancellationToken cancellationToken)
        {
            const int pageSize = 1000;
            int page = 1;

            try
            {
                var dataBrokerUser = await _dataBrokerUserRepository.GetTrackedByPredicateAsync(
                   d => d.DatabrokerId == dataBrokerId,
                   asNoTracking: false,
                   cancellationToken);

                var userName = dataBrokerUser?.LoginEmail;

                var props = new[] {
                nameof(DropRequestStatus.DropRequestStatusId),
                nameof(DropRequestStatus.UpdatedAt),
                nameof(DropRequestStatus.UpdatedBy)
                };

                var updatedCount = await _dropRequestStatusRepository.BulkUpdatePagedAsync<Guid>(
                predicate: d =>
                d.DataBrokerId == dataBrokerId &&
                d.DropRequestStatusId == DropRequestStatusIds.PostedByConsumer,

                updateFactory: d => new DropRequestStatus
                {
                    Id = d.Id,  // PK must always be set here
                    DropRequestStatusId = DropRequestStatusIds.PulledByDataBroker,
                    UpdatedAt = DateTime.UtcNow,
                    UpdatedBy = userName
                },

                keySelector: d => d.Id,             // renamed from “orderBy” 
                propertiesToInclude: props,
                batchSize: 1000,                    // renamed from “pageSize”
                cancellationToken: cancellationToken
                );

                _logger.LogInformation(
                    "Paged bulk‐updated {Count} DropRequestStatus rows for DataBroker {BrokerId}",
                    updatedCount, dataBrokerId);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error paged bulk‐updating DropRequestStatus for DataBroker {BrokerId}",
                    dataBrokerId);
                throw;
            }
        }
    }
}
