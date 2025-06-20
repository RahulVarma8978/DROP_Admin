using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CPPA.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class initialseeddataforbrokerdfNew : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "dbo");

            migrationBuilder.CreateTable(
                name: "Consumers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsAuthorizedAgent = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Consumers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DataBrokerQuestions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    QuestionsYear = table.Column<int>(type: "int", nullable: false),
                    QuestionText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    QuestionTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HasParentQuestion = table.Column<bool>(type: "bit", nullable: false),
                    IsRequired = table.Column<bool>(type: "bit", nullable: false),
                    ParentQuestionId = table.Column<int>(type: "int", nullable: true),
                    Condition = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ConditionValue = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    PageNumber = table.Column<int>(type: "int", nullable: false),
                    Orderby = table.Column<int>(type: "int", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(200)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(200)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataBrokerQuestions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Question_Question_ParentQuestionId",
                        column: x => x.ParentQuestionId,
                        principalTable: "DataBrokerQuestions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DataBrokerQuestions_LookUpCode_QuestionTypeId",
                        column: x => x.QuestionTypeId,
                        principalSchema: "dbo",
                        principalTable: "LookUpCode",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FinancialYear",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    DueDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FinancialYear", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LookUpType",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LookUpType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Notes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NotesDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DatabrokerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NotesTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Comments = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ConsumerEmails",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ConsumerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConsumerEmails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConsumerEmails_Consumers_ConsumerId",
                        column: x => x.ConsumerId,
                        principalTable: "Consumers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ConsumerPhones",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ConsumerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConsumerPhones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConsumerPhones_Consumers_ConsumerId",
                        column: x => x.ConsumerId,
                        principalTable: "Consumers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ConsumerZipCodes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ZipCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    ConsumerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConsumerZipCodes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConsumerZipCodes_Consumers_ConsumerId",
                        column: x => x.ConsumerId,
                        principalTable: "Consumers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LookUpCode",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StatusTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CodeName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true),
                    Order = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LookUpCode", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LookUpCode_LookUpType_StatusTypeId",
                        column: x => x.StatusTypeId,
                        principalSchema: "dbo",
                        principalTable: "LookUpType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CommunicationTemplates",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TemplateName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Subject = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Body = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StatusCodeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CommunicationTemplates", x => x.id);
                    table.ForeignKey(
                        name: "FK_CommunicationTemplates_LookUpCode_StatusCodeId",
                        column: x => x.StatusCodeId,
                        principalSchema: "dbo",
                        principalTable: "LookUpCode",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ConsumerDevices",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DeviceIdentifier = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ConsumerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LookUpCodeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConsumerDevices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConsumerDevices_Consumers_ConsumerId",
                        column: x => x.ConsumerId,
                        principalTable: "Consumers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ConsumerDevices_LookUpCode_LookUpCodeId",
                        column: x => x.LookUpCodeId,
                        principalSchema: "dbo",
                        principalTable: "LookUpCode",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ConsumerNames",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MiddleName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Suffix = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ConsumerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LookUpCodeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConsumerNames", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConsumerNames_Consumers_ConsumerId",
                        column: x => x.ConsumerId,
                        principalTable: "Consumers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ConsumerNames_LookUpCode_LookUpCodeId",
                        column: x => x.LookUpCodeId,
                        principalSchema: "dbo",
                        principalTable: "LookUpCode",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "DataBrokers",
                schema: "dbo",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrganizationName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    BusinessName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    PrimaryWebSite = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PrimaryEmailAddress = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PrimaryPhoneNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PrimaryAddressComments = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PointOfContactLastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PointOfContactFirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PointOfContactMiddleName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PointOfContactEmailAddress = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PointOfContactPhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    FinancialYearId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StatusCodeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", nullable: false),
                    LookUpTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataBrokers", x => x.id);
                    table.ForeignKey(
                        name: "FK_DataBrokers_FinancialYear_FinancialYearId",
                        column: x => x.FinancialYearId,
                        principalSchema: "dbo",
                        principalTable: "FinancialYear",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DataBrokers_LookUpCode_StatusCodeId",
                        column: x => x.StatusCodeId,
                        principalSchema: "dbo",
                        principalTable: "LookUpCode",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DataBrokers_LookUpType_LookUpTypeId",
                        column: x => x.LookUpTypeId,
                        principalSchema: "dbo",
                        principalTable: "LookUpType",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "DropRequests",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ConsumerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StatusCodeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SubmittedByAgent = table.Column<bool>(type: "bit", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DropRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DropRequests_Consumers_ConsumerId",
                        column: x => x.ConsumerId,
                        principalTable: "Consumers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DropRequests_LookUpCode_StatusCodeId",
                        column: x => x.StatusCodeId,
                        principalSchema: "dbo",
                        principalTable: "LookUpCode",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DataBrokerKey",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DataBrokerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BrokerKey = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    StatusCodeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataBrokerKey", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DataBrokerKey_DataBrokers_DataBrokerId",
                        column: x => x.DataBrokerId,
                        principalSchema: "dbo",
                        principalTable: "DataBrokers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DataBrokerKey_LookUpCode_StatusCodeId",
                        column: x => x.StatusCodeId,
                        principalSchema: "dbo",
                        principalTable: "LookUpCode",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DatabrokerPayments",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DatabrokerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    PaymentDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    PaymentStatusId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FinancialYearId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PaymentTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DatabrokerPayments", x => x.id);
                    table.ForeignKey(
                        name: "FK_DatabrokerPayments_DataBrokers_DatabrokerId",
                        column: x => x.DatabrokerId,
                        principalSchema: "dbo",
                        principalTable: "DataBrokers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DatabrokerPayments_FinancialYear_FinancialYearId",
                        column: x => x.FinancialYearId,
                        principalSchema: "dbo",
                        principalTable: "FinancialYear",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DatabrokerPayments_LookUpCode_PaymentStatusId",
                        column: x => x.PaymentStatusId,
                        principalSchema: "dbo",
                        principalTable: "LookUpCode",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DataBrokerQuestionAnswers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DataBrokerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    QuestionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    QuestionAnwers = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    StatusCodeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Comments = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataBrokerQuestionAnswers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DataBrokerQuestionAnswers_DataBrokerQuestions_QuestionId",
                        column: x => x.QuestionId,
                        principalTable: "DataBrokerQuestions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DataBrokerQuestionAnswers_DataBrokers_DataBrokerId",
                        column: x => x.DataBrokerId,
                        principalSchema: "dbo",
                        principalTable: "DataBrokers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DataBrokerQuestionAnswers_LookUpCode_StatusCodeId",
                        column: x => x.StatusCodeId,
                        principalSchema: "dbo",
                        principalTable: "LookUpCode",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DataBrokerUsers",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DatabrokerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrganizationEinTin = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LoginEmail = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataBrokerUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DataBrokerUsers_DataBrokers_DatabrokerId",
                        column: x => x.DatabrokerId,
                        principalSchema: "dbo",
                        principalTable: "DataBrokers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DropRequestExcludedDataBrokers",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DropRequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DataBrokerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DropRequestExcludedDataBrokers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DropRequestExcludedDataBrokers_DataBrokers_DataBrokerId",
                        column: x => x.DataBrokerId,
                        principalSchema: "dbo",
                        principalTable: "DataBrokers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DropRequestExcludedDataBrokers_DropRequests_DropRequestId",
                        column: x => x.DropRequestId,
                        principalSchema: "dbo",
                        principalTable: "DropRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "FinancialYear",
                columns: new[] { "Id", "Amount", "CreatedAt", "CreatedBy", "DueDate", "EndDate", "StartDate", "UpdatedAt", "UpdatedBy", "Year" },
                values: new object[,]
                {
                    { new Guid("8d3b8e3f-91d7-4c92-b764-58d307c74f17"), 1000000.00m, new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", new DateTime(2025, 3, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", 2024 },
                    { new Guid("aa1d3c92-bb8e-4bc7-b8de-f5414e2a2b35"), 1500000.00m, new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", new DateTime(2026, 3, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", 2025 },
                    { new Guid("cc7a634d-9b23-431a-9095-9c4f2a2724c1"), 2000000.00m, new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", new DateTime(2027, 3, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", 2026 }
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "LookUpType",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "IsActive", "Name", "UpdatedAt", "UpdatedBy" },
                values: new object[,]
                {
                    { new Guid("060ae4c1-43ec-4c3b-9576-a7c0e41cf20f"), new DateTime(2025, 5, 26, 1, 11, 52, 0, DateTimeKind.Unspecified), "System", true, "Notes", null, null },
                    { new Guid("325bfa7f-c307-4dcb-926f-000054a448df"), new DateTime(2025, 5, 23, 0, 21, 37, 120, DateTimeKind.Unspecified), "System", true, "DatabrokerStatus", null, null },
                    { new Guid("69205a4f-a16a-47ba-a3d8-206a22326b0b"), new DateTime(2025, 5, 25, 16, 18, 35, 383, DateTimeKind.Unspecified), "System", true, "PaymentType", null, null },
                    { new Guid("6d956979-b408-469e-b44c-d357e8324acc"), new DateTime(2025, 5, 23, 8, 10, 38, 0, DateTimeKind.Unspecified), "System", true, "CommunicationType", null, null },
                    { new Guid("723ed385-b45e-4c49-9307-dc594485736d"), new DateTime(2025, 5, 23, 9, 31, 19, 0, DateTimeKind.Unspecified), "System", true, "QuestionsAnswersStatus", null, null },
                    { new Guid("828ea995-78b6-4799-8349-736952a0a8d1"), new DateTime(2025, 5, 23, 8, 19, 56, 0, DateTimeKind.Unspecified), "System", true, "ConsumerRecordStatus", null, null },
                    { new Guid("eda48655-b043-4ac8-9a8e-5513886f1747"), new DateTime(2025, 5, 23, 8, 13, 16, 0, DateTimeKind.Unspecified), "System", true, "PaymentStatus", null, null }
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "LookUpCode",
                columns: new[] { "Id", "CodeName", "CreatedAt", "CreatedBy", "Description", "IsActive", "Order", "StatusTypeId", "UpdatedAt", "UpdatedBy" },
                values: new object[,]
                {
                    { new Guid("097ec047-b860-44de-9094-834c1f75b651"), "Checks", new DateTime(2025, 5, 25, 16, 33, 47, 180, DateTimeKind.Unspecified), "System", null, true, 5, new Guid("69205a4f-a16a-47ba-a3d8-206a22326b0b"), null, null },
                    { new Guid("0d892679-8be0-4284-ae0e-a1c3db945694"), "Active", new DateTime(2025, 5, 23, 0, 25, 52, 140, DateTimeKind.Unspecified), "System", null, true, 1, new Guid("325bfa7f-c307-4dcb-926f-000054a448df"), null, null },
                    { new Guid("0da9284f-8140-4445-a2ca-dfde4a27dc20"), "Answered", new DateTime(2025, 5, 23, 9, 33, 55, 157, DateTimeKind.Unspecified), "System", null, true, 1, new Guid("723ed385-b45e-4c49-9307-dc594485736d"), null, null },
                    { new Guid("14518f97-caa9-44b9-a0f0-b75810767256"), "NotReady", new DateTime(2025, 5, 23, 8, 24, 15, 80, DateTimeKind.Unspecified), "System", null, true, 2, new Guid("828ea995-78b6-4799-8349-736952a0a8d1"), null, null },
                    { new Guid("25f947da-4e1b-40ff-b0e6-c2fc7130e343"), "CreditCard", new DateTime(2025, 5, 25, 16, 33, 47, 143, DateTimeKind.Unspecified), "System", null, true, 1, new Guid("69205a4f-a16a-47ba-a3d8-206a22326b0b"), null, null },
                    { new Guid("2a9e06cf-5916-4347-bd2e-4fb89fd64ba4"), "DebitCards", new DateTime(2025, 5, 25, 16, 33, 47, 167, DateTimeKind.Unspecified), "System", null, true, 2, new Guid("69205a4f-a16a-47ba-a3d8-206a22326b0b"), null, null },
                    { new Guid("31416813-617e-4b17-a8f7-5069779af667"), "Sms", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", null, true, 2, new Guid("6d956979-b408-469e-b44c-d357e8324acc"), null, null },
                    { new Guid("4088ab3b-49d3-4dce-8aef-f657f14636e0"), "eChecks", new DateTime(2025, 5, 25, 16, 33, 47, 180, DateTimeKind.Unspecified), "System", null, true, 6, new Guid("69205a4f-a16a-47ba-a3d8-206a22326b0b"), null, null },
                    { new Guid("508aaa20-c5c1-41a0-81eb-bf98ae1b62f0"), "Approved", new DateTime(2025, 5, 23, 0, 25, 52, 140, DateTimeKind.Unspecified), "System", null, true, 9, new Guid("325bfa7f-c307-4dcb-926f-000054a448df"), null, null },
                    { new Guid("5911ada3-5877-4686-a44e-bb3e3624cdf7"), "Email", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", null, true, 1, new Guid("6d956979-b408-469e-b44c-d357e8324acc"), null, null },
                    { new Guid("5c39d248-1442-433e-aba2-527f393e2eec"), "Paid", new DateTime(2025, 5, 23, 0, 25, 52, 140, DateTimeKind.Unspecified), "System", null, true, 8, new Guid("325bfa7f-c307-4dcb-926f-000054a448df"), null, null },
                    { new Guid("603bec57-f00e-4204-869d-8a8a17f2c975"), "Registered", new DateTime(2025, 5, 23, 0, 25, 52, 140, DateTimeKind.Unspecified), "System", null, true, 7, new Guid("325bfa7f-c307-4dcb-926f-000054a448df"), null, null },
                    { new Guid("6f474b53-fbfb-4fba-a48f-e9ae615af889"), "PartiallyPaid", new DateTime(2025, 5, 23, 8, 17, 15, 750, DateTimeKind.Unspecified), "System", null, true, 2, new Guid("eda48655-b043-4ac8-9a8e-5513886f1747"), null, null },
                    { new Guid("71a85871-7c6d-4976-9ba8-6a4d674928a5"), "NotPaid", new DateTime(2025, 5, 23, 8, 17, 15, 750, DateTimeKind.Unspecified), "System", null, true, 1, new Guid("eda48655-b043-4ac8-9a8e-5513886f1747"), null, null },
                    { new Guid("6BCE402D-0D2E-4BE0-A1D9-99D3966AB494"), "Paid", new DateTime(2025, 5, 23, 8, 17, 15, 750, DateTimeKind.Unspecified), "System", null, true, 3, new Guid("eda48655-b043-4ac8-9a8e-5513886f1747"), null, null },
                    { new Guid("806eb1bb-e2a9-41b0-8ff0-e7dde3f3faab"), "Breakdown", new DateTime(2025, 5, 23, 8, 24, 15, 80, DateTimeKind.Unspecified), "System", null, true, 4, new Guid("828ea995-78b6-4799-8349-736952a0a8d1"), null, null },
                    { new Guid("9162eb6d-fb0c-46a0-87f6-fa74d0623e7c"), "Offical Notes", new DateTime(2025, 5, 26, 1, 15, 18, 543, DateTimeKind.Unspecified), "System", null, true, 1, new Guid("060ae4c1-43ec-4c3b-9576-a7c0e41cf20f"), null, null },
                    { new Guid("943df76d-d5ed-4238-bfa4-f068f0346c26"), "PendingRegistration", new DateTime(2025, 5, 23, 0, 25, 52, 140, DateTimeKind.Unspecified), "System", null, true, 4, new Guid("325bfa7f-c307-4dcb-926f-000054a448df"), null, null },
                    { new Guid("9e517a0b-da36-4395-a1a7-b8e35b9f7997"), "Missing", new DateTime(2025, 5, 23, 8, 24, 15, 80, DateTimeKind.Unspecified), "System", null, true, 5, new Guid("828ea995-78b6-4799-8349-736952a0a8d1"), null, null },
                    { new Guid("a0199a72-3161-451b-8748-96cf8ea31fbc"), "Ready", new DateTime(2025, 5, 23, 8, 24, 15, 80, DateTimeKind.Unspecified), "System", null, true, 1, new Guid("828ea995-78b6-4799-8349-736952a0a8d1"), null, null },
                    { new Guid("a10d69f6-f459-4014-b747-fcec6d668306"), "BankTransfer", new DateTime(2025, 5, 25, 16, 33, 47, 177, DateTimeKind.Unspecified), "System", null, true, 4, new Guid("69205a4f-a16a-47ba-a3d8-206a22326b0b"), null, null },
                    { new Guid("a4d03dc4-2620-49d6-8648-5678001f5128"), "Deleted", new DateTime(2025, 5, 23, 8, 24, 15, 80, DateTimeKind.Unspecified), "System", null, true, 3, new Guid("828ea995-78b6-4799-8349-736952a0a8d1"), null, null },
                    { new Guid("a4d82879-e4f1-4dad-b23f-6e8c6aeb57bd"), "Suspended", new DateTime(2025, 5, 23, 0, 25, 52, 140, DateTimeKind.Unspecified), "System", null, true, 6, new Guid("325bfa7f-c307-4dcb-926f-000054a448df"), null, null },
                    { new Guid("a598d98e-0200-4939-acfb-339b34b7ea35"), "Inactive", new DateTime(2025, 5, 23, 0, 25, 52, 140, DateTimeKind.Unspecified), "System", null, true, 2, new Guid("325bfa7f-c307-4dcb-926f-000054a448df"), null, null },
                    { new Guid("a72350a4-e9a4-481c-9d7f-0c5673cbbf5c"), "NotAnswered", new DateTime(2025, 5, 23, 9, 33, 55, 157, DateTimeKind.Unspecified), "System", null, true, 2, new Guid("723ed385-b45e-4c49-9307-dc594485736d"), null, null },
                    { new Guid("aac953b4-69bd-4161-a878-2dfbdfe1f474"), "Cash", new DateTime(2025, 5, 25, 16, 33, 47, 177, DateTimeKind.Unspecified), "System", null, true, 3, new Guid("69205a4f-a16a-47ba-a3d8-206a22326b0b"), null, null },
                    { new Guid("b512a2c3-3a95-49ee-90e0-8e89314e4ace"), "PendingPayment", new DateTime(2025, 5, 23, 0, 25, 52, 140, DateTimeKind.Unspecified), "System", null, true, 5, new Guid("325bfa7f-c307-4dcb-926f-000054a448df"), null, null },
                    { new Guid("c96e5c0d-d19b-47d8-a32f-5b1ff742fd5d"), "Reviewed", new DateTime(2025, 5, 23, 9, 33, 55, 157, DateTimeKind.Unspecified), "System", null, true, 3, new Guid("723ed385-b45e-4c49-9307-dc594485736d"), null, null },
                    { new Guid("d9bad653-4943-4800-ac5e-a984ef8fdf6e"), "PendingApproval", new DateTime(2025, 5, 23, 0, 25, 52, 140, DateTimeKind.Unspecified), "System", null, true, 3, new Guid("325bfa7f-c307-4dcb-926f-000054a448df"), null, null },
                    { new Guid("eb2bb848-da72-48fd-b034-efff753ecf43"), "Administrative Notes:", new DateTime(2025, 5, 26, 1, 15, 18, 553, DateTimeKind.Unspecified), "System", null, true, 2, new Guid("060ae4c1-43ec-4c3b-9576-a7c0e41cf20f"), null, null }
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "DataBrokers",
                columns: new[] { "id", "Address", "BusinessName", "CreatedAt", "CreatedBy", "FinancialYearId", "LookUpTypeId", "OrganizationName", "PointOfContactEmailAddress", "PointOfContactFirstName", "PointOfContactLastName", "PointOfContactMiddleName", "PointOfContactPhoneNumber", "PrimaryAddressComments", "PrimaryEmailAddress", "PrimaryPhoneNumber", "PrimaryWebSite", "StatusCodeId", "UpdatedAt", "UpdatedBy" },
                values: new object[] { new Guid("9c2b17c1-ff9e-4f79-a43d-9823c1f4a88e"), "1234 Tech Street, Silicon Valley, CA 94043", "Global Tech Solutions LLC", new DateTime(2025, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc), "System", new Guid("8d3b8e3f-91d7-4c92-b764-58d307c74f17"), null, "Global Tech Solutions", "john.smith@test.com", "John", "Smith", "M", "+1-800-765-4321", "Main office, building A", "contact@test.com", "+1-800-123-4567", "https://www.globaltechsolutions.com", new Guid("943df76d-d5ed-4238-bfa4-f068f0346c26"), null, null });

            migrationBuilder.CreateIndex(
                name: "IX_CommunicationTemplates_StatusCodeId",
                table: "CommunicationTemplates",
                column: "StatusCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumerDevices_ConsumerId",
                table: "ConsumerDevices",
                column: "ConsumerId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumerDevices_LookUpCodeId",
                table: "ConsumerDevices",
                column: "LookUpCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumerEmails_ConsumerId",
                table: "ConsumerEmails",
                column: "ConsumerId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumerNames_ConsumerId",
                table: "ConsumerNames",
                column: "ConsumerId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumerNames_LookUpCodeId",
                table: "ConsumerNames",
                column: "LookUpCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumerPhones_ConsumerId",
                table: "ConsumerPhones",
                column: "ConsumerId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumerZipCodes_ConsumerId",
                table: "ConsumerZipCodes",
                column: "ConsumerId");

            migrationBuilder.CreateIndex(
                name: "IX_DataBrokerKey_DataBrokerId",
                schema: "dbo",
                table: "DataBrokerKey",
                column: "DataBrokerId");

            migrationBuilder.CreateIndex(
                name: "IX_DataBrokerKey_StatusCodeId",
                schema: "dbo",
                table: "DataBrokerKey",
                column: "StatusCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_DatabrokerPayments_DatabrokerId",
                table: "DatabrokerPayments",
                column: "DatabrokerId");

            migrationBuilder.CreateIndex(
                name: "IX_DatabrokerPayments_FinancialYearId",
                table: "DatabrokerPayments",
                column: "FinancialYearId");

            migrationBuilder.CreateIndex(
                name: "IX_DatabrokerPayments_PaymentStatusId",
                table: "DatabrokerPayments",
                column: "PaymentStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_DataBrokerQuestionAnswers_DataBrokerId",
                table: "DataBrokerQuestionAnswers",
                column: "DataBrokerId");

            migrationBuilder.CreateIndex(
                name: "IX_DataBrokerQuestionAnswers_QuestionId",
                table: "DataBrokerQuestionAnswers",
                column: "QuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_DataBrokerQuestionAnswers_StatusCodeId",
                table: "DataBrokerQuestionAnswers",
                column: "StatusCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_DataBrokers_FinancialYearId",
                schema: "dbo",
                table: "DataBrokers",
                column: "FinancialYearId");

            migrationBuilder.CreateIndex(
                name: "IX_DataBrokers_LookUpTypeId",
                schema: "dbo",
                table: "DataBrokers",
                column: "LookUpTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_DataBrokers_StatusCodeId",
                schema: "dbo",
                table: "DataBrokers",
                column: "StatusCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_DataBrokerUsers_DatabrokerId",
                schema: "dbo",
                table: "DataBrokerUsers",
                column: "DatabrokerId");

            migrationBuilder.CreateIndex(
                name: "IX_DropRequestExcludedDataBrokers_DataBrokerId",
                schema: "dbo",
                table: "DropRequestExcludedDataBrokers",
                column: "DataBrokerId");

            migrationBuilder.CreateIndex(
                name: "IX_DropRequestExcludedDataBrokers_DropRequestId",
                schema: "dbo",
                table: "DropRequestExcludedDataBrokers",
                column: "DropRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_DropRequests_ConsumerId",
                schema: "dbo",
                table: "DropRequests",
                column: "ConsumerId");

            migrationBuilder.CreateIndex(
                name: "IX_DropRequests_StatusCodeId",
                schema: "dbo",
                table: "DropRequests",
                column: "StatusCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_LookUpCode_CodeName",
                schema: "dbo",
                table: "LookUpCode",
                column: "CodeName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LookUpCode_StatusTypeId",
                schema: "dbo",
                table: "LookUpCode",
                column: "StatusTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_LookUpType_Name",
                schema: "dbo",
                table: "LookUpType",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CommunicationTemplates");

            migrationBuilder.DropTable(
                name: "ConsumerDevices");

            migrationBuilder.DropTable(
                name: "ConsumerEmails");

            migrationBuilder.DropTable(
                name: "ConsumerNames");

            migrationBuilder.DropTable(
                name: "ConsumerPhones");

            migrationBuilder.DropTable(
                name: "ConsumerZipCodes");

            migrationBuilder.DropTable(
                name: "DataBrokerKey",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "DatabrokerPayments");

            migrationBuilder.DropTable(
                name: "DataBrokerQuestionAnswers");

            migrationBuilder.DropTable(
                name: "DataBrokerUsers",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "DropRequestExcludedDataBrokers",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Notes");

            migrationBuilder.DropTable(
                name: "DataBrokerQuestions");

            migrationBuilder.DropTable(
                name: "DataBrokers",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "DropRequests",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "FinancialYear",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Consumers");

            migrationBuilder.DropTable(
                name: "LookUpCode",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "LookUpType",
                schema: "dbo");
        }
    }
}
