using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CPPA.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class adddstate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ConsumerDevices_Consumers_ConsumerId",
                table: "ConsumerDevices");

            migrationBuilder.DropForeignKey(
                name: "FK_ConsumerDevices_LookUpCode_LookUpCodeId",
                table: "ConsumerDevices");

            migrationBuilder.DropForeignKey(
                name: "FK_ConsumerEmails_Consumers_ConsumerId",
                table: "ConsumerEmails");

            migrationBuilder.DropForeignKey(
                name: "FK_ConsumerNames_Consumers_ConsumerId",
                table: "ConsumerNames");

            migrationBuilder.DropForeignKey(
                name: "FK_ConsumerNames_LookUpCode_LookUpCodeId",
                table: "ConsumerNames");

            migrationBuilder.DropForeignKey(
                name: "FK_ConsumerPhones_Consumers_ConsumerId",
                table: "ConsumerPhones");

            migrationBuilder.DropForeignKey(
                name: "FK_ConsumerZipCodes_Consumers_ConsumerId",
                table: "ConsumerZipCodes");

            migrationBuilder.DropForeignKey(
                name: "FK_DatabrokerPayments_FinancialYear_FinancialYearId",
                table: "DatabrokerPayments");

            migrationBuilder.DropForeignKey(
                name: "FK_DatabrokerPayments_LookUpCode_PaymentStatusId",
                table: "DatabrokerPayments");

            migrationBuilder.DropForeignKey(
                name: "FK_DropRequestExcludedDataBrokers_DataBrokers_DataBrokerId",
                schema: "dbo",
                table: "DropRequestExcludedDataBrokers");

            migrationBuilder.DropForeignKey(
                name: "FK_DropRequestExcludedDataBrokers_DropRequests_DropRequestId",
                schema: "dbo",
                table: "DropRequestExcludedDataBrokers");

            migrationBuilder.DropForeignKey(
                name: "FK_DropRequests_Consumers_ConsumerId",
                schema: "dbo",
                table: "DropRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_DropRequests_LookUpCode_StatusCodeId",
                schema: "dbo",
                table: "DropRequests");

            migrationBuilder.DropIndex(
                name: "IX_ConsumerNames_LookUpCodeId",
                table: "ConsumerNames");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ConsumerEmails",
                table: "ConsumerEmails");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ConsumerDevices",
                table: "ConsumerDevices");

            migrationBuilder.DropIndex(
                name: "IX_ConsumerDevices_LookUpCodeId",
                table: "ConsumerDevices");

            migrationBuilder.DropColumn(
                name: "QuestionType",
                table: "DataBrokerQuestions");

            migrationBuilder.DropColumn(
                name: "QuestionsYear",
                table: "DataBrokerQuestions");

            migrationBuilder.DropColumn(
                name: "LookUpCodeId",
                table: "ConsumerNames");

            migrationBuilder.DropColumn(
                name: "DeviceIdentifier",
                table: "ConsumerDevices");

            migrationBuilder.DropColumn(
                name: "LookUpCodeId",
                table: "ConsumerDevices");

            migrationBuilder.RenameTable(
                name: "ConsumerEmails",
                newName: "ConsumerEmail");

            migrationBuilder.RenameTable(
                name: "ConsumerDevices",
                newName: "ConsumerDevice");

            migrationBuilder.RenameColumn(
                name: "StatusCodeId",
                schema: "dbo",
                table: "DropRequests",
                newName: "DropRequestStatusId");

            migrationBuilder.RenameColumn(
                name: "ConsumerId",
                schema: "dbo",
                table: "DropRequests",
                newName: "ConsumerGuid");

            migrationBuilder.RenameIndex(
                name: "IX_DropRequests_StatusCodeId",
                schema: "dbo",
                table: "DropRequests",
                newName: "IX_DropRequests_DropRequestStatusId");

            migrationBuilder.RenameIndex(
                name: "IX_DropRequests_ConsumerId",
                schema: "dbo",
                table: "DropRequests",
                newName: "IX_DropRequests_ConsumerGuid");

            migrationBuilder.RenameColumn(
                name: "QuestionAnwers",
                table: "DataBrokerQuestionAnswers",
                newName: "QuestionAnswers");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "CppaUsers",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "ConsumerId",
                table: "ConsumerZipCodes",
                newName: "DeletionStatusId");

            migrationBuilder.RenameIndex(
                name: "IX_ConsumerZipCodes_ConsumerId",
                table: "ConsumerZipCodes",
                newName: "IX_ConsumerZipCodes_DeletionStatusId");

            migrationBuilder.RenameColumn(
                name: "ConsumerId",
                table: "ConsumerPhones",
                newName: "DeletionStatusId");

            migrationBuilder.RenameIndex(
                name: "IX_ConsumerPhones_ConsumerId",
                table: "ConsumerPhones",
                newName: "IX_ConsumerPhones_DeletionStatusId");

            migrationBuilder.RenameColumn(
                name: "ConsumerId",
                table: "ConsumerNames",
                newName: "DeletionStatusId");

            migrationBuilder.RenameIndex(
                name: "IX_ConsumerNames_ConsumerId",
                table: "ConsumerNames",
                newName: "IX_ConsumerNames_DeletionStatusId");

            migrationBuilder.RenameColumn(
                name: "ConsumerId",
                table: "ConsumerEmail",
                newName: "DeletionStatusId");

            migrationBuilder.RenameIndex(
                name: "IX_ConsumerEmails_ConsumerId",
                table: "ConsumerEmail",
                newName: "IX_ConsumerEmail_DeletionStatusId");

            migrationBuilder.RenameColumn(
                name: "ConsumerId",
                table: "ConsumerDevice",
                newName: "DeletionStatusId");

            migrationBuilder.RenameIndex(
                name: "IX_ConsumerDevices_ConsumerId",
                table: "ConsumerDevice",
                newName: "IX_ConsumerDevice_DeletionStatusId");

            migrationBuilder.AlterColumn<Guid>(
                name: "ParentQuestionId",
                table: "DataBrokerQuestions",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "FinancialYearId",
                table: "DataBrokerQuestions",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "QuestionTypeId",
                table: "DataBrokerQuestions",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<byte[]>(
                name: "RowVersion",
                table: "DataBrokerQuestionAnswers",
                type: "rowversion",
                rowVersion: true,
                nullable: false,
                oldClrType: typeof(byte[]),
                oldType: "varbinary(max)");

            migrationBuilder.AlterColumn<byte[]>(
                name: "RowVersion",
                table: "DatabrokerPayments",
                type: "rowversion",
                rowVersion: true,
                nullable: false,
                oldClrType: typeof(byte[]),
                oldType: "varbinary(max)");

            migrationBuilder.AddColumn<string>(
                name: "ReceiptNumber",
                table: "DatabrokerPayments",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AlterColumn<byte[]>(
                name: "RowVersion",
                table: "CppaUsers",
                type: "rowversion",
                rowVersion: true,
                nullable: false,
                oldClrType: typeof(byte[]),
                oldType: "varbinary(max)");

            migrationBuilder.AlterColumn<string>(
                name: "LastName",
                table: "CppaUsers",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "CppaUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Url",
                table: "CppaUsers",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "ZipCode",
                table: "ConsumerZipCodes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10);

            migrationBuilder.AlterColumn<string>(
                name: "UpdatedBy",
                table: "ConsumerZipCodes",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "ConsumerZipCodes",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<Guid>(
                name: "ConsumerGuid",
                table: "ConsumerZipCodes",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<string>(
                name: "UpdatedBy",
                table: "Consumers",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DateOfBirth",
                table: "Consumers",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "Consumers",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<Guid>(
                name: "ConsumerStatusId",
                table: "Consumers",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<string>(
                name: "UpdatedBy",
                table: "ConsumerPhones",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PhoneNumber",
                table: "ConsumerPhones",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "ConsumerPhones",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<Guid>(
                name: "ConsumerGuid",
                table: "ConsumerPhones",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<string>(
                name: "UpdatedBy",
                table: "ConsumerNames",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Suffix",
                table: "ConsumerNames",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "ConsumerNames",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<Guid>(
                name: "ConsumerGuid",
                table: "ConsumerNames",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<string>(
                name: "UpdatedBy",
                table: "ConsumerEmail",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "ConsumerEmail",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<Guid>(
                name: "ConsumerGuid",
                table: "ConsumerEmail",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<string>(
                name: "UpdatedBy",
                table: "ConsumerDevice",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "ConsumerDevice",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<Guid>(
                name: "ConsumerGuid",
                table: "ConsumerDevice",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "DeviceInfo",
                table: "ConsumerDevice",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ConsumerEmail",
                table: "ConsumerEmail",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ConsumerDevice",
                table: "ConsumerDevice",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "ConsumerAgentCodes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RelationShipToIndividualDescription = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConsumerAgentCodes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ConsumerStatus",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StatusDescription = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConsumerStatus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DataBrokerKeyPreferences",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DataBrokerKeyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DataPreferenceCodeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataBrokerKeyPreferences", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DataBrokerKeyPreferences_DataBrokerKey_DataBrokerKeyId",
                        column: x => x.DataBrokerKeyId,
                        principalSchema: "dbo",
                        principalTable: "DataBrokerKey",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DeletionStatus",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StatusDescription = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeletionStatus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StatusType",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StatusType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StatusType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ConsumerAgent",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ConsumerGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RelationshipToIndividualId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BusinessName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConsumerAgent", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConsumerAgent_ConsumerAgentCode",
                        column: x => x.RelationshipToIndividualId,
                        principalTable: "ConsumerAgentCodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConsumerAgent_Consumers_ConsumerGuid",
                        column: x => x.ConsumerGuid,
                        principalTable: "Consumers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ConsumerDeviceDeletionStatus",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DataBrokerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DeviceInfo = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    DeletionStatusId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConsumerDeviceDeletionStatus", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConsumerDeviceDeletionStatus_DataBrokers",
                        column: x => x.DataBrokerId,
                        principalSchema: "dbo",
                        principalTable: "DataBrokers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConsumerDeviceDeletionStatus_DeletionStatus",
                        column: x => x.DeletionStatusId,
                        principalTable: "DeletionStatus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConsumerDeviceDeletionStatus_DropRequests",
                        column: x => x.RequestId,
                        principalSchema: "dbo",
                        principalTable: "DropRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ConsumerEmailDeletionStatus",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DataBrokerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ConsumerEmail = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    DeletionStatusId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConsumerEmailDeletionStatus", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConsumerEmailDeletionStatus_DataBrokers",
                        column: x => x.DataBrokerId,
                        principalSchema: "dbo",
                        principalTable: "DataBrokers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConsumerEmailDeletionStatus_DeletionStatus",
                        column: x => x.DeletionStatusId,
                        principalTable: "DeletionStatus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConsumerEmailDeletionStatus_DropRequests",
                        column: x => x.RequestId,
                        principalSchema: "dbo",
                        principalTable: "DropRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ConsumerNamesDeletionStatus",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DataBrokerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ConsumerName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    DeletionStatusId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HashTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConsumerNamesDeletionStatus", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConsumerNamesDeletionStatus_DataBrokers",
                        column: x => x.DataBrokerId,
                        principalSchema: "dbo",
                        principalTable: "DataBrokers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConsumerNamesDeletionStatus_DeletionStatus",
                        column: x => x.DeletionStatusId,
                        principalTable: "DeletionStatus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConsumerNamesDeletionStatus_DropRequests",
                        column: x => x.RequestId,
                        principalSchema: "dbo",
                        principalTable: "DropRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ConsumerNamesDeletionStatus_LookUpCode",
                        column: x => x.HashTypeId,
                        principalSchema: "dbo",
                        principalTable: "LookUpCode",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ConsumerPhonesDeletionStatus",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DataBrokerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ConsumerPhone = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    DeletionStatusId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConsumerPhonesDeletionStatus", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConsumerPhonesDeletionStatus_DataBrokers",
                        column: x => x.DataBrokerId,
                        principalSchema: "dbo",
                        principalTable: "DataBrokers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConsumerPhonesDeletionStatus_DeletionStatus",
                        column: x => x.DeletionStatusId,
                        principalTable: "DeletionStatus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConsumerPhonesDeletionStatus_DropRequests",
                        column: x => x.RequestId,
                        principalSchema: "dbo",
                        principalTable: "DropRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ConsumerZipCodesDeletionStatus",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DataBrokerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ConsumerZipCode = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    DeletionStatusId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConsumerZipCodesDeletionStatus", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConsumerZipCodesDeletionStatus_DataBrokers",
                        column: x => x.DataBrokerId,
                        principalSchema: "dbo",
                        principalTable: "DataBrokers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConsumerZipCodesDeletionStatus_DeletionStatus",
                        column: x => x.DeletionStatusId,
                        principalTable: "DeletionStatus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConsumerZipCodesDeletionStatus_DropRequests",
                        column: x => x.RequestId,
                        principalSchema: "dbo",
                        principalTable: "DropRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Status",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StatusDescription = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    StatusTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Status", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Status_StatusType_StatusTypeId",
                        column: x => x.StatusTypeId,
                        principalTable: "StatusType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Complaints",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ConsumerGuId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DatabrokerId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CPPAStaffId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ContactFirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ContactLastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ContactMiddleName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ContactSuffix = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    ContactPhoneNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ContactEmail = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ContactReasonId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AdditonalInformation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StatusId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ZendeskTicketID = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Category = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Complaints", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Complaints_LookUpCode_ContactReasonId",
                        column: x => x.ContactReasonId,
                        principalSchema: "dbo",
                        principalTable: "LookUpCode",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Complaints_Status_StatusId",
                        column: x => x.StatusId,
                        principalTable: "Status",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DataDownload",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DataBrokerKeyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StatusId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DownloadAt = table.Column<DateTime>(type: "datetime", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataDownload", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DataDownload_DataBrokerKey",
                        column: x => x.DataBrokerKeyId,
                        principalSchema: "dbo",
                        principalTable: "DataBrokerKey",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DataDownload_Status",
                        column: x => x.StatusId,
                        principalTable: "Status",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DropRequestStatus",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DropRequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DataBrokerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DropRequestStatusId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DatabrokerComments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DropRequestStatus", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DropRequestStatus_DataBrokers_DataBrokerId",
                        column: x => x.DataBrokerId,
                        principalSchema: "dbo",
                        principalTable: "DataBrokers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DropRequestStatus_DropRequests",
                        column: x => x.DropRequestId,
                        principalSchema: "dbo",
                        principalTable: "DropRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DropRequestStatus_Status",
                        column: x => x.DropRequestStatusId,
                        principalTable: "Status",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("4331ecef-3bc2-4979-a1a3-c9d2e7c2bf02"),
                column: "CodeName",
                value: "Label");

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "LookUpType",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "IsActive", "Name", "UpdatedAt", "UpdatedBy" },
                values: new object[,]
                {
                    { new Guid("cd849b5b-89f5-484f-8c96-8294c956d3b7"), new DateTime(2025, 6, 5, 9, 31, 19, 0, DateTimeKind.Unspecified), "System", true, "Country", null, null },
                    { new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), new DateTime(2025, 6, 5, 9, 31, 19, 0, DateTimeKind.Unspecified), "System", true, "State", null, null }
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "LookUpCode",
                columns: new[] { "Id", "CodeName", "CreatedAt", "CreatedBy", "Description", "IsActive", "Order", "StatusTypeId", "UpdatedAt", "UpdatedBy" },
                values: new object[,]
                {
                    { new Guid("01953377-369d-4fa1-86f2-cdb5d0c67f9c"), "DEU", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Germany", true, 6, new Guid("cd849b5b-89f5-484f-8c96-8294c956d3b7"), null, null },
                    { new Guid("04d23ad0-10ae-4f49-876d-7afbbf8f8a03"), "AZ", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Arizona", true, 3, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null },
                    { new Guid("13c4fa61-4a17-4814-a84f-e6f50adc6228"), "PA", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Pennsylvania", true, 38, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null },
                    { new Guid("22db0f7c-8584-44c9-a2b0-f0195f1d6053"), "WV", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "West Virginia", true, 48, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null },
                    { new Guid("257beaec-3a6d-4ac1-8ab6-e9a5e2cb1817"), "GBR", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "United Kingdom", true, 3, new Guid("cd849b5b-89f5-484f-8c96-8294c956d3b7"), null, null },
                    { new Guid("2e12f2c6-4f19-4616-8f43-86befe96f6fc"), "JPN", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Japan", true, 8, new Guid("cd849b5b-89f5-484f-8c96-8294c956d3b7"), null, null },
                    { new Guid("2e4b3c06-e9f7-4f62-a096-48e4651d0767"), "NM", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "New Mexico", true, 31, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null },
                    { new Guid("2fdf3618-9b2a-48ac-afb5-79ed259ff9bb"), "KS", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Kansas", true, 16, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null },
                    { new Guid("31623a3e-013d-44a7-9ca3-3b8aa9e08d1a"), "SD", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "South Dakota", true, 41, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null },
                    { new Guid("36b07ea2-3490-4a36-8fa5-4d1c52855dc9"), "NOR", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Norway", true, 19, new Guid("cd849b5b-89f5-484f-8c96-8294c956d3b7"), null, null },
                    { new Guid("37ef7307-b66b-43dc-a0e4-6f1511240b2a"), "IA", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Iowa", true, 15, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null },
                    { new Guid("38951e66-f9be-4aec-a3c9-040af71f593d"), "ITA", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Italy", true, 13, new Guid("cd849b5b-89f5-484f-8c96-8294c956d3b7"), null, null },
                    { new Guid("3bdb9a7e-cfad-43b0-b992-3b08645f5bfb"), "MT", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Montana", true, 26, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null },
                    { new Guid("3db4ea1e-55b7-4ae9-bbce-283fba21ecbc"), "MD", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Maryland", true, 20, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null },
                    { new Guid("3f659ec3-af98-4be0-ae77-f9d3fca89eb0"), "CHN", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "China", true, 9, new Guid("cd849b5b-89f5-484f-8c96-8294c956d3b7"), null, null },
                    { new Guid("432e9db6-1dba-448d-8086-ea1bc66f10d0"), "OH", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Ohio", true, 35, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null },
                    { new Guid("435f9d82-2ef0-4a7e-91e0-8fa33a7ed8c5"), "VA", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Virginia", true, 46, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null },
                    { new Guid("44a7a83f-82dc-44d5-86c0-f5e78a0f12a2"), "WY", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Wyoming", true, 50, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null },
                    { new Guid("474ec99c-1a5a-4cbc-b286-ebb1d2b049e9"), "CA", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "California", true, 5, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null },
                    { new Guid("496bf6e2-215d-41df-885d-8868806d2fb7"), "ND", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "North Dakota", true, 34, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null },
                    { new Guid("510e47f3-910c-4bc8-8038-84bbb9185823"), "FRA", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "France", true, 7, new Guid("cd849b5b-89f5-484f-8c96-8294c956d3b7"), null, null },
                    { new Guid("515a4e07-d82e-434a-b988-b315ad831e7b"), "OK", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Oklahoma", true, 36, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null },
                    { new Guid("529da96a-54f5-4a5b-af1f-201d84298a58"), "FL", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Florida", true, 9, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null },
                    { new Guid("53886a62-8260-4cc3-b6dd-3a8b16a2b3f1"), "SC", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "South Carolina", true, 40, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null },
                    { new Guid("5572f458-f14b-4bb1-9c7d-d429e4a21e0d"), "AK", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Alaska", true, 2, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null },
                    { new Guid("56aafb16-f657-4185-8a17-df7e6f48a1fa"), "CAN", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Canada", true, 2, new Guid("cd849b5b-89f5-484f-8c96-8294c956d3b7"), null, null },
                    { new Guid("5a02bb27-d4ce-443b-bf73-68249b414dbf"), "TX", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Texas", true, 43, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null },
                    { new Guid("613c5eb2-2d06-4eac-9093-e53e8b9c3c9c"), "MI", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Michigan", true, 22, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null },
                    { new Guid("675edc07-817f-44f1-80a6-5d845435fdce"), "OR", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Oregon", true, 37, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null },
                    { new Guid("6a2c9722-b488-46cd-9990-f411806e8c1d"), "IN", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Indiana", true, 14, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null },
                    { new Guid("6c5a897a-9aec-4ec9-b64b-92d2823d5bff"), "MN", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Minnesota", true, 23, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null },
                    { new Guid("6f35a3c6-34ea-4046-89e8-2d6f3ff0dd13"), "VT", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Vermont", true, 45, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null },
                    { new Guid("7cbc2a3b-4d07-400c-b2f5-cff0288393e7"), "NLD", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Netherlands", true, 17, new Guid("cd849b5b-89f5-484f-8c96-8294c956d3b7"), null, null },
                    { new Guid("7d2cf02f-7fa9-4e0e-8f5e-40de4d67e84d"), "NY", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "New York", true, 32, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null },
                    { new Guid("7f7b573f-1ef7-45f3-b1a6-f288a6fb779d"), "ME", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Maine", true, 19, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null },
                    { new Guid("80dff772-25fb-4327-9b5b-37a992eb5476"), "KY", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Kentucky", true, 17, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null },
                    { new Guid("828de574-4525-4bbf-a625-31b0ec6281a7"), "MS", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Mississippi", true, 24, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null },
                    { new Guid("85578b74-bc41-4d82-8f91-40015badbcb8"), "NH", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "New Hampshire", true, 29, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null },
                    { new Guid("86e336ca-c00d-4d69-bdbd-12558bc62e3e"), "NE", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Nebraska", true, 27, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null },
                    { new Guid("87e7f9d1-d3e3-41cd-9f3a-b6da7978766a"), "UT", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Utah", true, 44, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null },
                    { new Guid("8a1c0512-b9f6-4e70-bdcf-ff67d3e6d628"), "NV", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Nevada", true, 28, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null },
                    { new Guid("8b3026ff-8712-476f-8666-6a7cba4fbd2e"), "TN", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Tennessee", true, 42, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null },
                    { new Guid("921a8d68-b7f8-4e54-a03f-6e2a22d0f251"), "NJ", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "New Jersey", true, 30, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null },
                    { new Guid("928f444f-d011-4889-bc6a-0d85ade22698"), "HI", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Hawaii", true, 11, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null },
                    { new Guid("973c85f4-fb2e-4b9a-95ad-28c4f96d852d"), "MA", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Massachusetts", true, 21, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null },
                    { new Guid("9dada9d2-f061-404f-a50b-f6da8de3c320"), "RUS", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Russia", true, 14, new Guid("cd849b5b-89f5-484f-8c96-8294c956d3b7"), null, null },
                    { new Guid("9e9f1ba7-5a88-4a31-8cc2-3b7e53f23ab0"), "IL", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Illinois", true, 13, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null },
                    { new Guid("a0990047-4b22-439c-bbcf-3961ffbefb16"), "LA", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Louisiana", true, 18, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null },
                    { new Guid("a0e43e17-b42f-4149-b229-66094fa6d169"), "RI", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Rhode Island", true, 39, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null },
                    { new Guid("a701c7d7-9ccc-4917-a4f9-90ddb288249f"), "KOR", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "South Korea", true, 15, new Guid("cd849b5b-89f5-484f-8c96-8294c956d3b7"), null, null },
                    { new Guid("aee93f77-8666-4f75-b8df-ec5751707ec3"), "ZAF", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "South Africa", true, 11, new Guid("cd849b5b-89f5-484f-8c96-8294c956d3b7"), null, null },
                    { new Guid("af5ac8c9-7497-4fa0-9422-a13a0f0c99b8"), "AUS", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Australia", true, 4, new Guid("cd849b5b-89f5-484f-8c96-8294c956d3b7"), null, null },
                    { new Guid("b7ee18a4-1966-4d94-a4ca-1939391969b3"), "GA", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Georgia", true, 10, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null },
                    { new Guid("b8d8de82-5830-478b-91e0-20a36c0f6514"), "NC", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "North Carolina", true, 33, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null },
                    { new Guid("b8e2b089-3f9d-4bcf-91a8-1f2d8aef3ae0"), "USA", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "United States", true, 1, new Guid("cd849b5b-89f5-484f-8c96-8294c956d3b7"), null, null },
                    { new Guid("c156127e-8324-4dde-b28a-3df7afbb7e6f"), "CHE", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Switzerland", true, 20, new Guid("cd849b5b-89f5-484f-8c96-8294c956d3b7"), null, null },
                    { new Guid("cb1ef419-b2fc-4acb-837f-c6cc6789b305"), "MEX", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Mexico", true, 12, new Guid("cd849b5b-89f5-484f-8c96-8294c956d3b7"), null, null },
                    { new Guid("cb38c264-9724-4c97-85d6-fd7e9a52d1db"), "AR", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Arkansas", true, 4, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null },
                    { new Guid("d4a3ca10-2d60-4b1b-bfcc-b93bb3d52606"), "SWE", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Sweden", true, 18, new Guid("cd849b5b-89f5-484f-8c96-8294c956d3b7"), null, null },
                    { new Guid("d6eea8cc-619e-4d60-8735-44b0fae83190"), "BRA", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Brazil", true, 10, new Guid("cd849b5b-89f5-484f-8c96-8294c956d3b7"), null, null },
                    { new Guid("d7ae4151-8c97-4e3d-9777-45d45618e56c"), "ID", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Idaho", true, 12, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null },
                    { new Guid("de9e8f9f-d60a-4f67-9d84-c181329f7794"), "DE", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Delaware", true, 8, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null },
                    { new Guid("e3a56d1a-d2d2-4644-9f62-68fc26ed3239"), "WA", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Washington", true, 47, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null },
                    { new Guid("e44a4bda-4448-4597-a503-9f7b06056890"), "CT", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Connecticut", true, 7, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null },
                    { new Guid("e9f7cdd8-489a-4f93-86f0-5a676f77bb23"), "AL", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Alabama", true, 1, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null },
                    { new Guid("ec722d72-8fbc-42af-ae19-4d26153f2f6a"), "MO", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Missouri", true, 25, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null },
                    { new Guid("f0440b45-1a29-4ff8-8b57-2ea005fdeead"), "CO", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Colorado", true, 6, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null },
                    { new Guid("f08ccc78-2ed0-44a3-b3d2-6e3a959dcd57"), "IND", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "India", true, 5, new Guid("cd849b5b-89f5-484f-8c96-8294c956d3b7"), null, null },
                    { new Guid("f345f7e4-cbdc-430e-8237-e97ba5a48687"), "ESP", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Spain", true, 16, new Guid("cd849b5b-89f5-484f-8c96-8294c956d3b7"), null, null },
                    { new Guid("fad1203a-98a6-471b-989e-38ec9511b9f7"), "WI", new DateTime(2025, 5, 23, 8, 11, 48, 487, DateTimeKind.Unspecified), "System", "Wisconsin", true, 49, new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"), null, null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_DataBrokers_ParentDatabrokerId",
                schema: "dbo",
                table: "DataBrokers",
                column: "ParentDatabrokerId");

            migrationBuilder.CreateIndex(
                name: "IX_DataBrokerQuestions_FinancialYearId",
                table: "DataBrokerQuestions",
                column: "FinancialYearId");

            migrationBuilder.CreateIndex(
                name: "IX_DataBrokerQuestions_ParentQuestionId",
                table: "DataBrokerQuestions",
                column: "ParentQuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_DataBrokerQuestions_QuestionTypeId",
                table: "DataBrokerQuestions",
                column: "QuestionTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_DatabrokerPayments_PaymentTypeId",
                table: "DatabrokerPayments",
                column: "PaymentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumerZipCodes_ConsumerGuid",
                table: "ConsumerZipCodes",
                column: "ConsumerGuid");

            migrationBuilder.CreateIndex(
                name: "IX_Consumers_ConsumerStatusId",
                table: "Consumers",
                column: "ConsumerStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumerPhones_ConsumerGuid",
                table: "ConsumerPhones",
                column: "ConsumerGuid");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumerNames_ConsumerGuid",
                table: "ConsumerNames",
                column: "ConsumerGuid");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumerEmail_ConsumerGuid",
                table: "ConsumerEmail",
                column: "ConsumerGuid");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumerDevice_ConsumerGuid",
                table: "ConsumerDevice",
                column: "ConsumerGuid");

            migrationBuilder.CreateIndex(
                name: "IX_Complaints_ContactReasonId",
                table: "Complaints",
                column: "ContactReasonId");

            migrationBuilder.CreateIndex(
                name: "IX_Complaints_StatusId",
                table: "Complaints",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumerAgent_ConsumerGuid",
                table: "ConsumerAgent",
                column: "ConsumerGuid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ConsumerAgent_RelationshipToIndividualId",
                table: "ConsumerAgent",
                column: "RelationshipToIndividualId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumerDeviceDeletionStatus_DataBrokerId",
                table: "ConsumerDeviceDeletionStatus",
                column: "DataBrokerId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumerDeviceDeletionStatus_DeletionStatusId",
                table: "ConsumerDeviceDeletionStatus",
                column: "DeletionStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumerDeviceDeletionStatus_RequestId",
                table: "ConsumerDeviceDeletionStatus",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumerEmailDeletionStatus_DataBrokerId",
                table: "ConsumerEmailDeletionStatus",
                column: "DataBrokerId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumerEmailDeletionStatus_DeletionStatusId",
                table: "ConsumerEmailDeletionStatus",
                column: "DeletionStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumerEmailDeletionStatus_RequestId",
                table: "ConsumerEmailDeletionStatus",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumerNamesDeletionStatus_DataBrokerId",
                table: "ConsumerNamesDeletionStatus",
                column: "DataBrokerId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumerNamesDeletionStatus_DeletionStatusId",
                table: "ConsumerNamesDeletionStatus",
                column: "DeletionStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumerNamesDeletionStatus_HashTypeId",
                table: "ConsumerNamesDeletionStatus",
                column: "HashTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumerNamesDeletionStatus_RequestId",
                table: "ConsumerNamesDeletionStatus",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumerPhonesDeletionStatus_DataBrokerId",
                table: "ConsumerPhonesDeletionStatus",
                column: "DataBrokerId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumerPhonesDeletionStatus_DeletionStatusId",
                table: "ConsumerPhonesDeletionStatus",
                column: "DeletionStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumerPhonesDeletionStatus_RequestId",
                table: "ConsumerPhonesDeletionStatus",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumerZipCodesDeletionStatus_DataBrokerId",
                table: "ConsumerZipCodesDeletionStatus",
                column: "DataBrokerId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumerZipCodesDeletionStatus_DeletionStatusId",
                table: "ConsumerZipCodesDeletionStatus",
                column: "DeletionStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumerZipCodesDeletionStatus_RequestId",
                table: "ConsumerZipCodesDeletionStatus",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_DataBrokerKeyPreferences_DataBrokerKeyId",
                schema: "dbo",
                table: "DataBrokerKeyPreferences",
                column: "DataBrokerKeyId");

            migrationBuilder.CreateIndex(
                name: "IX_DataDownload_DataBrokerKeyId",
                schema: "dbo",
                table: "DataDownload",
                column: "DataBrokerKeyId");

            migrationBuilder.CreateIndex(
                name: "IX_DataDownload_StatusId",
                schema: "dbo",
                table: "DataDownload",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_DropRequestStatus_DataBrokerId",
                table: "DropRequestStatus",
                column: "DataBrokerId");

            migrationBuilder.CreateIndex(
                name: "IX_DropRequestStatus_DropRequestId",
                table: "DropRequestStatus",
                column: "DropRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_DropRequestStatus_DropRequestStatusId",
                table: "DropRequestStatus",
                column: "DropRequestStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Status_StatusTypeId",
                table: "Status",
                column: "StatusTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_ConsumerDevice_Consumers_ConsumerGuid",
                table: "ConsumerDevice",
                column: "ConsumerGuid",
                principalTable: "Consumers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ConsumerDevice_DeletionStatus_DeletionStatusId",
                table: "ConsumerDevice",
                column: "DeletionStatusId",
                principalTable: "DeletionStatus",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ConsumerEmail_Consumers_ConsumerGuid",
                table: "ConsumerEmail",
                column: "ConsumerGuid",
                principalTable: "Consumers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ConsumerEmail_DeletionStatus_DeletionStatusId",
                table: "ConsumerEmail",
                column: "DeletionStatusId",
                principalTable: "DeletionStatus",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ConsumerNames_Consumers_ConsumerGuid",
                table: "ConsumerNames",
                column: "ConsumerGuid",
                principalTable: "Consumers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ConsumerNames_DeletionStatus_DeletionStatusId",
                table: "ConsumerNames",
                column: "DeletionStatusId",
                principalTable: "DeletionStatus",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ConsumerPhones_Consumers_ConsumerGuid",
                table: "ConsumerPhones",
                column: "ConsumerGuid",
                principalTable: "Consumers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ConsumerPhones_DeletionStatus_DeletionStatusId",
                table: "ConsumerPhones",
                column: "DeletionStatusId",
                principalTable: "DeletionStatus",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Consumers_ConsumerStatus_ConsumerStatusId",
                table: "Consumers",
                column: "ConsumerStatusId",
                principalTable: "ConsumerStatus",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ConsumerZipCodes_Consumers_ConsumerGuid",
                table: "ConsumerZipCodes",
                column: "ConsumerGuid",
                principalTable: "Consumers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ConsumerZipCodes_DeletionStatus_DeletionStatusId",
                table: "ConsumerZipCodes",
                column: "DeletionStatusId",
                principalTable: "DeletionStatus",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DatabrokerPayments_FinancialYear_FinancialYearId",
                table: "DatabrokerPayments",
                column: "FinancialYearId",
                principalSchema: "dbo",
                principalTable: "FinancialYear",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DatabrokerPayments_LookUpCode_PaymentStatusId",
                table: "DatabrokerPayments",
                column: "PaymentStatusId",
                principalSchema: "dbo",
                principalTable: "LookUpCode",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DatabrokerPayments_LookUpCode_PaymentTypeId",
                table: "DatabrokerPayments",
                column: "PaymentTypeId",
                principalSchema: "dbo",
                principalTable: "LookUpCode",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DataBrokerQuestions_DataBrokerQuestions_ParentQuestionId",
                table: "DataBrokerQuestions",
                column: "ParentQuestionId",
                principalTable: "DataBrokerQuestions",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DataBrokerQuestions_FinancialYear_FinancialYearId",
                table: "DataBrokerQuestions",
                column: "FinancialYearId",
                principalSchema: "dbo",
                principalTable: "FinancialYear",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DataBrokerQuestions_LookUpCode_QuestionTypeId",
                table: "DataBrokerQuestions",
                column: "QuestionTypeId",
                principalSchema: "dbo",
                principalTable: "LookUpCode",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DataBrokers_DataBrokers_ParentDatabrokerId",
                schema: "dbo",
                table: "DataBrokers",
                column: "ParentDatabrokerId",
                principalSchema: "dbo",
                principalTable: "DataBrokers",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_DropRequestExcludedDataBrokers_DataBrokers_DataBrokerId",
                schema: "dbo",
                table: "DropRequestExcludedDataBrokers",
                column: "DataBrokerId",
                principalSchema: "dbo",
                principalTable: "DataBrokers",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DropRequestExcludedDataBrokers_DropRequests_DropRequestId",
                schema: "dbo",
                table: "DropRequestExcludedDataBrokers",
                column: "DropRequestId",
                principalSchema: "dbo",
                principalTable: "DropRequests",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DropRequests_Consumers_ConsumerGuid",
                schema: "dbo",
                table: "DropRequests",
                column: "ConsumerGuid",
                principalTable: "Consumers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DropRequests_Status",
                schema: "dbo",
                table: "DropRequests",
                column: "DropRequestStatusId",
                principalTable: "Status",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ConsumerDevice_Consumers_ConsumerGuid",
                table: "ConsumerDevice");

            migrationBuilder.DropForeignKey(
                name: "FK_ConsumerDevice_DeletionStatus_DeletionStatusId",
                table: "ConsumerDevice");

            migrationBuilder.DropForeignKey(
                name: "FK_ConsumerEmail_Consumers_ConsumerGuid",
                table: "ConsumerEmail");

            migrationBuilder.DropForeignKey(
                name: "FK_ConsumerEmail_DeletionStatus_DeletionStatusId",
                table: "ConsumerEmail");

            migrationBuilder.DropForeignKey(
                name: "FK_ConsumerNames_Consumers_ConsumerGuid",
                table: "ConsumerNames");

            migrationBuilder.DropForeignKey(
                name: "FK_ConsumerNames_DeletionStatus_DeletionStatusId",
                table: "ConsumerNames");

            migrationBuilder.DropForeignKey(
                name: "FK_ConsumerPhones_Consumers_ConsumerGuid",
                table: "ConsumerPhones");

            migrationBuilder.DropForeignKey(
                name: "FK_ConsumerPhones_DeletionStatus_DeletionStatusId",
                table: "ConsumerPhones");

            migrationBuilder.DropForeignKey(
                name: "FK_Consumers_ConsumerStatus_ConsumerStatusId",
                table: "Consumers");

            migrationBuilder.DropForeignKey(
                name: "FK_ConsumerZipCodes_Consumers_ConsumerGuid",
                table: "ConsumerZipCodes");

            migrationBuilder.DropForeignKey(
                name: "FK_ConsumerZipCodes_DeletionStatus_DeletionStatusId",
                table: "ConsumerZipCodes");

            migrationBuilder.DropForeignKey(
                name: "FK_DatabrokerPayments_FinancialYear_FinancialYearId",
                table: "DatabrokerPayments");

            migrationBuilder.DropForeignKey(
                name: "FK_DatabrokerPayments_LookUpCode_PaymentStatusId",
                table: "DatabrokerPayments");

            migrationBuilder.DropForeignKey(
                name: "FK_DatabrokerPayments_LookUpCode_PaymentTypeId",
                table: "DatabrokerPayments");

            migrationBuilder.DropForeignKey(
                name: "FK_DataBrokerQuestions_DataBrokerQuestions_ParentQuestionId",
                table: "DataBrokerQuestions");

            migrationBuilder.DropForeignKey(
                name: "FK_DataBrokerQuestions_FinancialYear_FinancialYearId",
                table: "DataBrokerQuestions");

            migrationBuilder.DropForeignKey(
                name: "FK_DataBrokerQuestions_LookUpCode_QuestionTypeId",
                table: "DataBrokerQuestions");

            migrationBuilder.DropForeignKey(
                name: "FK_DataBrokers_DataBrokers_ParentDatabrokerId",
                schema: "dbo",
                table: "DataBrokers");

            migrationBuilder.DropForeignKey(
                name: "FK_DropRequestExcludedDataBrokers_DataBrokers_DataBrokerId",
                schema: "dbo",
                table: "DropRequestExcludedDataBrokers");

            migrationBuilder.DropForeignKey(
                name: "FK_DropRequestExcludedDataBrokers_DropRequests_DropRequestId",
                schema: "dbo",
                table: "DropRequestExcludedDataBrokers");

            migrationBuilder.DropForeignKey(
                name: "FK_DropRequests_Consumers_ConsumerGuid",
                schema: "dbo",
                table: "DropRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_DropRequests_Status",
                schema: "dbo",
                table: "DropRequests");

            migrationBuilder.DropTable(
                name: "Complaints");

            migrationBuilder.DropTable(
                name: "ConsumerAgent");

            migrationBuilder.DropTable(
                name: "ConsumerDeviceDeletionStatus");

            migrationBuilder.DropTable(
                name: "ConsumerEmailDeletionStatus");

            migrationBuilder.DropTable(
                name: "ConsumerNamesDeletionStatus");

            migrationBuilder.DropTable(
                name: "ConsumerPhonesDeletionStatus");

            migrationBuilder.DropTable(
                name: "ConsumerStatus");

            migrationBuilder.DropTable(
                name: "ConsumerZipCodesDeletionStatus");

            migrationBuilder.DropTable(
                name: "DataBrokerKeyPreferences",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "DataDownload",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "DropRequestStatus");

            migrationBuilder.DropTable(
                name: "ConsumerAgentCodes");

            migrationBuilder.DropTable(
                name: "DeletionStatus");

            migrationBuilder.DropTable(
                name: "Status");

            migrationBuilder.DropTable(
                name: "StatusType");

            migrationBuilder.DropIndex(
                name: "IX_DataBrokers_ParentDatabrokerId",
                schema: "dbo",
                table: "DataBrokers");

            migrationBuilder.DropIndex(
                name: "IX_DataBrokerQuestions_FinancialYearId",
                table: "DataBrokerQuestions");

            migrationBuilder.DropIndex(
                name: "IX_DataBrokerQuestions_ParentQuestionId",
                table: "DataBrokerQuestions");

            migrationBuilder.DropIndex(
                name: "IX_DataBrokerQuestions_QuestionTypeId",
                table: "DataBrokerQuestions");

            migrationBuilder.DropIndex(
                name: "IX_DatabrokerPayments_PaymentTypeId",
                table: "DatabrokerPayments");

            migrationBuilder.DropIndex(
                name: "IX_ConsumerZipCodes_ConsumerGuid",
                table: "ConsumerZipCodes");

            migrationBuilder.DropIndex(
                name: "IX_Consumers_ConsumerStatusId",
                table: "Consumers");

            migrationBuilder.DropIndex(
                name: "IX_ConsumerPhones_ConsumerGuid",
                table: "ConsumerPhones");

            migrationBuilder.DropIndex(
                name: "IX_ConsumerNames_ConsumerGuid",
                table: "ConsumerNames");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ConsumerEmail",
                table: "ConsumerEmail");

            migrationBuilder.DropIndex(
                name: "IX_ConsumerEmail_ConsumerGuid",
                table: "ConsumerEmail");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ConsumerDevice",
                table: "ConsumerDevice");

            migrationBuilder.DropIndex(
                name: "IX_ConsumerDevice_ConsumerGuid",
                table: "ConsumerDevice");

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("01953377-369d-4fa1-86f2-cdb5d0c67f9c"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("04d23ad0-10ae-4f49-876d-7afbbf8f8a03"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("13c4fa61-4a17-4814-a84f-e6f50adc6228"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("22db0f7c-8584-44c9-a2b0-f0195f1d6053"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("257beaec-3a6d-4ac1-8ab6-e9a5e2cb1817"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("2e12f2c6-4f19-4616-8f43-86befe96f6fc"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("2e4b3c06-e9f7-4f62-a096-48e4651d0767"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("2fdf3618-9b2a-48ac-afb5-79ed259ff9bb"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("31623a3e-013d-44a7-9ca3-3b8aa9e08d1a"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("36b07ea2-3490-4a36-8fa5-4d1c52855dc9"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("37ef7307-b66b-43dc-a0e4-6f1511240b2a"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("38951e66-f9be-4aec-a3c9-040af71f593d"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("3bdb9a7e-cfad-43b0-b992-3b08645f5bfb"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("3db4ea1e-55b7-4ae9-bbce-283fba21ecbc"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("3f659ec3-af98-4be0-ae77-f9d3fca89eb0"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("432e9db6-1dba-448d-8086-ea1bc66f10d0"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("435f9d82-2ef0-4a7e-91e0-8fa33a7ed8c5"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("44a7a83f-82dc-44d5-86c0-f5e78a0f12a2"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("474ec99c-1a5a-4cbc-b286-ebb1d2b049e9"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("496bf6e2-215d-41df-885d-8868806d2fb7"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("510e47f3-910c-4bc8-8038-84bbb9185823"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("515a4e07-d82e-434a-b988-b315ad831e7b"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("529da96a-54f5-4a5b-af1f-201d84298a58"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("53886a62-8260-4cc3-b6dd-3a8b16a2b3f1"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("5572f458-f14b-4bb1-9c7d-d429e4a21e0d"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("56aafb16-f657-4185-8a17-df7e6f48a1fa"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("5a02bb27-d4ce-443b-bf73-68249b414dbf"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("613c5eb2-2d06-4eac-9093-e53e8b9c3c9c"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("675edc07-817f-44f1-80a6-5d845435fdce"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("6a2c9722-b488-46cd-9990-f411806e8c1d"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("6c5a897a-9aec-4ec9-b64b-92d2823d5bff"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("6f35a3c6-34ea-4046-89e8-2d6f3ff0dd13"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("7cbc2a3b-4d07-400c-b2f5-cff0288393e7"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("7d2cf02f-7fa9-4e0e-8f5e-40de4d67e84d"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("7f7b573f-1ef7-45f3-b1a6-f288a6fb779d"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("80dff772-25fb-4327-9b5b-37a992eb5476"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("828de574-4525-4bbf-a625-31b0ec6281a7"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("85578b74-bc41-4d82-8f91-40015badbcb8"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("86e336ca-c00d-4d69-bdbd-12558bc62e3e"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("87e7f9d1-d3e3-41cd-9f3a-b6da7978766a"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("8a1c0512-b9f6-4e70-bdcf-ff67d3e6d628"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("8b3026ff-8712-476f-8666-6a7cba4fbd2e"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("921a8d68-b7f8-4e54-a03f-6e2a22d0f251"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("928f444f-d011-4889-bc6a-0d85ade22698"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("973c85f4-fb2e-4b9a-95ad-28c4f96d852d"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("9dada9d2-f061-404f-a50b-f6da8de3c320"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("9e9f1ba7-5a88-4a31-8cc2-3b7e53f23ab0"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("a0990047-4b22-439c-bbcf-3961ffbefb16"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("a0e43e17-b42f-4149-b229-66094fa6d169"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("a701c7d7-9ccc-4917-a4f9-90ddb288249f"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("aee93f77-8666-4f75-b8df-ec5751707ec3"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("af5ac8c9-7497-4fa0-9422-a13a0f0c99b8"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("b7ee18a4-1966-4d94-a4ca-1939391969b3"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("b8d8de82-5830-478b-91e0-20a36c0f6514"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("b8e2b089-3f9d-4bcf-91a8-1f2d8aef3ae0"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("c156127e-8324-4dde-b28a-3df7afbb7e6f"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("cb1ef419-b2fc-4acb-837f-c6cc6789b305"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("cb38c264-9724-4c97-85d6-fd7e9a52d1db"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("d4a3ca10-2d60-4b1b-bfcc-b93bb3d52606"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("d6eea8cc-619e-4d60-8735-44b0fae83190"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("d7ae4151-8c97-4e3d-9777-45d45618e56c"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("de9e8f9f-d60a-4f67-9d84-c181329f7794"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("e3a56d1a-d2d2-4644-9f62-68fc26ed3239"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("e44a4bda-4448-4597-a503-9f7b06056890"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("e9f7cdd8-489a-4f93-86f0-5a676f77bb23"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("ec722d72-8fbc-42af-ae19-4d26153f2f6a"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("f0440b45-1a29-4ff8-8b57-2ea005fdeead"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("f08ccc78-2ed0-44a3-b3d2-6e3a959dcd57"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("f345f7e4-cbdc-430e-8237-e97ba5a48687"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("fad1203a-98a6-471b-989e-38ec9511b9f7"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpType",
                keyColumn: "Id",
                keyValue: new Guid("cd849b5b-89f5-484f-8c96-8294c956d3b7"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpType",
                keyColumn: "Id",
                keyValue: new Guid("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"));

            migrationBuilder.DropColumn(
                name: "FinancialYearId",
                table: "DataBrokerQuestions");

            migrationBuilder.DropColumn(
                name: "QuestionTypeId",
                table: "DataBrokerQuestions");

            migrationBuilder.DropColumn(
                name: "ReceiptNumber",
                table: "DatabrokerPayments");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "CppaUsers");

            migrationBuilder.DropColumn(
                name: "Url",
                table: "CppaUsers");

            migrationBuilder.DropColumn(
                name: "ConsumerGuid",
                table: "ConsumerZipCodes");

            migrationBuilder.DropColumn(
                name: "ConsumerStatusId",
                table: "Consumers");

            migrationBuilder.DropColumn(
                name: "ConsumerGuid",
                table: "ConsumerPhones");

            migrationBuilder.DropColumn(
                name: "ConsumerGuid",
                table: "ConsumerNames");

            migrationBuilder.DropColumn(
                name: "ConsumerGuid",
                table: "ConsumerEmail");

            migrationBuilder.DropColumn(
                name: "ConsumerGuid",
                table: "ConsumerDevice");

            migrationBuilder.DropColumn(
                name: "DeviceInfo",
                table: "ConsumerDevice");

            migrationBuilder.RenameTable(
                name: "ConsumerEmail",
                newName: "ConsumerEmails");

            migrationBuilder.RenameTable(
                name: "ConsumerDevice",
                newName: "ConsumerDevices");

            migrationBuilder.RenameColumn(
                name: "DropRequestStatusId",
                schema: "dbo",
                table: "DropRequests",
                newName: "StatusCodeId");

            migrationBuilder.RenameColumn(
                name: "ConsumerGuid",
                schema: "dbo",
                table: "DropRequests",
                newName: "ConsumerId");

            migrationBuilder.RenameIndex(
                name: "IX_DropRequests_DropRequestStatusId",
                schema: "dbo",
                table: "DropRequests",
                newName: "IX_DropRequests_StatusCodeId");

            migrationBuilder.RenameIndex(
                name: "IX_DropRequests_ConsumerGuid",
                schema: "dbo",
                table: "DropRequests",
                newName: "IX_DropRequests_ConsumerId");

            migrationBuilder.RenameColumn(
                name: "QuestionAnswers",
                table: "DataBrokerQuestionAnswers",
                newName: "QuestionAnwers");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "CppaUsers",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "DeletionStatusId",
                table: "ConsumerZipCodes",
                newName: "ConsumerId");

            migrationBuilder.RenameIndex(
                name: "IX_ConsumerZipCodes_DeletionStatusId",
                table: "ConsumerZipCodes",
                newName: "IX_ConsumerZipCodes_ConsumerId");

            migrationBuilder.RenameColumn(
                name: "DeletionStatusId",
                table: "ConsumerPhones",
                newName: "ConsumerId");

            migrationBuilder.RenameIndex(
                name: "IX_ConsumerPhones_DeletionStatusId",
                table: "ConsumerPhones",
                newName: "IX_ConsumerPhones_ConsumerId");

            migrationBuilder.RenameColumn(
                name: "DeletionStatusId",
                table: "ConsumerNames",
                newName: "ConsumerId");

            migrationBuilder.RenameIndex(
                name: "IX_ConsumerNames_DeletionStatusId",
                table: "ConsumerNames",
                newName: "IX_ConsumerNames_ConsumerId");

            migrationBuilder.RenameColumn(
                name: "DeletionStatusId",
                table: "ConsumerEmails",
                newName: "ConsumerId");

            migrationBuilder.RenameIndex(
                name: "IX_ConsumerEmail_DeletionStatusId",
                table: "ConsumerEmails",
                newName: "IX_ConsumerEmails_ConsumerId");

            migrationBuilder.RenameColumn(
                name: "DeletionStatusId",
                table: "ConsumerDevices",
                newName: "ConsumerId");

            migrationBuilder.RenameIndex(
                name: "IX_ConsumerDevice_DeletionStatusId",
                table: "ConsumerDevices",
                newName: "IX_ConsumerDevices_ConsumerId");

            migrationBuilder.AlterColumn<int>(
                name: "ParentQuestionId",
                table: "DataBrokerQuestions",
                type: "int",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "QuestionType",
                table: "DataBrokerQuestions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "QuestionsYear",
                table: "DataBrokerQuestions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<byte[]>(
                name: "RowVersion",
                table: "DataBrokerQuestionAnswers",
                type: "varbinary(max)",
                nullable: false,
                oldClrType: typeof(byte[]),
                oldType: "rowversion",
                oldRowVersion: true);

            migrationBuilder.AlterColumn<byte[]>(
                name: "RowVersion",
                table: "DatabrokerPayments",
                type: "varbinary(max)",
                nullable: false,
                oldClrType: typeof(byte[]),
                oldType: "rowversion",
                oldRowVersion: true);

            migrationBuilder.AlterColumn<byte[]>(
                name: "RowVersion",
                table: "CppaUsers",
                type: "varbinary(max)",
                nullable: false,
                oldClrType: typeof(byte[]),
                oldType: "rowversion",
                oldRowVersion: true);

            migrationBuilder.AlterColumn<string>(
                name: "LastName",
                table: "CppaUsers",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "ZipCode",
                table: "ConsumerZipCodes",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "UpdatedBy",
                table: "ConsumerZipCodes",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "ConsumerZipCodes",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "UpdatedBy",
                table: "Consumers",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DateOfBirth",
                table: "Consumers",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "Consumers",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "UpdatedBy",
                table: "ConsumerPhones",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PhoneNumber",
                table: "ConsumerPhones",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "ConsumerPhones",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "UpdatedBy",
                table: "ConsumerNames",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Suffix",
                table: "ConsumerNames",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "ConsumerNames",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AddColumn<Guid>(
                name: "LookUpCodeId",
                table: "ConsumerNames",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UpdatedBy",
                table: "ConsumerEmails",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "ConsumerEmails",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "UpdatedBy",
                table: "ConsumerDevices",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "ConsumerDevices",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AddColumn<string>(
                name: "DeviceIdentifier",
                table: "ConsumerDevices",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "LookUpCodeId",
                table: "ConsumerDevices",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_ConsumerEmails",
                table: "ConsumerEmails",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ConsumerDevices",
                table: "ConsumerDevices",
                column: "Id");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("4331ecef-3bc2-4979-a1a3-c9d2e7c2bf02"),
                column: "CodeName",
                value: "Lable");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumerNames_LookUpCodeId",
                table: "ConsumerNames",
                column: "LookUpCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumerDevices_LookUpCodeId",
                table: "ConsumerDevices",
                column: "LookUpCodeId");

            migrationBuilder.AddForeignKey(
                name: "FK_ConsumerDevices_Consumers_ConsumerId",
                table: "ConsumerDevices",
                column: "ConsumerId",
                principalTable: "Consumers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ConsumerDevices_LookUpCode_LookUpCodeId",
                table: "ConsumerDevices",
                column: "LookUpCodeId",
                principalSchema: "dbo",
                principalTable: "LookUpCode",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ConsumerEmails_Consumers_ConsumerId",
                table: "ConsumerEmails",
                column: "ConsumerId",
                principalTable: "Consumers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ConsumerNames_Consumers_ConsumerId",
                table: "ConsumerNames",
                column: "ConsumerId",
                principalTable: "Consumers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ConsumerNames_LookUpCode_LookUpCodeId",
                table: "ConsumerNames",
                column: "LookUpCodeId",
                principalSchema: "dbo",
                principalTable: "LookUpCode",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ConsumerPhones_Consumers_ConsumerId",
                table: "ConsumerPhones",
                column: "ConsumerId",
                principalTable: "Consumers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ConsumerZipCodes_Consumers_ConsumerId",
                table: "ConsumerZipCodes",
                column: "ConsumerId",
                principalTable: "Consumers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DatabrokerPayments_FinancialYear_FinancialYearId",
                table: "DatabrokerPayments",
                column: "FinancialYearId",
                principalSchema: "dbo",
                principalTable: "FinancialYear",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DatabrokerPayments_LookUpCode_PaymentStatusId",
                table: "DatabrokerPayments",
                column: "PaymentStatusId",
                principalSchema: "dbo",
                principalTable: "LookUpCode",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DropRequestExcludedDataBrokers_DataBrokers_DataBrokerId",
                schema: "dbo",
                table: "DropRequestExcludedDataBrokers",
                column: "DataBrokerId",
                principalSchema: "dbo",
                principalTable: "DataBrokers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DropRequestExcludedDataBrokers_DropRequests_DropRequestId",
                schema: "dbo",
                table: "DropRequestExcludedDataBrokers",
                column: "DropRequestId",
                principalSchema: "dbo",
                principalTable: "DropRequests",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DropRequests_Consumers_ConsumerId",
                schema: "dbo",
                table: "DropRequests",
                column: "ConsumerId",
                principalTable: "Consumers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DropRequests_LookUpCode_StatusCodeId",
                schema: "dbo",
                table: "DropRequests",
                column: "StatusCodeId",
                principalSchema: "dbo",
                principalTable: "LookUpCode",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
