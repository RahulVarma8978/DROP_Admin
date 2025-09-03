//using CPPA.Application.Common.CQRS;
//using CPPA.Domain.Entities.CpaaAdmin;
//using CPPA.Infrastructure.Messaging;
//using CPPA.SharedKernel.DTOs.DataBrokers;
//using CPPA.SharedKernel.Interfaces;
//using iText.IO.Image;
//using iText.Kernel.Colors;
//using iText.Kernel.Geom;
//using iText.Kernel.Pdf;
//using iText.Layout;
//using iText.Layout.Element;
//using iText.Layout.Properties;
//using MediatR;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.Extensions.Options;
//using Npgsql.Internal;
//using System.Linq.Expressions;
//using System.Text.Json;

//namespace CPPA.DROP.Admin.API.Controllers
//{
//    [ApiController]
//    [Route("api/[controller]")]
//    public class InvoiceController : ControllerBase
//    {
//        private readonly IMediator _mediator;
//        private readonly ICurrentUserService _currentUserService;
//        private readonly ILogger<InvoiceController> _logger;
//        private readonly IMessageBusService _messageBusService;
//        private readonly AzureServiceBusOptions _azureServiceBusOptions;
//        private readonly string _actor;
//        public InvoiceController(IMediator mediator, ICurrentUserService currentUserService, ILogger<InvoiceController> logger, IMessageBusService messageBusService, IOptions<AzureServiceBusOptions> azureServiceBusOptions)
//        {
//            _mediator = mediator;
//            _currentUserService = currentUserService;
//            _logger = logger;
//            _messageBusService = messageBusService;
//            _azureServiceBusOptions = azureServiceBusOptions.Value;
//            _actor = $"{_currentUserService.UserId}:{_currentUserService.UserName}";
//        }


//        [HttpGet("receipt/{id:guid}")]
//        public async Task<IActionResult> GetDropdownData(Guid Id, CancellationToken cancellationToken)
//        {
//            try
//            {

//                Expression<Func<DatabrokerPayment, object>>[] includes =
//             {
//                    e => e.PaymentStatus,
//                    e => e.PaymentType,
//                    e => e.Databroker,
//                    e => e.FinancialYear,

//                };

//                var dbkQuery = new GetEntityByIdQuery<DatabrokerPayment, DatabrokerPaymentDto>(Id, includes);
//                var result = await _mediator.Send(dbkQuery, cancellationToken);

//                var dbQueryDataBroker = new GetEntityByIdQuery<CPPA.Domain.Entities.CpaaAdmin.DataBroker, DataBrokerReadDto>(result.DatabrokerId);
//                var databrokerResult = await _mediator.Send(dbQueryDataBroker, cancellationToken);

//                string addressLine =string.Empty;
//                if (!string.IsNullOrWhiteSpace(databrokerResult?.Address))
//                {
//                    using JsonDocument doc = JsonDocument.Parse(databrokerResult?.Address);
//                    addressLine = string.Join(", ",
//                       doc.RootElement.EnumerateObject()
//                           .Select(prop => prop.Value.GetString())
//                   );
//                }

//                var pdfBytes = GenerateInvoice(new InvoiceRequestDto
//                {
//                    AmountDue = Convert.ToDecimal(result.Amount),
//                    BusinessAddress = addressLine,
//                    BusinessName = databrokerResult?.BusinessName,
//                    BusinessWebsite = databrokerResult?.PrimaryWebSite,
//                    ContactEmail = databrokerResult?.PointOfContactEmailAddress,
//                    DueDate = result.FinancialYear.DueDate,
//                    InvoiceDate = result.PaymentDate
//                });


//                await _messageBusService.PublishAsync(
//                    message: $"DropdownFetched|{_actor}",
//                    payload: new LookUpCodeDto(),
//                    topicName: _azureServiceBusOptions.TopicName);

//                return File(pdfBytes, "application/pdf", "Invoice.pdf");

//            }
//            catch (Exception ex)
//            {
//                _logger.LogError($"DropdownFetched Get failed: {ex.Message}");
//                return BadRequest(new { errorMessage = ex.Message });
//            }
//        }


//        private byte[] GenerateInvoice(InvoiceRequestDto request)
//        {
//            using var ms = new MemoryStream();
//            var writer = new PdfWriter(ms);
//            var pdf = new PdfDocument(writer);
//            var doc = new Document(pdf, PageSize.A4);

//            doc.SetMargins(30, 30, 30, 30);




//            string logoPath = Directory.GetCurrentDirectory() + "\\Images\\CPPAlogo.png";
//            if (System.IO.File.Exists(logoPath))
//            {
//                var logoData = ImageDataFactory.Create(logoPath);
//                var logo = new Image(logoData).ScaleAbsolute(200, 100).SetHorizontalAlignment(HorizontalAlignment.LEFT);
//                doc.Add(logo);
//            }

//            // Title
//            doc.Add(new Paragraph("INVOICE")
//                .SetFontSize(22)
//                .SimulateBold()
//                .SetTextAlignment(TextAlignment.CENTER)
//                .SetMarginBottom(20));

//            // Header Info
//            doc.Add(new Paragraph("State of California\nCalifornia Privacy Protection Agency\nDivision of Administration")
//                .SetFontSize(12)
//                .SimulateBold()
//                .SetMarginBottom(10));

//            doc.Add(new Paragraph("Data Broker Registry Program\n400 R Street, Suite 350\nSacramento, CA 95811\ndatabrokers@cppa.ca.gov")
//                .SetFontSize(10)
//                .SetMarginBottom(15));

//            // Invoice Meta Table
//            var invoiceMetaTable = new Table(2).UseAllAvailableWidth();
//            invoiceMetaTable.AddCell(CreateCell("Invoice Date:"));
//            invoiceMetaTable.AddCell(CreateCell(request.InvoiceDate.ToString("MMMM dd, yyyy")));
//            invoiceMetaTable.AddCell(CreateCell("Due Date:"));
//            invoiceMetaTable.AddCell(CreateCell(request.DueDate.ToString("MMMM dd, yyyy")));
//            doc.Add(invoiceMetaTable.SetMarginBottom(20));

//            // Broker Info
//            doc.Add(new Paragraph("Broker Registration Information").SimulateBold().SetFontSize(12).SetMarginBottom(10));

//            var brokerTable = new Table(2).UseAllAvailableWidth();
//            brokerTable.AddCell(CreateCell("Business Name:"));
//            brokerTable.AddCell(CreateCell(request.BusinessName ?? string.Empty));
//            brokerTable.AddCell(CreateCell("Business Address:"));
//            brokerTable.AddCell(CreateCell(request.BusinessAddress ?? string.Empty));
//            brokerTable.AddCell(CreateCell("Business Website:"));
//            brokerTable.AddCell(CreateCell(request.BusinessWebsite ?? string.Empty));
//            brokerTable.AddCell(CreateCell("Contact Email:"));
//            brokerTable.AddCell(CreateCell(request.ContactEmail ?? string.Empty));
//            doc.Add(brokerTable.SetMarginBottom(20));

//            // Description Table
//            doc.Add(new Paragraph("Fee Details").SimulateBold().SetFontSize(12).SetMarginBottom(5));

//            var table = new Table(new float[] { 4, 1 }).UseAllAvailableWidth();
//            table.AddHeaderCell(CreateHeader("Description"));
//            table.AddHeaderCell(CreateHeader("Price"));
//            table.AddCell(CreateCell("2025 Data Broker Initial Registration Fee"));
//            table.AddCell(CreateCell($"${request.AmountDue:0.00}"));
//            doc.Add(table.SetMarginBottom(20));

//            // Total Amount
//            var totalTable = new Table(2).UseAllAvailableWidth();
//            totalTable.AddCell(CreateCell("Amount Due:", bold: true));
//            totalTable.AddCell(CreateCell($"${request.AmountDue:0.00}", bold: true));
//            doc.Add(totalTable.SetMarginBottom(20));

//            // Footer
//            doc.Add(new Paragraph("Registration is complete on the date the check ($6,600.00) and invoice are postmarked to the Agency, contingent on funds being successfully deposited.")
//                .SetFontSize(9)
//                .SetBackgroundColor(ColorConstants.LIGHT_GRAY)
//                .SetPadding(10));

//            doc.Close();
//            return ms.ToArray();
//        }

//        private Cell CreateCell(string text, bool bold = false)
//        {
//            var cell = new Cell().Add(new Paragraph(text));
//            if (bold) cell.SimulateBold();
//            cell.SetPadding(5);
//            return cell;
//        }

//        private Cell CreateHeader(string text)
//        {
//            return new Cell().Add(new Paragraph(text).SimulateBold()).SetBackgroundColor(ColorConstants.LIGHT_GRAY).SetPadding(5);
//        }

//    }
//}
using CPPA.Application.Common.CQRS;
using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.Infrastructure.Messaging;
using CPPA.SharedKernel.DTOs.DataBrokers;
using CPPA.SharedKernel.Interfaces;
using iText.Html2pdf;
using iText.IO.Image;
using iText.Kernel.Colors;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Npgsql.Internal;
using System.Linq.Expressions;
using System.Text.Json;

namespace CPPA.DROP.Admin.API.Controllers
{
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

                var pdfBytes = GenerateInvoicePdf(new InvoiceRequestDto
                {
                    AmountDue = Convert.ToDecimal(result.Amount),
                    BusinessAddress = addressLine,
                    BusinessName = databrokerResult?.BusinessName,
                    BusinessWebsite = databrokerResult?.PrimaryWebSite,
                    ContactEmail = databrokerResult?.PointOfContactEmailAddress,
                    DueDate = result.FinancialYear.DueDate,
                    InvoiceDate = result.PaymentDate,
                    City = city,
                    State = state,
                    Zip = zip
                });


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


        public byte[] GenerateInvoicePdf(InvoiceRequestDto invoice)
        {
            // Load HTML template
            string htmlTemplate =System.IO.File.ReadAllText("HtmlTemplate\\Invoice.html");

            // Replace placeholders with actual values
            string htmlContent = htmlTemplate
                .Replace("{{BusinessName}}", invoice.BusinessName)
                .Replace("{{BusinessAddress}}", invoice.BusinessAddress)
                .Replace("{{BusinessWebsite}}", invoice.BusinessWebsite)
                .Replace("{{ContactEmail}}", invoice.ContactEmail)
                .Replace("{{InvoiceDate}}", invoice.InvoiceDate.ToString("MM/dd/yyyy"))
                .Replace("{{DueDate}}", invoice.DueDate.ToString("MMMM dd yyyy"))
                .Replace("{{AmountDue}}", invoice.AmountDue.ToString())
                .Replace("{{City}}", invoice.City)
                .Replace("{{State}}", invoice.State)
                .Replace("{{Zip}}", invoice.Zip);

            // Convert to PDF in memory and return byte[]
            using (var memoryStream = new MemoryStream())
            {
                var writer = new PdfWriter(memoryStream);
                var pdf = new PdfDocument(writer);
                var document = new iText.Layout.Document(pdf, iText.Kernel.Geom.PageSize.LETTER);

                var properties = new ConverterProperties();
                HtmlConverter.ConvertToPdf(htmlContent, pdf, properties);

                document.Close();
                return memoryStream.ToArray();
            }

        }


    }
}
