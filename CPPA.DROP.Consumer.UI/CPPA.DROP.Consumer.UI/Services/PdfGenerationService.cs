using iText.Kernel.Pdf;
using iText.Layout;
using Document=iText.Layout.Document;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.IO.Font.Constants;
using CPPA.SharedKernel.DTOs.Consumers;
using CPPA.Domain.Entities.Consumer;
using System.Text;
using System.Reflection.Metadata;

namespace CPPA.DROP.Consumer.UI.Services
{
    public class PdfGenerationService
    {
        public async Task<byte[]> GenerateDropRequestPdfAsync(ConsumerIdentityFormDto consumerData, Guid requestId)
        {
            try
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    PdfWriter writer = new PdfWriter(ms);
                    PdfDocument pdf = new PdfDocument(writer);
                    Document document = new Document(pdf);

                    // Add header
                    AddHeader(document, requestId);

                    // Add confirmation message
                    AddConfirmationMessage(document);

                    // Add DROP ID section
                    AddDropIdSection(document, requestId);

                    // Add what's next section
                    AddWhatsNextSection(document);

                    // Add footer
                    AddFooter(document);

                    document.Close();
                    return ms.ToArray();
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to generate PDF: {ex.Message}", ex);
            }
        }

        private void AddHeader(Document document, Guid requestId)
        {
            // Title
            Paragraph title = new Paragraph("Deletion request submitted")
                .SetFontSize(24)
                .SetBold()
                .SetTextAlignment(TextAlignment.CENTER)
                .SetMarginBottom(20);
            document.Add(title);

            // Date
            Paragraph datePara = new Paragraph($"Date: {DateTime.Now.ToString("MMMM dd, yyyy")}")
                .SetFontSize(12)
                .SetTextAlignment(TextAlignment.CENTER)
                .SetMarginBottom(30);
            document.Add(datePara);
        }

        private void AddConfirmationMessage(Document document)
        {
            Paragraph confirmationText = new Paragraph("You successfully submitted a request to delete your data.")
                .SetFontSize(16)
                .SetBold()
                .SetTextAlignment(TextAlignment.CENTER)
                .SetMarginBottom(30);
            document.Add(confirmationText);
        }

        private void AddDropIdSection(Document document, Guid requestId)
        {
            // DROP ID
            Paragraph dropIdPara = new Paragraph($"Your DROP ID is {requestId.ToString("N").ToUpperInvariant()}")
                .SetFontSize(14)
                .SetBold()
                .SetMarginBottom(10);
            document.Add(dropIdPara);

            // Instructions
            Paragraph instructionsPara = new Paragraph("You can use this ID to check your DROP status. Be sure to keep this number.")
                .SetFontSize(12)
                .SetMarginBottom(30);
            document.Add(instructionsPara);
        }

        private void AddWhatsNextSection(Document document)
        {
            // Section title
            Paragraph sectionTitle = new Paragraph("What's next?")
                .SetFontSize(18)
                .SetBold()
                .SetMarginBottom(15);
            document.Add(sectionTitle);

            // Subtitle
            Paragraph subtitle = new Paragraph("After you submit your request, here's what happens:")
                .SetFontSize(12)
                .SetMarginBottom(15);
            document.Add(subtitle);

            // List of next steps
            List nextStepsList = new List();
            nextStepsList.Add(new ListItem("Data brokers process your deletion request within 45 days, beginning August 1, 2026."));
            nextStepsList.Add(new ListItem("You can check your DROP status to see if your data was deleted."));
            nextStepsList.Add(new ListItem("You can add more information about yourself anytime. New data can take up to 90 days to process."));
            nextStepsList.Add(new ListItem("You can review the DROP website for resources."));
            document.Add(nextStepsList);

            document.Add(new Paragraph("").SetMarginBottom(30));
        }

        private void AddFooter(Document document)
        {
            // Important Information
            Paragraph importantInfo = new Paragraph("Important Information:")
                .SetFontSize(14)
                .SetBold()
                .SetMarginBottom(10);
            document.Add(importantInfo);

            List importantList = new List();
            importantList.Add(new ListItem("Keep this confirmation for your records."));
            importantList.Add(new ListItem("You can add more information about yourself anytime."));
            importantList.Add(new ListItem("New data can take up to 90 days to process."));
            document.Add(importantList);

            document.Add(new Paragraph("").SetMarginBottom(20));

            // Contact Information
            Paragraph contactInfo = new Paragraph("For questions or assistance, please visit the DROP website or contact the California Privacy Protection Agency.")
                .SetFontSize(10)
                .SetItalic()
                .SetTextAlignment(TextAlignment.CENTER);
            document.Add(contactInfo);
        }
    }
}