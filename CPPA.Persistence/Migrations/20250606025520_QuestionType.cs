using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CPPA.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class QuestionType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "dbo",
                table: "LookUpType",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "IsActive", "Name", "UpdatedAt", "UpdatedBy" },
                values: new object[] { new Guid("3066b52b-82d7-4445-a3cf-9c3d42ef4fde"), new DateTime(2025, 6, 5, 9, 31, 19, 0, DateTimeKind.Unspecified), "System", true, "QuestionsAnswersType", null, null });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "LookUpCode",
                columns: new[] { "Id", "CodeName", "CreatedAt", "CreatedBy", "Description", "IsActive", "Order", "StatusTypeId", "UpdatedAt", "UpdatedBy" },
                values: new object[,]
                {
                    { new Guid("10ab5f4f-85c4-4c95-bbbc-f249d446dcb6"), "Checkbox", new DateTime(2025, 5, 23, 9, 33, 55, 157, DateTimeKind.Unspecified), "System", null, true, 1, new Guid("3066b52b-82d7-4445-a3cf-9c3d42ef4fde"), null, null },
                    { new Guid("1b7bea06-dd3b-4683-8415-652533bd6596"), "Textbox", new DateTime(2025, 5, 23, 9, 33, 55, 157, DateTimeKind.Unspecified), "System", null, true, 7, new Guid("3066b52b-82d7-4445-a3cf-9c3d42ef4fde"), null, null },
                    { new Guid("4331ecef-3bc2-4979-a1a3-c9d2e7c2bf02"), "Label", new DateTime(2025, 5, 23, 9, 33, 55, 157, DateTimeKind.Unspecified), "System", null, true, 4, new Guid("3066b52b-82d7-4445-a3cf-9c3d42ef4fde"), null, null },
                    { new Guid("452d8697-4e15-47e8-a1b1-a838cffd0b0e"), "Textarea", new DateTime(2025, 5, 23, 9, 33, 55, 157, DateTimeKind.Unspecified), "System", null, true, 6, new Guid("3066b52b-82d7-4445-a3cf-9c3d42ef4fde"), null, null },
                    { new Guid("7c0f9113-0d8e-48e6-a5b1-6cfd9d2c1d06"), "Hyperlink", new DateTime(2025, 5, 23, 9, 33, 55, 157, DateTimeKind.Unspecified), "System", null, true, 3, new Guid("3066b52b-82d7-4445-a3cf-9c3d42ef4fde"), null, null },
                    { new Guid("8babf7d6-482c-4b6e-8387-d54a1f048415"), "Date", new DateTime(2025, 5, 23, 9, 33, 55, 157, DateTimeKind.Unspecified), "System", null, true, 2, new Guid("3066b52b-82d7-4445-a3cf-9c3d42ef4fde"), null, null },
                    { new Guid("cc656f94-5832-4ec8-bba5-dc642721a62d"), "Number", new DateTime(2025, 5, 23, 9, 33, 55, 157, DateTimeKind.Unspecified), "System", null, true, 5, new Guid("3066b52b-82d7-4445-a3cf-9c3d42ef4fde"), null, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("10ab5f4f-85c4-4c95-bbbc-f249d446dcb6"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("1b7bea06-dd3b-4683-8415-652533bd6596"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("4331ecef-3bc2-4979-a1a3-c9d2e7c2bf02"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("452d8697-4e15-47e8-a1b1-a838cffd0b0e"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("7c0f9113-0d8e-48e6-a5b1-6cfd9d2c1d06"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("8babf7d6-482c-4b6e-8387-d54a1f048415"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpCode",
                keyColumn: "Id",
                keyValue: new Guid("cc656f94-5832-4ec8-bba5-dc642721a62d"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "LookUpType",
                keyColumn: "Id",
                keyValue: new Guid("3066b52b-82d7-4445-a3cf-9c3d42ef4fde"));
        }
    }
}
