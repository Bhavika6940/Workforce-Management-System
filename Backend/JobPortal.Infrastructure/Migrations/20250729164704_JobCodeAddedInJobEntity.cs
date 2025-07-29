using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobPortal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class JobCodeAddedInJobEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "JobCode",
                table: "Jobs",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 29, 22, 17, 3, 465, DateTimeKind.Local).AddTicks(9767), new DateTime(2025, 7, 29, 22, 17, 3, 465, DateTimeKind.Local).AddTicks(9769) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 29, 22, 17, 3, 465, DateTimeKind.Local).AddTicks(9775), new DateTime(2025, 7, 29, 22, 17, 3, 465, DateTimeKind.Local).AddTicks(9777) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 29, 22, 17, 3, 465, DateTimeKind.Local).AddTicks(9782), new DateTime(2025, 7, 29, 22, 17, 3, 465, DateTimeKind.Local).AddTicks(9783) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 29, 22, 17, 3, 465, DateTimeKind.Local).AddTicks(9841), new DateTime(2025, 7, 29, 22, 17, 3, 465, DateTimeKind.Local).AddTicks(9843) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 29, 22, 17, 3, 465, DateTimeKind.Local).AddTicks(9847), new DateTime(2025, 7, 29, 22, 17, 3, 465, DateTimeKind.Local).AddTicks(9848) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 29, 22, 17, 3, 465, DateTimeKind.Local).AddTicks(9852), new DateTime(2025, 7, 29, 22, 17, 3, 465, DateTimeKind.Local).AddTicks(9863) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 29, 22, 17, 3, 465, DateTimeKind.Local).AddTicks(9871), new DateTime(2025, 7, 29, 22, 17, 3, 465, DateTimeKind.Local).AddTicks(9873) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 29, 22, 17, 3, 465, DateTimeKind.Local).AddTicks(9877), new DateTime(2025, 7, 29, 22, 17, 3, 465, DateTimeKind.Local).AddTicks(9878) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 29, 22, 17, 3, 143, DateTimeKind.Local).AddTicks(8546), new DateTime(2025, 7, 29, 22, 17, 3, 143, DateTimeKind.Local).AddTicks(8548) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 29, 22, 17, 3, 143, DateTimeKind.Local).AddTicks(8555), new DateTime(2025, 7, 29, 22, 17, 3, 143, DateTimeKind.Local).AddTicks(8557) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 29, 22, 17, 3, 143, DateTimeKind.Local).AddTicks(8563), new DateTime(2025, 7, 29, 22, 17, 3, 143, DateTimeKind.Local).AddTicks(8564) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 29, 22, 17, 3, 143, DateTimeKind.Local).AddTicks(8569), new DateTime(2025, 7, 29, 22, 17, 3, 143, DateTimeKind.Local).AddTicks(8571) });

            migrationBuilder.UpdateData(
                table: "UserRoleMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 29, 22, 17, 3, 462, DateTimeKind.Local).AddTicks(976), new DateTime(2025, 7, 29, 22, 17, 3, 462, DateTimeKind.Local).AddTicks(978) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 7, 29, 22, 17, 3, 462, DateTimeKind.Local).AddTicks(7), new DateTime(2025, 7, 29, 22, 17, 3, 462, DateTimeKind.Local).AddTicks(18), "$2a$11$QPXjz/ZpIGiDKP.YPO/ONu19hcEZEUFQQaNIr9Jsxtp2Spi2HcYJC" });

            migrationBuilder.CreateIndex(
                name: "IX_Jobs_JobCode",
                table: "Jobs",
                column: "JobCode",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Jobs_JobCode",
                table: "Jobs");

            migrationBuilder.DropColumn(
                name: "JobCode",
                table: "Jobs");

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 29, 17, 48, 0, 587, DateTimeKind.Local).AddTicks(6514), new DateTime(2025, 7, 29, 17, 48, 0, 587, DateTimeKind.Local).AddTicks(6517) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 29, 17, 48, 0, 587, DateTimeKind.Local).AddTicks(6526), new DateTime(2025, 7, 29, 17, 48, 0, 587, DateTimeKind.Local).AddTicks(6529) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 29, 17, 48, 0, 587, DateTimeKind.Local).AddTicks(6537), new DateTime(2025, 7, 29, 17, 48, 0, 587, DateTimeKind.Local).AddTicks(6539) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 29, 17, 48, 0, 587, DateTimeKind.Local).AddTicks(6636), new DateTime(2025, 7, 29, 17, 48, 0, 587, DateTimeKind.Local).AddTicks(6639) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 29, 17, 48, 0, 587, DateTimeKind.Local).AddTicks(6647), new DateTime(2025, 7, 29, 17, 48, 0, 587, DateTimeKind.Local).AddTicks(6649) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 29, 17, 48, 0, 587, DateTimeKind.Local).AddTicks(6656), new DateTime(2025, 7, 29, 17, 48, 0, 587, DateTimeKind.Local).AddTicks(6669) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 29, 17, 48, 0, 587, DateTimeKind.Local).AddTicks(6685), new DateTime(2025, 7, 29, 17, 48, 0, 587, DateTimeKind.Local).AddTicks(6687) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 29, 17, 48, 0, 587, DateTimeKind.Local).AddTicks(6695), new DateTime(2025, 7, 29, 17, 48, 0, 587, DateTimeKind.Local).AddTicks(6697) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 29, 17, 48, 0, 228, DateTimeKind.Local).AddTicks(4901), new DateTime(2025, 7, 29, 17, 48, 0, 228, DateTimeKind.Local).AddTicks(4903) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 29, 17, 48, 0, 228, DateTimeKind.Local).AddTicks(4908), new DateTime(2025, 7, 29, 17, 48, 0, 228, DateTimeKind.Local).AddTicks(4910) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 29, 17, 48, 0, 228, DateTimeKind.Local).AddTicks(4914), new DateTime(2025, 7, 29, 17, 48, 0, 228, DateTimeKind.Local).AddTicks(4915) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 29, 17, 48, 0, 228, DateTimeKind.Local).AddTicks(4918), new DateTime(2025, 7, 29, 17, 48, 0, 228, DateTimeKind.Local).AddTicks(4919) });

            migrationBuilder.UpdateData(
                table: "UserRoleMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 29, 17, 48, 0, 581, DateTimeKind.Local).AddTicks(3118), new DateTime(2025, 7, 29, 17, 48, 0, 581, DateTimeKind.Local).AddTicks(3123) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 7, 29, 17, 48, 0, 581, DateTimeKind.Local).AddTicks(1471), new DateTime(2025, 7, 29, 17, 48, 0, 581, DateTimeKind.Local).AddTicks(1480), "$2a$11$5KDboCmr/qywLG0rf4hYkeFZq1HHWrAHULfVe.zTRXCpR7vaYkwsy" });
        }
    }
}
