using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CPPA.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class may24 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ParentDatabrokerId",
                schema: "dbo",
                table: "DataBrokers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RegistrationDate",
                schema: "dbo",
                table: "DataBrokers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CppaUsers",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    RoleName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    StatusCodeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CppaUsers", x => x.id);
                    table.ForeignKey(
                        name: "FK_CppaUsers_LookUpCode_StatusCodeId",
                        column: x => x.StatusCodeId,
                        principalSchema: "dbo",
                        principalTable: "LookUpCode",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "CommunicationTemplates",
                columns: new[] { "id", "Body", "CreatedAt", "CreatedBy", "IsActive", "RowVersion", "StatusCodeId", "Subject", "TemplateName", "UpdatedAt", "UpdatedBy" },
                values: new object[,]
                {
                    { new Guid("1a2b3c4d-5877-4686-a44e-bb3e3624cdf7"), "<html>\r\n                      <body style='font-family: Arial, sans-serif; color: #333;'>\r\n                        <p>Dear <strong>{{OrganizationName}}</strong>,</p>\r\n                        <p>This is to confirm your request to create a Data Broker account within the \r\n                        <strong>California Delete Request and Opt-out Platform</strong> (also known as '<strong>DROP</strong>') has been received.\r\n                        Your account request is now pending review and approval. Once your account is approved, you will receive a separate email providing instructions on how to activate and start using your account.</p>\r\n                        <h3>Important Reminders:</h3>\r\n                        <ul>\r\n                          <li>If your business <u>operated</u> as a data broker for any <u>period of time</u> in {{Year}}, you must use your DROP Data Broker account to complete and submit your registration form and pay your registration fee no later than \r\n                          <strong>{{DueDate}}</strong>. Data brokers that pay a registration fee in 2026 are not required to pay the first-time access fee for using DROP to process consumer deletion requests.</li>\r\n                          <li>Beginning <strong>{{StartDate}}</strong>, all businesses operating as data brokers will need to begin accessing DROP at least once every 45 days to process consumer deletion requests. \r\n                          If your business did not operate as a data broker in {{Year}} and you did not register, you will need to pay a first-time access fee and complete your account activation to receive and process consumer deletion requests in compliance with state law.</li>\r\n                        </ul>\r\n                      </body>\r\n                    </html>", new DateTime(2025, 5, 22, 6, 25, 39, 797, DateTimeKind.Unspecified), "System", true, new byte[] { 1, 0, 0, 0, 0, 0, 0, 0 }, new Guid("5911ada3-5877-4686-a44e-bb3e3624cdf7"), "DROP Account Request Received", "Account creation request received", new DateTime(2025, 6, 3, 21, 1, 45, 830, DateTimeKind.Unspecified), "System" },
                    { new Guid("2b3c4d5e-5877-4686-a44e-bb3e3624cdf7"), "<html> \r\n                      <head>     \r\n                        <meta charset='UTF-8'>     \r\n                        <title>Welcome to the DROP Data Broker Portal – Action Needed</title> \r\n                      </head> \r\n                      <body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>     \r\n                        <p>Dear {{OrganizationName}},</p>     \r\n                        <p>Welcome to the California Privacy Protection Agency's DROP Data Broker Portal, your gateway to registering your business and processing consumer data deletion requests in compliance with California law and regulations. Your account is not yet activated. <a href='{{ActivationInstructionsLink}}' target='_blank'>In order to activate your account</a>, take one of the following actions based on the activities of your business:</p>     \r\n                        <p><strong>If you are a business that operated as a data broker in {{Year}}</strong>, please complete your annual registration no later than January 31, <strong>{{NextYear}}</strong> by clicking the link below:</p>     \r\n                        <p><a href='{{RegistrationLink}}' target='_blank'>Complete Annual Registration</a></p>     \r\n                        <p><strong>If you are a business that did <em>not</em> operate as a data broker in {{Year}} but you plan to start operating as a data broker in {{NextYear}}</strong>, please pay your first-time access fee and follow the account activation instructions by clicking the link below:</p>     \r\n                        <p><a href='{{AccessFeeLink}}' target='_blank'>Pay Access Fee & Activate Account</a></p>     \r\n                        <p>Thank you for your partnership in protecting consumer data.</p>     \r\n                        <p>Sincerely,<br>California Privacy Protection Agency<br>Data Broker Unit</p> \r\n                      </body> \r\n                    </html>", new DateTime(2025, 5, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", true, new byte[] { 1, 0, 0, 0, 0, 0, 0, 0 }, new Guid("5911ada3-5877-4686-a44e-bb3e3624cdf7"), "Welcome to the DROP Data Broker Portal – Action Needed", "Welcome Email After Account Creation is Approved, with Registration Link", null, null },
                    { new Guid("3c4d5e6f-5877-4686-a44e-bb3e3624cdf7"), "<html>\r\n                      <head>\r\n                          <meta charset='UTF-8'>\r\n                          <title>Annual Registration Complete – Payment Receipt Included</title>\r\n                      </head>\r\n                      <body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>\r\n                          <p>Dear {{OrganizationName}},</p>\r\n                          <p>Thank you for completing your {{NextYear}} registration with the California Privacy Protection Agency. Below is your payment receipt.</p>\r\n                          <p><strong>Payment Receipt</strong></p>\r\n                          <p>Transaction ID: {{TransactionID}}<br>\r\n                             Amount Paid: ${{AmountPaid}}<br>\r\n                             Payment Date: {{PaymentDate}}</p>\r\n                          <p><strong>Important Reminders:</strong></p>\r\n                          <ul>\r\n                              <li>Beginning August 1, {{NextYear}}, all businesses operating as data brokers will need to begin accessing DROP at least once every 45 days to process consumer deletion requests.</li>\r\n                              <li>If you intend to process consumer deletion requests using the DROP Application Programming Interface (API), it is recommended that you integrate and test the DROP API before August to ensure your business can timely process consumer deletion requests. Failure to process consumer deletion requests at least once every 45 days may result in administrative fines of $200 a day per unprocessed consumer deletion request.</li>\r\n                          </ul>\r\n                          <p>Sincerely,<br>California Privacy Protection Agency<br>Data Broker Unit</p>\r\n                      </body>\r\n                    </html>", new DateTime(2025, 6, 2, 19, 39, 23, 663, DateTimeKind.Unspecified), "System", true, new byte[] { 1, 0, 0, 0, 0, 0, 0, 0 }, new Guid("5911ada3-5877-4686-a44e-bb3e3624cdf7"), "Email After Completing Annual Registration + Payment Receipt", "Annual Registration Complete – Payment Receipt Included", null, null },
                    { new Guid("4d5e6f7a-5877-4686-a44e-bb3e3624cdf7"), "<html>\r\n                      <head>\r\n                          <meta charset='UTF-8'>\r\n                          <title>CPPA Data Broker Registration Now Open - Action Needed</title>\r\n                      </head>\r\n                      <body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>\r\n                          <p>Dear {{OrganizationName}},</p>\r\n                          <p>You are receiving this email because you have an active DROP account.</p>\r\n                          <p><strong>THE {{NextYear}} DATA BROKER REGISTRATION IS NOW OPEN.</strong></p>\r\n                          <p>If you are a business that operated as a data broker for any period of time in {{Year}}, you must use your DROP Data Broker account to complete your registration form and pay your registration fee ($6,600 plus a 2.99% associated third party processing fee) no later than January 31, {{NextYear}}. You may register by clicking the link below:</p>\r\n                          <p><a href='{{RegistrationLink}}' target='_blank'>Complete Annual Registration</a></p>\r\n                          <p>If you fail to register by the January 31, {{NextYear}} statutory deadline, you may be liable for administrative fines for each day that your registration is delinquent, as well as costs in an administrative action or investigation brought by the California Privacy Protection Agency. Registration is complete when the registration form is submitted and the annual registration fee is paid.</p>\r\n                          <p>If you have any questions or require support, please contact us at: <a href='mailto:DROPSupport@cppa.ca.gov'>DROPSupport@cppa.ca.gov</a>.</p>\r\n                          <p>Sincerely,<br>California Privacy Protection Agency<br>Data Broker Unit</p>\r\n                      </body>\r\n                    </html>", new DateTime(2025, 6, 2, 20, 16, 11, 230, DateTimeKind.Unspecified), "System", true, new byte[] { 1, 0, 0, 0, 0, 0, 0, 0 }, new Guid("5911ada3-5877-4686-a44e-bb3e3624cdf7"), "CPPA Data Broker Registration Now Open - Action Needed", "Reminder Emails for Registration Period Opening", null, null },
                    { new Guid("5e6f7a8b-5877-4686-a44e-bb3e3624cdf7"), "<html>\r\n                      <head>\r\n                          <meta charset='UTF-8'>\r\n                          <title>15 Days Left to Complete Your {{NextYear}} Data Broker Registration</title>\r\n                      </head>\r\n                      <body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>\r\n                          <p>Dear {{OrganizationName}},</p>\r\n                          <p>There are 15 days left to complete your data broker registration for {{NextYear}}.</p>\r\n                          <p>If you are a business that operated as a data broker for any period of time in {{Year}}, you must use your DROP Data Broker account to complete your registration form and pay your registration fee ($6,600 plus a 2.99 percent associated third-party processing fee) no later than January 31, {{NextYear}}. You may register by clicking the link below:</p>\r\n                          <p><a href='{{RegistrationLink}}' target='_blank'>Complete Annual Registration</a></p>\r\n                          <p>If you fail to register by the January 31, {{NextYear}} statutory deadline, you may be liable for administrative fines for each day that your registration is delinquent as well as costs in an administrative action or investigation brought by the California Privacy Protection Agency. Registration is complete when the registration form is submitted and the annual registration fee is paid.</p>\r\n                          <p>Sincerely,<br>California Privacy Protection Agency<br>Data Broker Unit</p>\r\n                      </body>\r\n                    </html>", new DateTime(2025, 6, 2, 20, 39, 27, 763, DateTimeKind.Unspecified), "System", true, new byte[] { 1, 0, 0, 0, 0, 0, 0, 0 }, new Guid("5911ada3-5877-4686-a44e-bb3e3624cdf7"), "15 Days Left to Complete Your {{NextYear}} Data Broker Registration", "15-Day Reminder", null, null },
                    { new Guid("6f7a8b9c-5877-4686-a44e-bb3e3624cdf7"), "<html>\r\n                      <head>\r\n                          <meta charset='UTF-8'>\r\n                          <title>Final Reminder: Complete Your {{NextYear}} Data Broker Registration</title>\r\n                      </head>\r\n                      <body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>\r\n                          <p>Dear {{OrganizationName}},</p>\r\n                          <p>This is your final reminder to complete your data broker registration for {{NextYear}}. The deadline is tomorrow, January 31, {{NextYear}}.</p>\r\n                          <p>If you are a business that operated as a data broker for any period of time in {{Year}}, you must use your DROP Data Broker account to complete your registration form and pay your registration fee ($6,600 plus a 2.99 percent associated third-party processing fee) no later than January 31, {{NextYear}}. You may register by clicking the link below:</p>\r\n                          <p><a href='{{RegistrationLink}}' target='_blank'>Complete Annual Registration</a></p>\r\n                          <p>Failure to register by the deadline may result in administrative fines for each day that your registration is delinquent as well as costs in an administrative action or investigation brought by the California Privacy Protection Agency.</p>\r\n                          <p>Sincerely,<br>California Privacy Protection Agency<br>Data Broker Unit</p>\r\n                      </body>\r\n                    </html>", new DateTime(2025, 6, 2, 20, 45, 0, 0, DateTimeKind.Unspecified), "System", true, new byte[] { 1, 0, 0, 0, 0, 0, 0, 0 }, new Guid("5911ada3-5877-4686-a44e-bb3e3624cdf7"), "Final Reminder: Complete Your {{NextYear}} Data Broker Registration", "One-Day Reminder", null, null },
                    { new Guid("7a8b9cad-5877-4686-a44e-bb3e3624cdf7"), "<html>\r\n                      <head>\r\n                          <meta charset='UTF-8'>\r\n                          <title>Late Registration Notice for {{OrganizationName}}</title>\r\n                      </head>\r\n                      <body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>\r\n                          <p>Dear {{OrganizationName}},</p>\r\n                          <p>Our records indicate that you have not yet completed your {{NextYear}} data broker registration, which was due on January 31, {{NextYear}}.</p>\r\n                          <p>Please complete your registration immediately to avoid additional penalties. Late registrations are subject to a penalty of $100 per day, beginning February 1, {{NextYear}}.</p>\r\n                          <p>You may register by clicking the link below:</p>\r\n                          <p><a href='{{RegistrationLink}}' target='_blank'>Complete Annual Registration</a></p>\r\n                          <p>If you believe this notice was sent in error, or if you have any questions, please contact us immediately at <a href='mailto:DROPSupport@cppa.ca.gov'>DROPSupport@cppa.ca.gov</a>.</p>\r\n                          <p>Sincerely,<br>California Privacy Protection Agency<br>Data Broker Unit</p>\r\n                      </body>\r\n                    </html>", new DateTime(2025, 6, 2, 20, 50, 0, 0, DateTimeKind.Unspecified), "System", true, new byte[] { 1, 0, 0, 0, 0, 0, 0, 0 }, new Guid("5911ada3-5877-4686-a44e-bb3e3624cdf7"), "Late Registration Notice for {{OrganizationName}}", "Late Registration Notice", null, null },
                    { new Guid("8b9cadef-5877-4686-a44e-bb3e3624cdf7"), "<html>\r\n                      <head>\r\n                          <meta charset='UTF-8'>\r\n                          <title>Account Restriction Notice for {{OrganizationName}}</title>\r\n                      </head>\r\n                      <body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>\r\n                          <p>Dear {{OrganizationName}},</p>\r\n                          <p>Our records indicate that you have not completed your {{NextYear}} data broker registration by the January 31, {{NextYear}} deadline.</p>\r\n                          <p>As a result, your DROP account has been restricted. You will not be able to process consumer deletion requests until you complete your registration and pay all applicable fees and penalties.</p>\r\n                          <p>To restore full access to your account, please complete your registration immediately by clicking the link below:</p>\r\n                          <p><a href='{{RegistrationLink}}' target='_blank'>Complete Annual Registration</a></p>\r\n                          <p>If you believe this notice was sent in error, or if you have any questions, please contact us immediately at <a href='mailto:DROPSupport@cppa.ca.gov'>DROPSupport@cppa.ca.gov</a>.</p>\r\n                          <p>Sincerely,<br>California Privacy Protection Agency<br>Data Broker Unit</p>\r\n                      </body>\r\n                    </html>", new DateTime(2025, 6, 2, 20, 55, 0, 0, DateTimeKind.Unspecified), "System", true, new byte[] { 1, 0, 0, 0, 0, 0, 0, 0 }, new Guid("5911ada3-5877-4686-a44e-bb3e3624cdf7"), "Account Restriction Notice for {{OrganizationName}}", "Account Restriction Notice", null, null },
                    { new Guid("9cadef01-5877-4686-a44e-bb3e3624cdf7"), "<html>\r\n                      <head>\r\n                          <meta charset='UTF-8'>\r\n                          <title>Account Reinstatement Confirmation for {{OrganizationName}}</title>\r\n                      </head>\r\n                      <body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>\r\n                          <p>Dear {{OrganizationName}},</p>\r\n                          <p>We are pleased to inform you that your DROP account has been reinstated following your completion of the {{NextYear}} data broker registration and payment of all applicable fees.</p>\r\n                          <p>You may now access all features of the DROP system, including processing consumer deletion requests.</p>\r\n                          <p>If you have any questions or need assistance, please contact us at <a href='mailto:DROPSupport@cppa.ca.gov'>DROPSupport@cppa.ca.gov</a>.</p>\r\n                          <p>Sincerely,<br>California Privacy Protection Agency<br>Data Broker Unit</p>\r\n                      </body>\r\n                    </html>", new DateTime(2025, 6, 2, 21, 0, 0, 0, DateTimeKind.Unspecified), "System", true, new byte[] { 1, 0, 0, 0, 0, 0, 0, 0 }, new Guid("5911ada3-5877-4686-a44e-bb3e3624cdf7"), "Account Reinstatement Confirmation for {{OrganizationName}}", "Account Reinstatement Notice", null, null }
                });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "DataBrokers",
                keyColumn: "id",
                keyValue: new Guid("9c2b17c1-ff9e-4f79-a43d-9823c1f4a88e"),
                columns: new[] { "ParentDatabrokerId", "RegistrationDate" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "DataBrokers",
                keyColumn: "id",
                keyValue: new Guid("9c2b17c1-ff9e-4f79-a43d-9823c1f4a99e"),
                columns: new[] { "ParentDatabrokerId", "RegistrationDate" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "LookUpType",
                keyColumn: "Id",
                keyValue: new Guid("3066b52b-82d7-4445-a3cf-9c3d42ef4fde"),
                column: "Name",
                value: "QuestionType");

            migrationBuilder.CreateIndex(
                name: "IX_CppaUsers_StatusCodeId",
                table: "CppaUsers",
                column: "StatusCodeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CppaUsers");

            migrationBuilder.DeleteData(
                table: "CommunicationTemplates",
                keyColumn: "id",
                keyValue: new Guid("1a2b3c4d-5877-4686-a44e-bb3e3624cdf7"));

            migrationBuilder.DeleteData(
                table: "CommunicationTemplates",
                keyColumn: "id",
                keyValue: new Guid("2b3c4d5e-5877-4686-a44e-bb3e3624cdf7"));

            migrationBuilder.DeleteData(
                table: "CommunicationTemplates",
                keyColumn: "id",
                keyValue: new Guid("3c4d5e6f-5877-4686-a44e-bb3e3624cdf7"));

            migrationBuilder.DeleteData(
                table: "CommunicationTemplates",
                keyColumn: "id",
                keyValue: new Guid("4d5e6f7a-5877-4686-a44e-bb3e3624cdf7"));

            migrationBuilder.DeleteData(
                table: "CommunicationTemplates",
                keyColumn: "id",
                keyValue: new Guid("5e6f7a8b-5877-4686-a44e-bb3e3624cdf7"));

            migrationBuilder.DeleteData(
                table: "CommunicationTemplates",
                keyColumn: "id",
                keyValue: new Guid("6f7a8b9c-5877-4686-a44e-bb3e3624cdf7"));

            migrationBuilder.DeleteData(
                table: "CommunicationTemplates",
                keyColumn: "id",
                keyValue: new Guid("7a8b9cad-5877-4686-a44e-bb3e3624cdf7"));

            migrationBuilder.DeleteData(
                table: "CommunicationTemplates",
                keyColumn: "id",
                keyValue: new Guid("8b9cadef-5877-4686-a44e-bb3e3624cdf7"));

            migrationBuilder.DeleteData(
                table: "CommunicationTemplates",
                keyColumn: "id",
                keyValue: new Guid("9cadef01-5877-4686-a44e-bb3e3624cdf7"));

            migrationBuilder.DropColumn(
                name: "ParentDatabrokerId",
                schema: "dbo",
                table: "DataBrokers");

            migrationBuilder.DropColumn(
                name: "RegistrationDate",
                schema: "dbo",
                table: "DataBrokers");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "LookUpType",
                keyColumn: "Id",
                keyValue: new Guid("3066b52b-82d7-4445-a3cf-9c3d42ef4fde"),
                column: "Name",
                value: "QuestionsAnswersType");
        }
    }
}
