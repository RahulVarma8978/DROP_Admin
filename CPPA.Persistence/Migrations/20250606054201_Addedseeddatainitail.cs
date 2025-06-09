using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CPPA.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Addedseeddatainitail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "LookUpType",
                keyColumn: "Id",
                keyValue: new Guid("3066b52b-82d7-4445-a3cf-9c3d42ef4fde"),
                column: "Name",
                value: "QuestionType");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
