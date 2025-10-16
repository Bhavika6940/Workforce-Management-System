using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobPortal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class DOBChangeDateTimeToDateOnly : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateOnly>(
                name: "DOB",
                table: "Applicants",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9324), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9325) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9332), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9332) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9334), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9334) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9336), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9337) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9338), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9339) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9341), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9342) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9343), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9344) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9346), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9346) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9348), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9348) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9351), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9351) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9353), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9353) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9355), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9356) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9357), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9358) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9360), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9360) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9362), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9362) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9364), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9365) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9366), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9367) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 118,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9382), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9382) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 119,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9384), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9385) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 120,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9386), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9387) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 121,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9389), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9389) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 122,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9391), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9391) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 123,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9393), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9394) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 124,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9395), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9396) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 125,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9398), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9398) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 126,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9400), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9400) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 127,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9402), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9403) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 128,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9405), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9405) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 129,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9407), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9407) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 130,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9409), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9410) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 131,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9411), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9412) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 132,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9414), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9414) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 133,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9416), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9416) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 134,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9419), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9419) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 135,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9421), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9422) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 136,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9424), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9424) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 137,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9426), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9426) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 138,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9428), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9429) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 139,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9430), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9431) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 140,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9433), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9433) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 141,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9435), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9435) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 142,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9437), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9438) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 143,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9439), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9440) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 144,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9442), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9443) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 145,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9444), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9445) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 146,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9447), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9447) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 147,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9449), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9449) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 148,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9451), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9452) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 149,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9453), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9454) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 150,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9456), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9456) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 151,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9458), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9459) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 152,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9460), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9461) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 153,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9463), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9463) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 154,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9465), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9465) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 155,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9467), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9468) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 156,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9470), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9470) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 157,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9472), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9472) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 158,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9474), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9474) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 159,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9476), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9477) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 160,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9479), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9479) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 161,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9481), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9481) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 162,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9483), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9484) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 167,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9485), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9486) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 173,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9488), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9488) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 175,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9563), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9564) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 176,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9566), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9567) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 177,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9568), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9569) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 178,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9571), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9571) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 179,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9573), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9573) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 180,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9576), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9576) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 181,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9578), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9578) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 182,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9580), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9581) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 183,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9582), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9583) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 184,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9585), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9585) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 185,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9587), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9588) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 186,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9590), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9590) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 187,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9592), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9592) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 188,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9594), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9595) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 189,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9596), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9597) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 190,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9599), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9599) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 191,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9601), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9601) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 192,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9604), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9604) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 193,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9606), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9606) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 194,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9608), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9609) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 195,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9610), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9611) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 196,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9613), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9613) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 197,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9615), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9615) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 198,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9617), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9618) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 199,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9620), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9620) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 200,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9622), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9622) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 201,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9624), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9625) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 202,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9626), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9627) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 203,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9663), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9663) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 204,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9666), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9666) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 205,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9701), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9701) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 206,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9703), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9704) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 207,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9706), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9706) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 208,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9708), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9708) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 209,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9710), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9711) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 210,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9713), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9714) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 211,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9715), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9716) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 212,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9718), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9718) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 213,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9720), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9720) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 214,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9723), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9723) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 215,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9725), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9725) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 216,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9727), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9728) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 217,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9730), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9730) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 218,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9732), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9733) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 219,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9734), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9735) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 220,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9737), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9737) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 221,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9739), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9740) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 222,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9742), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9742) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 223,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9744), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9744) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9798), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9799) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9807), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9807) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9810), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9810) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9817), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9818) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9820), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9820) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9822), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9823) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9825), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9825) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9827), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9828) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9830), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9830) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9116), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9116) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9124), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9125) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9127), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9127) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9129), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9129) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9131), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9132) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9134), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9134) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9136), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9136) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9138), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9139) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9140), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9141) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9143), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9143) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9145), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9146) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9147), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9148) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9149), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9150) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9152), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9152) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9160), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9160) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9162), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9162) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9164), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9165) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9167), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9167) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9169), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9169) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9171), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9172) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9173), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9174) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9176), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9176) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9178), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9178) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9180), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9180) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9182), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9183) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9184), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9185) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9187), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9187) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9189), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9189) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9191), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9191) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9193), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9194) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9195), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9196) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9198), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9198) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9200), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9200) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9202), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9203) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9205), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9205) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9207), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9207) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9209), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9209) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9211), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9212) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9213), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9214) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9215), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9216) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9218), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9218) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9220), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9220) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9222), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9222) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9224), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9225) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9226), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9227) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9234), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9235) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9956), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9957) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9964), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9965) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9966), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9967) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9968), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9969) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9971), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9971) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9973), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9973) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9975), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9975) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9977), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9977) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9979), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9979) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9981), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9982) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9983), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9984) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9985), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9986) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9988), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9988) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9990), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9990) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9992), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9992) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9994), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9994) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9996), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9996) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9998), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(9999) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 159, DateTimeKind.Local), new DateTime(2025, 10, 13, 12, 32, 29, 159, DateTimeKind.Local).AddTicks(1) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 159, DateTimeKind.Local).AddTicks(2), new DateTime(2025, 10, 13, 12, 32, 29, 159, DateTimeKind.Local).AddTicks(3) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 159, DateTimeKind.Local).AddTicks(4), new DateTime(2025, 10, 13, 12, 32, 29, 159, DateTimeKind.Local).AddTicks(5) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 159, DateTimeKind.Local).AddTicks(6), new DateTime(2025, 10, 13, 12, 32, 29, 159, DateTimeKind.Local).AddTicks(7) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 159, DateTimeKind.Local).AddTicks(8), new DateTime(2025, 10, 13, 12, 32, 29, 159, DateTimeKind.Local).AddTicks(9) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 159, DateTimeKind.Local).AddTicks(10), new DateTime(2025, 10, 13, 12, 32, 29, 159, DateTimeKind.Local).AddTicks(11) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 159, DateTimeKind.Local).AddTicks(13), new DateTime(2025, 10, 13, 12, 32, 29, 159, DateTimeKind.Local).AddTicks(13) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8731), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8731) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8741), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8753) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8758), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8759) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8761), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8761) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8763), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8763) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8772), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8772) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8774), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8774) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8801), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8802) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8804), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8804) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8806), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8806) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8808), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8808) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8810), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8810) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8812), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8812) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8814), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8815) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8816), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8816) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8818), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8819) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8820), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8821) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8823), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8823) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8825), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8825) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8827), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8827) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8833), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8833) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8835), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8835) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8837), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8837) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8839), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8839) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8841), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8841) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8843), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8843) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8845), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8845) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8847), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8847) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8849), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8849) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8851), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8851) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8853), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8853) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8855), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8855) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8857), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8857) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8859), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8860) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8861), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8862) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8863), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8864) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8865), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8866) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8867), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8868) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8869), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8870) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8871), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8872) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8873), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8874) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8875), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8876) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8877), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8878) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8879), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8880) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8881), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8882) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8883), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8884) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8885), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8886) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8887), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8888) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8889), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8890) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8892), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8892) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8894), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8894) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8895), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8896) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8897), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8898) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8899), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8900) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8901), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8902) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8903), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8904) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8905), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8906) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8907), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8908) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8909), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8910) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8911), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8912) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8913), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8914) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8915), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8916) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8917), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8918) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8919), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8920) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8921), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8922) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8924), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8924) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8926), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8926) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8928), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8928) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 69,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8930), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8930) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 70,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8932), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8932) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 71,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8934), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8934) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 72,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8936), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8936) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 73,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8938), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8938) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 74,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8940), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8940) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 75,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8942), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8942) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 76,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8944), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8944) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 77,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8946), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8946) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 78,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8948), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8948) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 79,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8950), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8950) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 80,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8952), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8952) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 81,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8954), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8954) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 82,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8956), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8956) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 83,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8958), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8958) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 84,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8960), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8961) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 85,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8962), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8963) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 86,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8964), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8965) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 87,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8966), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8967) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 88,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8968), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8969) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 89,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8970), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8971) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 90,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8972), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8973) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 91,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8974), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8975) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 92,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8976), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8977) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 93,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8978), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8979) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8584), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8585) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8598), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8598) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8600), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8601) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8602), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8603) });

            migrationBuilder.UpdateData(
                table: "UserRoleMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8506), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(8506) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(7636), new DateTime(2025, 10, 13, 12, 32, 29, 158, DateTimeKind.Local).AddTicks(7643), "$2a$11$PHkrMoXi/dEr/vkPZ9ZcsuYRhJumHVgndSYKnjI09qcTji.aFi5Vy" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "DOB",
                table: "Applicants",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date");

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2028), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2029) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2033), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2034) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2036), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2036) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2038), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2039) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2040), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2041) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2043), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2043) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2045), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2046) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2048), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2048) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2050), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2050) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2052), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2053) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2055), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2055) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2057), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2057) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2059), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2060) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2062), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2062) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2064), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2064) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2066), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2067) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2068), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2069) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 118,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2071), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2071) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 119,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2073), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2074) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 120,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2076), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2076) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 121,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2078), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2078) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 122,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2080), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2080) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 123,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2082), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2083) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 124,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2085), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2085) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 125,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2087), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2087) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 126,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2089), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2090) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 127,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2091), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2092) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 128,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2094), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2094) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 129,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2096), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2096) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 130,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2098), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2099) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 131,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2100), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2101) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 132,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2103), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2103) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 133,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2105), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2105) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 134,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2108), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2108) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 135,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2110), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2110) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 136,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2112), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2113) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 137,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2114), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2115) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 138,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2117), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2117) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 139,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2119), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2119) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 140,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2121), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2122) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 141,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2123), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2124) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 142,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2126), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2126) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 143,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2133), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2134) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 144,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2135), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2136) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 145,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2138), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2138) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 146,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2140), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2140) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 147,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2142), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2143) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 148,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2144), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2145) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 149,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2147), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2147) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 150,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2149), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2149) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 151,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2151), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2152) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 152,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2154), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2154) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 153,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2156), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2156) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 154,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2158), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2159) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 155,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2160), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2161) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 156,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2163), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2163) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 157,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2165), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2165) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 158,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2167), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2168) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 159,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2169), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2170) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 160,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2172), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2172) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 161,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2174), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2174) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 162,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2176), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2177) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 167,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2178), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2179) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 173,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2181), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2181) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 175,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2247), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2247) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 176,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2250), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2250) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 177,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2252), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2252) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 178,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2254), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2254) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 179,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2256), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2257) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 180,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2259), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2259) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 181,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2262), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2262) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 182,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2264), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2265) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 183,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2267), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2267) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 184,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2269), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2270) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 185,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2271), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2272) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 186,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2274), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2274) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 187,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2276), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2277) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 188,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2278), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2279) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 189,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2281), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2281) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 190,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2283), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2283) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 191,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2285), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2286) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 192,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2288), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2288) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 193,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2290), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2291) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 194,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2292), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2293) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 195,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2295), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2295) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 196,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2297), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2297) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 197,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2299), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2300) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 198,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2301), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2302) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 199,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2304), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2304) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 200,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2306), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2306) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 201,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2308), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2309) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 202,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2310), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2311) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 203,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2342), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2342) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 204,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2344), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2345) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 205,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2372), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2373) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 206,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2375), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2375) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 207,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2377), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2378) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 208,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2380), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2380) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 209,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2382), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2382) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 210,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2389), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2390) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 211,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2392), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2392) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 212,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2394), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2394) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 213,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2396), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2397) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 214,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2399), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2399) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 215,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2401), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2402) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 216,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2403), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2404) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 217,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2406), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2406) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 218,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2408), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2408) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 219,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2410), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2411) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 220,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2412), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2413) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 221,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2415), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2415) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 222,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2417), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2418) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 223,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2420), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2420) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2468), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2469) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2473), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2474) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2476), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2476) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2478), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2479) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2480), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2481) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2483), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2484) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2486), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2486) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2488), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2488) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2490), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2491) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1835), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1836) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1840), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1841) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1842), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1843) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1845), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1845) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1847), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1847) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1850), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1850) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1852), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1852) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1854), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1855) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1856), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1857) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1859), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1859) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1861), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1862) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1863), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1864) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1866), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1866) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1868), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1868) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1870), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1871) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1872), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1873) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1875), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1875) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1877), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1878) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1879), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1880) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1882), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1882) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1884), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1884) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1886), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1887) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1888), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1889) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1890), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1891) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1893), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1893) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1895), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1896) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1897), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1898) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1900), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1900) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1902), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1902) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1910), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1910) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1912), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1912) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1914), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1915) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1916), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1917) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1919), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1919) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1921), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1922) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1923), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1924) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1925), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1926) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1928), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1928) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1930), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1930) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1932), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1933) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1934), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1935) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1937), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1937) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1939), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1939) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1941), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1942) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1943), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1944) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1946), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1946) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2578), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2579) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2582), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2583) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2584), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2585) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2586), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2587) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2588), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2589) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2591), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2591) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2593), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2593) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2595), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2595) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2597), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2597) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2601), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2601) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2603), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2603) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2605), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2605) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2607), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2607) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2609), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2609) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2611), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2611) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2613), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2613) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2615), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2615) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2617), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2618) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2619), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2620) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2621), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2622) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2623), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2624) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2625), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2626) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2627), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2627) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2629), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2629) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2631), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(2631) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1522), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1523) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1526), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1533) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1541), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1541) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1543), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1543) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1545), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1545) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1550), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1551) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1552), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1553) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1554), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1555) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1556), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1557) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1559), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1559) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1561), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1561) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1563), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1563) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1565), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1565) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1567), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1567) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1569), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1569) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1571), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1571) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1573), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1573) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1575), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1576) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1577), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1578) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1579), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1580) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1581), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1582) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1583), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1584) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1585), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1586) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1587), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1587) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1589), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1589) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1591), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1591) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1593), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1593) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1595), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1596) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1597), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1597) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1599), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1599) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1601), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1601) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1603), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1603) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1605), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1605) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1607), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1608) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1609), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1610) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1611), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1612) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1613), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1614) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1615), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1616) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1617), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1618) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1619), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1620) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1621), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1622) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1623), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1624) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1625), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1626) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1627), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1628) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1629), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1630) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1631), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1632) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1633), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1634) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1635), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1636) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1637), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1638) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1639), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1640) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1641), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1642) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1643), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1644) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1645), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1646) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1647), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1648) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1649), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1649) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1651), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1651) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1653), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1653) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1655), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1655) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1657), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1657) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1659), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1659) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1661), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1661) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1663), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1663) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1665), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1665) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1667), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1667) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1669), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1669) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1679), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1679) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1681), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1681) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1683), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1683) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 69,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1685), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1685) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 70,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1687), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1687) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 71,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1689), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1689) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 72,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1691), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1691) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 73,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1693), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1693) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 74,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1695), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1695) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 75,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1697), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1697) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 76,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1699), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1699) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 77,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1701), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1701) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 78,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1703), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1703) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 79,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1705), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1705) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 80,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1707), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1707) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 81,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1709), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1709) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 82,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1711), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1711) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 83,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1713), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1713) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 84,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1715), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1715) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 85,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1717), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1717) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 86,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1719), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1719) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 87,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1721), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1721) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 88,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1722), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1723) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 89,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1724), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1725) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 90,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1726), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1727) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 91,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1728), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1729) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 92,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1730), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1731) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 93,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1732), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1733) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1404), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1405) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1410), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1410) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1412), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1413) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1415), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1415) });

            migrationBuilder.UpdateData(
                table: "UserRoleMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1342), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(1344) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(635), new DateTime(2025, 10, 13, 11, 55, 42, 171, DateTimeKind.Local).AddTicks(640), "$2a$11$rPiALvLFNnGbMdkoubuggeikOjMlx1.Fgwsr3MT01DoY16KvsslS2" });
        }
    }
}
