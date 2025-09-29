using CPPA.Application.Common.CQRS;
using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.Infrastructure.Messaging;
using CPPA.SharedKernel.DTOs.DataBrokers;
using CPPA.SharedKernel.Interfaces;
using iText.Html2pdf;
using iText.Kernel.Pdf;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Globalization;
using System.Linq.Expressions;

namespace CPPA.DROP.DataBroker.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class InvoiceController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<InvoiceController> _logger;
        private readonly IMessageBusService _messageBusService;
        private readonly AzureServiceBusOptions _azureServiceBusOptions;
        private readonly string _actor;
        public InvoiceController(IMediator mediator, ICurrentUserService currentUserService, ILogger<InvoiceController> logger, IMessageBusService messageBusService, IOptions<AzureServiceBusOptions> azureServiceBusOptions)
        {
            _mediator = mediator;
            _currentUserService = currentUserService;
            _logger = logger;
            _messageBusService = messageBusService;
            _azureServiceBusOptions = azureServiceBusOptions.Value;
            _actor = $"{_currentUserService.UserId}:{_currentUserService.UserName}";
        }


        [HttpGet("receipt/{id:guid}")]
        public async Task<IActionResult> GetDropdownData(Guid Id, CancellationToken cancellationToken)
        {
            _logger.LogInformation("DataBroker API - GetDropdownData - Started");

            try
            {

                Expression<Func<DatabrokerPayment, object>>[] includes =
             {
                    e => e.PaymentStatus,
                    e => e.PaymentType,
                    e => e.Databroker,
                    e => e.FinancialYear,

                };

                var dbkQuery = new GetEntityByIdQuery<DatabrokerPayment, DatabrokerPaymentDto>(Id, includes);
                var result = await _mediator.Send(dbkQuery, cancellationToken);

                var dbQueryDataBroker = new GetEntityByIdQuery<CPPA.Domain.Entities.CpaaAdmin.DataBroker, DataBrokerReadDto>(result.DatabrokerId);
                var databrokerResult = await _mediator.Send(dbQueryDataBroker, cancellationToken);

                string addressLine = string.Empty;
                string city = string.Empty;
                string state = string.Empty;
                string zip = string.Empty;

                if (!string.IsNullOrWhiteSpace(databrokerResult?.Address))
                {
                    var address = System.Text.Json.JsonSerializer.Deserialize<AddressDto>(databrokerResult.Address);
                    city = address?.City;
                    state = address?.State;
                    addressLine = address?.Street;
                    zip = address?.ZipCode;
                }
                _logger.LogInformation("DataBroker API - pdfBytes - Started");
                var pdfBytes = GenerateInvoicePdf(new InvoiceRequestDto
                {
                    AmountDue = Convert.ToDecimal(result.Amount),
                   // AmountDue = Convert.ToDecimal(result.Amount?.ToString("C", new CultureInfo("en-US"))),
                    BusinessAddress = addressLine,
                    BusinessName = databrokerResult?.BusinessName,
                    BusinessWebsite = "",
                    ContactEmail = databrokerResult?.PointOfContactEmailAddress,
                    DueDate = result.FinancialYear.DueDate,
                    InvoiceDate = result.PaymentDate,
                    City = city,
                    State = state,
                    Zip = zip
                });
                _logger.LogInformation("DataBroker API - pdfBytes - End");
                
                await _messageBusService.PublishAsync(
                    message: $"DropdownFetched|{_actor}",
                    payload: new LookUpCodeDto(),
                    topicName: _azureServiceBusOptions.TopicName);

                return File(pdfBytes, "application/pdf", "Invoice.pdf");

            }
            catch (Exception ex)
            {
                _logger.LogError($"DropdownFetched Get failed: {ex.Message}");
                return BadRequest(new { errorMessage = ex.Message });
            }
        }

        private byte[] GenerateInvoicePdf(InvoiceRequestDto invoice)
        {
            
                // Load HTML template
                _logger.LogInformation("DataBroker API - GenerateInvoicePdf - Started");
            //string htmlTemplate = System.IO.File.ReadAllText("HtmlTemplate\\Invoice.html");
            var templatePath = Path.Combine(AppContext.BaseDirectory, "HtmlTemplate", "Invoice.html");
            string htmlTemplate = System.IO.File.ReadAllText(templatePath);

            // Replace placeholders with actual values
            string htmlContent = htmlTemplate
                    .Replace("{{BusinessName}}", invoice.BusinessName)
                    .Replace("{{BusinessAddress}}", invoice.BusinessAddress)
                    .Replace("{{BusinessWebsite}}", invoice.BusinessWebsite)
                    .Replace("{{ContactEmail}}", invoice.ContactEmail)
                    .Replace("{{InvoiceDate}}", invoice.InvoiceDate.ToString("MM/dd/yyyy"))
                    .Replace("{{DueDate}}", invoice.DueDate.ToString("MMMM dd yyyy"))
                    .Replace("{{AmountDue}}", string.Join("", invoice.AmountDue.ToString("$#,##0.00").Skip(1))) 
                    .Replace("{{City}}", invoice.City)
                    .Replace("{{State}}", invoice.State)
                    .Replace("{{Zip}}", invoice.Zip);

                // Convert to PDF in memory and return byte[]
                // _logger.LogError($"DropdownFetched Get failed: {ex.Message}");
                _logger.LogInformation(htmlContent);
                using (var memoryStream = new MemoryStream())
                {
                    var writer = new PdfWriter(memoryStream);
                    var pdf = new PdfDocument(writer);
                    var document = new iText.Layout.Document(pdf, iText.Kernel.Geom.PageSize.LETTER);

                    var properties = new ConverterProperties();
                    HtmlConverter.ConvertToPdf(htmlContent, pdf, properties);

                    document.Close();
                _logger.LogInformation("DataBroker API - GenerateInvoicePdf - End");
                return memoryStream.ToArray();
                }
        }



    }
}
