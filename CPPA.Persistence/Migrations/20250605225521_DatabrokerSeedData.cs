using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CPPA.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class DatabrokerSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "dbo",
                table: "DataBrokers",
                columns: new[] { "id", "Address", "BusinessName", "CreatedAt", "CreatedBy", "FinancialYearId", "LookUpTypeId", "OrganizationName", "PointOfContactEmailAddress", "PointOfContactFirstName", "PointOfContactLastName", "PointOfContactMidddleName", "PointOfContactPhoneNumber", "PrimaryAddressComments", "PrimaryEmailAddress", "PrimaryPhoneNumber", "PrimaryWebSite", "StatusCodeId", "UpdatedAt", "UpdatedBy" },
                values: new object[] { new Guid("9c2b17c1-ff9e-4f79-a43d-9823c1f4a99e"), "10833 Folsom Blvd, Silicon Valley, CA 94043", "Tech Solutions LLC", new DateTime(2025, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc), "System", new Guid("aa1d3c92-bb8e-4bc7-b8de-f5414e2a2b35"), null, "Tech Solutions", "tony.luke@test.com", "Luke", "Tony", "", "+1-916-765-4321", "Main office, building A", "reachout@test.com", "+1-900-234-4567", "https://www.techsolutions.com", new Guid("d9bad653-4943-4800-ac5e-a984ef8fdf6e"), null, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "DataBrokers",
                keyColumn: "id",
                keyValue: new Guid("9c2b17c1-ff9e-4f79-a43d-9823c1f4a99e"));
        }
    }
}
