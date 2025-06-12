using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.SharedKernel.DTOs.DataBrokers
{
    public class EmailTemplateFormatter
    {
        private readonly string _htmlHeader = @"
            <html>
            <head>
                <style>
                    body {
                        font-family: Arial, sans-serif;
                        background-color: #f4f4f4;
                        color: #333;
                    }
                    .email-container {
                        max-width: 600px;
                        margin: 20px auto;
                        background: #ffffff;
                        padding: 20px;
                        border-radius: 8px;
                        box-shadow: 0 2px 8px rgba(0,0,0,0.1);
                    }
                </style>
            </head>
            <body>
            <div class='email-container'>";

        private readonly string _htmlFooter = @"
                <p style='font-size: 12px; color: #999;'>This is an automated message. Please do not reply to this email.</p>
            </div>
            </body>
            </html>";

        private readonly string _subjectTemplate;
        private readonly string _bodyTemplate;

        public EmailTemplateFormatter(string subjectTemplate, string bodyTemplate)
        {
            _subjectTemplate = subjectTemplate;
            _bodyTemplate = bodyTemplate;
        }

        public string FormatSubject(Dictionary<string, string> placeholders)
        {
            return ReplacePlaceholders(_subjectTemplate, placeholders);
        }

        public string FormatBody(Dictionary<string, string> placeholders)
        {
            var bodyContent = ReplacePlaceholders(_bodyTemplate, placeholders);
            return $"{_htmlHeader}{bodyContent}{_htmlFooter}";
        }

        private string ReplacePlaceholders(string template, Dictionary<string, string> placeholders)
        {
            if (placeholders == null || string.IsNullOrWhiteSpace(template))
                return template;

            foreach (var placeholder in placeholders)
            {
                template = template.Replace($"{{{{{placeholder.Key}}}}}", placeholder.Value);
            }

            return template;
        }
    }

}
