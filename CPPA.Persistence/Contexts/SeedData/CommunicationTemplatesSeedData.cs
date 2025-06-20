using CPPA.Domain.Entities.CpaaAdmin;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.Persistence.Contexts.SeedData
{
    public class CommunicationTemplatesSeedData
    {
        public static void Seed(EntityTypeBuilder<CommunicationTemplate> builder)
        {
            builder.HasData(
                new CommunicationTemplate
                {
                    Id = Guid.Parse("1a2b3c4d-5877-4686-a44e-bb3e3624cdf7"),
                    TemplateName = "Account creation request received",
                    Subject = "DROP Account Request Received",
                    Body = @"<html>
                      <body style='font-family: Arial, sans-serif; color: #333;'>
                        <p>Dear <strong>{{OrganizationName}}</strong>,</p>
                        <p>This is to confirm your request to create a Data Broker account within the 
                        <strong>California Delete Request and Opt-out Platform</strong> (also known as '<strong>DROP</strong>') has been received.
                        Your account request is now pending review and approval. Once your account is approved, you will receive a separate email providing instructions on how to activate and start using your account.</p>
                        <h3>Important Reminders:</h3>
                        <ul>
                          <li>If your business <u>operated</u> as a data broker for any <u>period of time</u> in {{Year}}, you must use your DROP Data Broker account to complete and submit your registration form and pay your registration fee no later than 
                          <strong>{{DueDate}}</strong>. Data brokers that pay a registration fee in 2026 are not required to pay the first-time access fee for using DROP to process consumer deletion requests.</li>
                          <li>Beginning <strong>{{StartDate}}</strong>, all businesses operating as data brokers will need to begin accessing DROP at least once every 45 days to process consumer deletion requests. 
                          If your business did not operate as a data broker in {{Year}} and you did not register, you will need to pay a first-time access fee and complete your account activation to receive and process consumer deletion requests in compliance with state law.</li>
                        </ul>
                      </body>
                    </html>",
                    StatusCodeId = Guid.Parse("5911ada3-5877-4686-a44e-bb3e3624cdf7"),
                    IsActive = true,
                    CreatedBy = "System",
                    CreatedAt = DateTime.Parse("2025-05-22T06:25:39.797"),
                    UpdatedBy = "System",
                    UpdatedAt = DateTime.Parse("2025-06-03T21:01:45.830"),
                    RowVersion = BitConverter.GetBytes(1L)
                },
                new CommunicationTemplate
                {
                    Id = Guid.Parse("2b3c4d5e-5877-4686-a44e-bb3e3624cdf7"),
                    TemplateName = "Welcome Email After Account Creation is Approved, with Registration Link",
                    Subject = "Welcome to the DROP Data Broker Portal – Action Needed",
                    Body = @"<html> 
                      <head>     
                        <meta charset='UTF-8'>     
                        <title>Welcome to the DROP Data Broker Portal – Action Needed</title> 
                      </head> 
                      <body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>     
                        <p>Dear {{OrganizationName}},</p>     
                        <p>Welcome to the California Privacy Protection Agency's DROP Data Broker Portal, your gateway to registering your business and processing consumer data deletion requests in compliance with California law and regulations. Your account is not yet activated. <a href='{{ActivationInstructionsLink}}' target='_blank'>In order to activate your account</a>, take one of the following actions based on the activities of your business:</p>     
                        <p><strong>If you are a business that operated as a data broker in {{Year}}</strong>, please complete your annual registration no later than January 31, <strong>{{NextYear}}</strong> by clicking the link below:</p>     
                        <p><a href='{{RegistrationLink}}' target='_blank'>Complete Annual Registration</a></p>     
                        <p><strong>If you are a business that did <em>not</em> operate as a data broker in {{Year}} but you plan to start operating as a data broker in {{NextYear}}</strong>, please pay your first-time access fee and follow the account activation instructions by clicking the link below:</p>     
                        <p><a href='{{AccessFeeLink}}' target='_blank'>Pay Access Fee & Activate Account</a></p>     
                        <p>Thank you for your partnership in protecting consumer data.</p>     
                        <p>Sincerely,<br>California Privacy Protection Agency<br>Data Broker Unit</p> 
                      </body> 
                    </html>",
                    StatusCodeId = Guid.Parse("5911ada3-5877-4686-a44e-bb3e3624cdf7"),
                    IsActive = true,
                    CreatedBy = "System",
                    CreatedAt = DateTime.Parse("2025-05-27T00:00:00.000"),
                    RowVersion = BitConverter.GetBytes(1L)
                },
                new CommunicationTemplate
                {
                    Id = Guid.Parse("3c4d5e6f-5877-4686-a44e-bb3e3624cdf7"),
                    TemplateName = "Annual Registration Complete – Payment Receipt Included",
                    Subject = "Email After Completing Annual Registration + Payment Receipt",
                    Body = @"<html>
                      <head>
                          <meta charset='UTF-8'>
                          <title>Annual Registration Complete – Payment Receipt Included</title>
                      </head>
                      <body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>
                          <p>Dear {{OrganizationName}},</p>
                          <p>Thank you for completing your {{NextYear}} registration with the California Privacy Protection Agency. Below is your payment receipt.</p>
                          <p><strong>Payment Receipt</strong></p>
                          <p>Transaction ID: {{TransactionID}}<br>
                             Amount Paid: ${{AmountPaid}}<br>
                             Payment Date: {{PaymentDate}}</p>
                          <p><strong>Important Reminders:</strong></p>
                          <ul>
                              <li>Beginning August 1, {{NextYear}}, all businesses operating as data brokers will need to begin accessing DROP at least once every 45 days to process consumer deletion requests.</li>
                              <li>If you intend to process consumer deletion requests using the DROP Application Programming Interface (API), it is recommended that you integrate and test the DROP API before August to ensure your business can timely process consumer deletion requests. Failure to process consumer deletion requests at least once every 45 days may result in administrative fines of $200 a day per unprocessed consumer deletion request.</li>
                          </ul>
                          <p>Sincerely,<br>California Privacy Protection Agency<br>Data Broker Unit</p>
                      </body>
                    </html>",
                    StatusCodeId = Guid.Parse("5911ada3-5877-4686-a44e-bb3e3624cdf7"),
                    IsActive = true,
                    CreatedBy = "System",
                    CreatedAt = DateTime.Parse("2025-06-02T19:39:23.663"),
                    RowVersion = BitConverter.GetBytes(1L)
                },
                new CommunicationTemplate
                {
                    Id = Guid.Parse("4d5e6f7a-5877-4686-a44e-bb3e3624cdf7"),
                    TemplateName = "Reminder Emails for Registration Period Opening",
                    Subject = "CPPA Data Broker Registration Now Open - Action Needed",
                    Body = @"<html>
                      <head>
                          <meta charset='UTF-8'>
                          <title>CPPA Data Broker Registration Now Open - Action Needed</title>
                      </head>
                      <body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>
                          <p>Dear {{OrganizationName}},</p>
                          <p>You are receiving this email because you have an active DROP account.</p>
                          <p><strong>THE {{NextYear}} DATA BROKER REGISTRATION IS NOW OPEN.</strong></p>
                          <p>If you are a business that operated as a data broker for any period of time in {{Year}}, you must use your DROP Data Broker account to complete your registration form and pay your registration fee ($6,600 plus a 2.99% associated third party processing fee) no later than January 31, {{NextYear}}. You may register by clicking the link below:</p>
                          <p><a href='{{RegistrationLink}}' target='_blank'>Complete Annual Registration</a></p>
                          <p>If you fail to register by the January 31, {{NextYear}} statutory deadline, you may be liable for administrative fines for each day that your registration is delinquent, as well as costs in an administrative action or investigation brought by the California Privacy Protection Agency. Registration is complete when the registration form is submitted and the annual registration fee is paid.</p>
                          <p>If you have any questions or require support, please contact us at: <a href='mailto:DROPSupport@cppa.ca.gov'>DROPSupport@cppa.ca.gov</a>.</p>
                          <p>Sincerely,<br>California Privacy Protection Agency<br>Data Broker Unit</p>
                      </body>
                    </html>",
                    StatusCodeId = Guid.Parse("5911ada3-5877-4686-a44e-bb3e3624cdf7"),
                    IsActive = true,
                    CreatedBy = "System",
                    CreatedAt = DateTime.Parse("2025-06-02T20:16:11.230"),
                    RowVersion = BitConverter.GetBytes(1L)
                },
                new CommunicationTemplate
                {
                    Id = Guid.Parse("5e6f7a8b-5877-4686-a44e-bb3e3624cdf7"),
                    TemplateName = "15-Day Reminder",
                    Subject = "15 Days Left to Complete Your {{NextYear}} Data Broker Registration",
                    Body = @"<html>
                      <head>
                          <meta charset='UTF-8'>
                          <title>15 Days Left to Complete Your {{NextYear}} Data Broker Registration</title>
                      </head>
                      <body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>
                          <p>Dear {{OrganizationName}},</p>
                          <p>There are 15 days left to complete your data broker registration for {{NextYear}}.</p>
                          <p>If you are a business that operated as a data broker for any period of time in {{Year}}, you must use your DROP Data Broker account to complete your registration form and pay your registration fee ($6,600 plus a 2.99 percent associated third-party processing fee) no later than January 31, {{NextYear}}. You may register by clicking the link below:</p>
                          <p><a href='{{RegistrationLink}}' target='_blank'>Complete Annual Registration</a></p>
                          <p>If you fail to register by the January 31, {{NextYear}} statutory deadline, you may be liable for administrative fines for each day that your registration is delinquent as well as costs in an administrative action or investigation brought by the California Privacy Protection Agency. Registration is complete when the registration form is submitted and the annual registration fee is paid.</p>
                          <p>Sincerely,<br>California Privacy Protection Agency<br>Data Broker Unit</p>
                      </body>
                    </html>",
                    StatusCodeId = Guid.Parse("5911ada3-5877-4686-a44e-bb3e3624cdf7"),
                    IsActive = true,
                    CreatedBy = "System",
                    CreatedAt = DateTime.Parse("2025-06-02T20:39:27.763"),
                    RowVersion = BitConverter.GetBytes(1L)
                },
                new CommunicationTemplate
                {
                    Id = Guid.Parse("6f7a8b9c-5877-4686-a44e-bb3e3624cdf7"),
                    TemplateName = "One-Day Reminder",
                    Subject = "Final Reminder: Complete Your {{NextYear}} Data Broker Registration",
                    Body = @"<html>
                      <head>
                          <meta charset='UTF-8'>
                          <title>Final Reminder: Complete Your {{NextYear}} Data Broker Registration</title>
                      </head>
                      <body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>
                          <p>Dear {{OrganizationName}},</p>
                          <p>This is your final reminder to complete your data broker registration for {{NextYear}}. The deadline is tomorrow, January 31, {{NextYear}}.</p>
                          <p>If you are a business that operated as a data broker for any period of time in {{Year}}, you must use your DROP Data Broker account to complete your registration form and pay your registration fee ($6,600 plus a 2.99 percent associated third-party processing fee) no later than January 31, {{NextYear}}. You may register by clicking the link below:</p>
                          <p><a href='{{RegistrationLink}}' target='_blank'>Complete Annual Registration</a></p>
                          <p>Failure to register by the deadline may result in administrative fines for each day that your registration is delinquent as well as costs in an administrative action or investigation brought by the California Privacy Protection Agency.</p>
                          <p>Sincerely,<br>California Privacy Protection Agency<br>Data Broker Unit</p>
                      </body>
                    </html>",
                    StatusCodeId = Guid.Parse("5911ada3-5877-4686-a44e-bb3e3624cdf7"),
                    IsActive = true,
                    CreatedBy = "System",
                    CreatedAt = DateTime.Parse("2025-06-02T20:45:00.000"),
                    RowVersion = BitConverter.GetBytes(1L)
                },
                new CommunicationTemplate
                {
                    Id = Guid.Parse("7a8b9cad-5877-4686-a44e-bb3e3624cdf7"),
                    TemplateName = "Late Registration Notice",
                    Subject = "Late Registration Notice for {{OrganizationName}}",
                    Body = @"<html>
                      <head>
                          <meta charset='UTF-8'>
                          <title>Late Registration Notice for {{OrganizationName}}</title>
                      </head>
                      <body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>
                          <p>Dear {{OrganizationName}},</p>
                          <p>Our records indicate that you have not yet completed your {{NextYear}} data broker registration, which was due on January 31, {{NextYear}}.</p>
                          <p>Please complete your registration immediately to avoid additional penalties. Late registrations are subject to a penalty of $100 per day, beginning February 1, {{NextYear}}.</p>
                          <p>You may register by clicking the link below:</p>
                          <p><a href='{{RegistrationLink}}' target='_blank'>Complete Annual Registration</a></p>
                          <p>If you believe this notice was sent in error, or if you have any questions, please contact us immediately at <a href='mailto:DROPSupport@cppa.ca.gov'>DROPSupport@cppa.ca.gov</a>.</p>
                          <p>Sincerely,<br>California Privacy Protection Agency<br>Data Broker Unit</p>
                      </body>
                    </html>",
                    StatusCodeId = Guid.Parse("5911ada3-5877-4686-a44e-bb3e3624cdf7"),
                    IsActive = true,
                    CreatedBy = "System",
                    CreatedAt = DateTime.Parse("2025-06-02T20:50:00.000"),
                    RowVersion = BitConverter.GetBytes(1L)
                },
                new CommunicationTemplate
                {
                    Id = Guid.Parse("8b9cadef-5877-4686-a44e-bb3e3624cdf7"),
                    TemplateName = "Account Restriction Notice",
                    Subject = "Account Restriction Notice for {{OrganizationName}}",
                    Body = @"<html>
                      <head>
                          <meta charset='UTF-8'>
                          <title>Account Restriction Notice for {{OrganizationName}}</title>
                      </head>
                      <body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>
                          <p>Dear {{OrganizationName}},</p>
                          <p>Our records indicate that you have not completed your {{NextYear}} data broker registration by the January 31, {{NextYear}} deadline.</p>
                          <p>As a result, your DROP account has been restricted. You will not be able to process consumer deletion requests until you complete your registration and pay all applicable fees and penalties.</p>
                          <p>To restore full access to your account, please complete your registration immediately by clicking the link below:</p>
                          <p><a href='{{RegistrationLink}}' target='_blank'>Complete Annual Registration</a></p>
                          <p>If you believe this notice was sent in error, or if you have any questions, please contact us immediately at <a href='mailto:DROPSupport@cppa.ca.gov'>DROPSupport@cppa.ca.gov</a>.</p>
                          <p>Sincerely,<br>California Privacy Protection Agency<br>Data Broker Unit</p>
                      </body>
                    </html>",
                    StatusCodeId = Guid.Parse("5911ada3-5877-4686-a44e-bb3e3624cdf7"),
                    IsActive = true,
                    CreatedBy = "System",
                    CreatedAt = DateTime.Parse("2025-06-02T20:55:00.000"),
                    RowVersion = BitConverter.GetBytes(1L)
                },
                new CommunicationTemplate
                {
                    Id = Guid.Parse("9cadef01-5877-4686-a44e-bb3e3624cdf7"),
                    TemplateName = "Account Reinstatement Notice",
                    Subject = "Account Reinstatement Confirmation for {{OrganizationName}}",
                    Body = @"<html>
                      <head>
                          <meta charset='UTF-8'>
                          <title>Account Reinstatement Confirmation for {{OrganizationName}}</title>
                      </head>
                      <body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>
                          <p>Dear {{OrganizationName}},</p>
                          <p>We are pleased to inform you that your DROP account has been reinstated following your completion of the {{NextYear}} data broker registration and payment of all applicable fees.</p>
                          <p>You may now access all features of the DROP system, including processing consumer deletion requests.</p>
                          <p>If you have any questions or need assistance, please contact us at <a href='mailto:DROPSupport@cppa.ca.gov'>DROPSupport@cppa.ca.gov</a>.</p>
                          <p>Sincerely,<br>California Privacy Protection Agency<br>Data Broker Unit</p>
                      </body>
                    </html>",
                    StatusCodeId = Guid.Parse("5911ada3-5877-4686-a44e-bb3e3624cdf7"),
                    IsActive = true,
                    CreatedBy = "System",
                    CreatedAt = DateTime.Parse("2025-06-02T21:00:00.000"),
                    RowVersion = BitConverter.GetBytes(1L)
                }
            );
        }
    }

}
