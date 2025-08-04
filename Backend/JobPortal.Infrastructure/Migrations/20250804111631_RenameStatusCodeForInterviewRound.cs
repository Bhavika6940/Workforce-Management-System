using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobPortal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RenameStatusCodeForInterviewRound : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InterviewRounds_MasterCodes_StatusId",
                table: "InterviewRounds");

            migrationBuilder.DropIndex(
                name: "IX_InterviewRounds_StatusId",
                table: "InterviewRounds");

            migrationBuilder.DropColumn(
                name: "StatusId",
                table: "InterviewRounds");

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 16, 46, 30, 649, DateTimeKind.Local).AddTicks(5184), new DateTime(2025, 8, 4, 16, 46, 30, 649, DateTimeKind.Local).AddTicks(5185) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 16, 46, 30, 649, DateTimeKind.Local).AddTicks(5188), new DateTime(2025, 8, 4, 16, 46, 30, 649, DateTimeKind.Local).AddTicks(5189) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 16, 46, 30, 649, DateTimeKind.Local).AddTicks(5191), new DateTime(2025, 8, 4, 16, 46, 30, 649, DateTimeKind.Local).AddTicks(5192) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 16, 46, 30, 649, DateTimeKind.Local).AddTicks(5231), new DateTime(2025, 8, 4, 16, 46, 30, 649, DateTimeKind.Local).AddTicks(5232) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 16, 46, 30, 649, DateTimeKind.Local).AddTicks(5234), new DateTime(2025, 8, 4, 16, 46, 30, 649, DateTimeKind.Local).AddTicks(5234) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 16, 46, 30, 649, DateTimeKind.Local).AddTicks(5237), new DateTime(2025, 8, 4, 16, 46, 30, 649, DateTimeKind.Local).AddTicks(5237) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 16, 46, 30, 649, DateTimeKind.Local).AddTicks(5240), new DateTime(2025, 8, 4, 16, 46, 30, 649, DateTimeKind.Local).AddTicks(5241) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 16, 46, 30, 649, DateTimeKind.Local).AddTicks(5243), new DateTime(2025, 8, 4, 16, 46, 30, 649, DateTimeKind.Local).AddTicks(5244) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 16, 46, 30, 649, DateTimeKind.Local).AddTicks(5264), new DateTime(2025, 8, 4, 16, 46, 30, 649, DateTimeKind.Local).AddTicks(5265) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 16, 46, 30, 649, DateTimeKind.Local).AddTicks(5267), new DateTime(2025, 8, 4, 16, 46, 30, 649, DateTimeKind.Local).AddTicks(5268) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 16, 46, 30, 649, DateTimeKind.Local).AddTicks(5270), new DateTime(2025, 8, 4, 16, 46, 30, 649, DateTimeKind.Local).AddTicks(5270) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 16, 46, 30, 649, DateTimeKind.Local).AddTicks(5290), new DateTime(2025, 8, 4, 16, 46, 30, 649, DateTimeKind.Local).AddTicks(5290) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 16, 46, 30, 649, DateTimeKind.Local).AddTicks(5292), new DateTime(2025, 8, 4, 16, 46, 30, 649, DateTimeKind.Local).AddTicks(5293) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 16, 46, 30, 649, DateTimeKind.Local).AddTicks(5295), new DateTime(2025, 8, 4, 16, 46, 30, 649, DateTimeKind.Local).AddTicks(5295) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 16, 46, 30, 649, DateTimeKind.Local).AddTicks(5297), new DateTime(2025, 8, 4, 16, 46, 30, 649, DateTimeKind.Local).AddTicks(5298) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 16, 46, 30, 649, DateTimeKind.Local).AddTicks(5300), new DateTime(2025, 8, 4, 16, 46, 30, 649, DateTimeKind.Local).AddTicks(5300) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 16, 46, 30, 649, DateTimeKind.Local).AddTicks(5302), new DateTime(2025, 8, 4, 16, 46, 30, 649, DateTimeKind.Local).AddTicks(5303) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 16, 46, 30, 511, DateTimeKind.Local).AddTicks(6101), new DateTime(2025, 8, 4, 16, 46, 30, 511, DateTimeKind.Local).AddTicks(6102) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 16, 46, 30, 511, DateTimeKind.Local).AddTicks(6104), new DateTime(2025, 8, 4, 16, 46, 30, 511, DateTimeKind.Local).AddTicks(6105) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 16, 46, 30, 511, DateTimeKind.Local).AddTicks(6107), new DateTime(2025, 8, 4, 16, 46, 30, 511, DateTimeKind.Local).AddTicks(6107) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 16, 46, 30, 511, DateTimeKind.Local).AddTicks(6109), new DateTime(2025, 8, 4, 16, 46, 30, 511, DateTimeKind.Local).AddTicks(6109) });

            migrationBuilder.UpdateData(
                table: "UserRoleMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 16, 46, 30, 646, DateTimeKind.Local).AddTicks(2584), new DateTime(2025, 8, 4, 16, 46, 30, 646, DateTimeKind.Local).AddTicks(2585) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 8, 4, 16, 46, 30, 646, DateTimeKind.Local).AddTicks(2098), new DateTime(2025, 8, 4, 16, 46, 30, 646, DateTimeKind.Local).AddTicks(2116), "$2a$11$tq/fRLEztOwEaE8huvxQCuxoGlYdNa0fG4OkVh7AQvrafoWKtUt0u" });

            migrationBuilder.CreateIndex(
                name: "IX_InterviewRounds_StatusCodeId",
                table: "InterviewRounds",
                column: "StatusCodeId");

            migrationBuilder.AddForeignKey(
                name: "FK_InterviewRounds_MasterCodes_StatusCodeId",
                table: "InterviewRounds",
                column: "StatusCodeId",
                principalTable: "MasterCodes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InterviewRounds_MasterCodes_StatusCodeId",
                table: "InterviewRounds");

            migrationBuilder.DropIndex(
                name: "IX_InterviewRounds_StatusCodeId",
                table: "InterviewRounds");

            migrationBuilder.AddColumn<int>(
                name: "StatusId",
                table: "InterviewRounds",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9678), new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9680) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9683), new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9684) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9686), new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9687) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9731), new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9731) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9734), new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9735) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9737), new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9738) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9740), new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9741) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9743), new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9743) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9770), new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9770) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9773), new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9773) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9776), new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9777) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9806), new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9807) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9809), new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9810) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9812), new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9812) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9815), new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9815) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9817), new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9818) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9820), new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9821) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 15, 46, 39, 154, DateTimeKind.Local).AddTicks(4901), new DateTime(2025, 8, 4, 15, 46, 39, 154, DateTimeKind.Local).AddTicks(4902) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 15, 46, 39, 154, DateTimeKind.Local).AddTicks(4904), new DateTime(2025, 8, 4, 15, 46, 39, 154, DateTimeKind.Local).AddTicks(4905) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 15, 46, 39, 154, DateTimeKind.Local).AddTicks(4907), new DateTime(2025, 8, 4, 15, 46, 39, 154, DateTimeKind.Local).AddTicks(4908) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 15, 46, 39, 154, DateTimeKind.Local).AddTicks(4910), new DateTime(2025, 8, 4, 15, 46, 39, 154, DateTimeKind.Local).AddTicks(4910) });

            migrationBuilder.UpdateData(
                table: "UserRoleMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 15, 46, 39, 385, DateTimeKind.Local).AddTicks(6878), new DateTime(2025, 8, 4, 15, 46, 39, 385, DateTimeKind.Local).AddTicks(6879) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 8, 4, 15, 46, 39, 385, DateTimeKind.Local).AddTicks(6288), new DateTime(2025, 8, 4, 15, 46, 39, 385, DateTimeKind.Local).AddTicks(6313), "$2a$11$X20AM3PcZH4EMTrQZZXxm.iZxO.vJhcQcCdD1ggNu8JrhDDkvpXlq" });

            migrationBuilder.CreateIndex(
                name: "IX_InterviewRounds_StatusId",
                table: "InterviewRounds",
                column: "StatusId");

            migrationBuilder.AddForeignKey(
                name: "FK_InterviewRounds_MasterCodes_StatusId",
                table: "InterviewRounds",
                column: "StatusId",
                principalTable: "MasterCodes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
