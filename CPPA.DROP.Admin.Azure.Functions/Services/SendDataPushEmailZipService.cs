using System.Net;
using System.Text.Json;
using System.IO.Compression;
using Azure;
using Azure.Storage.Blobs;
using Azure.Communication.Email;
using CPPA.DROP.Admin.Azure.Functions.Services.Interface;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace CPPA.DROP.Admin.Azure.Functions.Functions
{
    public class SendDatapushEmailZipService
    {
        private readonly ILogger<SendDatapushEmailZipService> _log;
        private readonly IConfiguration _config;
        private readonly INotificationService _notificationService;

        public SendDatapushEmailZipService(
            ILogger<SendDatapushEmailZipService> log,
            IConfiguration config,
            INotificationService notificationService)
        {
            _log = log;
            _config = config;
            _notificationService = notificationService;
        }

        private sealed record MailRequest(
            string? to,
            string? subject,
            string? body,
            bool attach = false,
            string? container = null,   // optional; falls back to DataUploadOptions:ContainerName
            string? blobPath = null,    // path inside the container (e.g., rejects/NEW/2025/09/16/file-rejects-<RunId>.csv)
            string? zipName = null,     // optional name for the zip attachment (default = <csvname>.zip)
            string? entryName = null    // optional inner entry name (default = original CSV filename)
        );

        [Function("SendDatapushEmailZip")]
        public async Task<HttpResponseData> Run(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "datapush/email-zip")] HttpRequestData req)
        {
            var res = req.CreateResponse();
            try
            {
                var payload = await JsonSerializer.DeserializeAsync<MailRequest>(
                    req.Body,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (payload is null)
                    return await Fail(res, HttpStatusCode.BadRequest, "Empty body.");
                if (string.IsNullOrWhiteSpace(payload.to) ||
                    string.IsNullOrWhiteSpace(payload.subject) ||
                    string.IsNullOrWhiteSpace(payload.body))
                    return await Fail(res, HttpStatusCode.BadRequest, "Required fields: to, subject, body.");

                var recipients = SplitRecipients(payload.to);
                if (!payload.attach)
                {
                    await _notificationService.SendEmailAsync(
                        to: recipients.First(),
                        subject: payload.subject!,
                        body: payload.body!,
                        isHtml: true);

                    _log.LogInformation("Sent counts-only email to {To}", payload.to);
                    res.StatusCode = HttpStatusCode.OK;
                    await res.WriteStringAsync("Sent (no attachment).");
                    return res;
                }

                // Attach = true: zip the CSV from blob and send
                if (string.IsNullOrWhiteSpace(payload.blobPath))
                    return await Fail(res, HttpStatusCode.BadRequest, "attach=true requires 'blobPath'.");

                var container = payload.container
                                ?? _config["DataUploadOptions:ContainerName"]
                                ?? throw new InvalidOperationException("Container not provided and DataUploadOptions:ContainerName missing.");

                var (zipBytes, zipName) = await GetZippedBlobAsync(
                    container: container,
                    blobPath: payload.blobPath!,
                    zipNameOverride: payload.zipName,
                    entryNameOverride: payload.entryName
                );

                var attachment = new EmailAttachment(
                    name: zipName,
                    contentType: "application/zip",
                    content: BinaryData.FromBytes(zipBytes));

                await _notificationService.SendEmailWithAttachmentAsync(
                    to: recipients,
                    subject: payload.subject!,
                    htmlBody: payload.body!,                 // reuse as HTML body
                    attachments: new[] { attachment });

                _log.LogInformation("Sent email with ZIP attachment to {To}; {Container}/{BlobPath}",
                    payload.to, container, payload.blobPath);

                res.StatusCode = HttpStatusCode.OK;
                await res.WriteStringAsync("Sent (with ZIP attachment).");
                return res;
            }
            catch (RequestFailedException rfe) when (rfe.Status == 404)
            {
                _log.LogWarning(rfe, "Blob not found.");
                return await Fail(res, HttpStatusCode.NotFound, "Blob not found.");
            }
            catch (RequestFailedException rfe)
            {
                _log.LogError(rfe, "Blob request failed.");
                return await Fail(res, HttpStatusCode.BadRequest, $"Blob error: {rfe.Message}");
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "SendDatapushEmailZip failed.");
                return await Fail(res, HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        private async Task<(byte[] zipBytes, string zipName)> GetZippedBlobAsync(
            string container,
            string blobPath,
            string? zipNameOverride,
            string? entryNameOverride)
        {
            var connStr = _config["DataUploadOptions:ConnectionString"]
                ?? throw new InvalidOperationException("Missing DataUploadOptions:ConnectionString.");

            var blobSvc = new BlobServiceClient(connStr);
            var blob = blobSvc.GetBlobContainerClient(container).GetBlobClient(blobPath);

            // Derive names
            var originalName = blobPath.Split('/', '\\').Last();
            var entryName = string.IsNullOrWhiteSpace(entryNameOverride) ? originalName : entryNameOverride!;
            var zipName = string.IsNullOrWhiteSpace(zipNameOverride)
                            ? $"{System.IO.Path.GetFileNameWithoutExtension(originalName)}.zip"
                            : zipNameOverride!;

            // Stream the blob into a zip entry (in memory)
            using var ms = new MemoryStream();
            using (var archive = new ZipArchive(ms, ZipArchiveMode.Create, leaveOpen: true))
            {
                var entry = archive.CreateEntry(entryName, CompressionLevel.Optimal);
                await using var entryStream = entry.Open();
                await using var blobStream = await blob.OpenReadAsync();
                await blobStream.CopyToAsync(entryStream);
            }

            var zipBytes = ms.ToArray();
            return (zipBytes, zipName);
        }

        private static List<string> SplitRecipients(string csvOrScsv) =>
            csvOrScsv
                .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

        private static async Task<HttpResponseData> Fail(HttpResponseData res, HttpStatusCode code, string msg)
        {
            res.StatusCode = code;
            await res.WriteStringAsync(msg);
            return res;
        }
    }
}
