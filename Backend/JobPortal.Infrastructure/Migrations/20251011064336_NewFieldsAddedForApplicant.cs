using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace JobPortal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class NewFieldsAddedForApplicant : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AddressLine1",
                table: "Applicants",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "AddressLine2",
                table: "Applicants",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CityId",
                table: "Applicants",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CountryId",
                table: "Applicants",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "DOB",
                table: "Applicants",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "IdentificationId",
                table: "Applicants",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IdentificationNumber",
                table: "Applicants",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OtherCity",
                table: "Applicants",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OtherCountry",
                table: "Applicants",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OtherState",
                table: "Applicants",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Pan",
                table: "Applicants",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PinCode",
                table: "Applicants",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "StateId",
                table: "Applicants",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3614), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3615) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3618), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3619) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3621), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3621) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3623), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3624) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3625), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3626) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3628), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3628) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3630), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3631) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3633), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3633) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3635), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3635) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3638), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3638) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3640), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3640) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3642), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3643) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3644), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3645) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3647), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3647) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3649), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3649) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3651), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3652) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3654), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3654) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 118,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3656), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3657) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 119,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3659), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3659) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 120,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3661), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3661) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 121,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3663), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3664) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 122,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3665), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3666) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 123,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3673), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3673) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 124,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3675), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3676) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 125,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3678), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3678) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 126,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3680), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3680) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 127,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3682), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3682) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 128,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3684), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3685) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 129,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3687), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3687) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 130,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3689), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3689) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 131,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3691), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3692) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 132,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3693), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3694) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 133,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3696), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3696) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 134,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3699), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3699) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 135,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3701), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3701) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 136,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3703), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3704) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 137,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3705), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3706) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 138,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3708), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3708) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 139,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3710), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3710) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 140,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3712), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3713) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 141,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3714), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3715) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 142,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3717), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3717) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 143,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3719), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3720) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 144,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3721), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3722) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 145,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3724), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3724) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 146,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3726), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3726) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 147,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3728), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3729) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 148,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3730), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3731) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 149,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3733), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3733) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 150,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3735), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3735) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 151,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3737), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3738) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 152,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3740), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3740) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 153,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3742), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3742) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 154,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3744), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3745) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 155,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3746), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3747) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 156,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3749), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3749) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 157,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3751), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3751) });

            migrationBuilder.InsertData(
                table: "MasterCodes",
                columns: new[] { "Id", "CodeName", "CodeType", "CreatedBy", "CreatedOn", "DisplayName", "IsActive", "IsDeleted", "ModifiedBy", "ModifiedOn", "SortOrder" },
                values: new object[,]
                {
                    { 158, "Aadhaar", "IdentificationType", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3753), "Aadhaar Card", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3754), 10 },
                    { 159, "UAN", "IdentificationType", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3755), "UAN", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3756), 20 },
                    { 160, "Passport", "IdentificationType", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3758), "Passport", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3758), 30 },
                    { 161, "DrivingLicense", "IdentificationType", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3760), "Driving License", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3760), 40 },
                    { 162, "VoterID", "IdentificationType", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3762), "Voter ID", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3763), 50 },
                    { 167, "GovtID", "IdentificationType", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3764), "Government Issued ID", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3765), 60 },
                    { 173, "Other", "IdentificationType", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3767), "Other", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3767), 70 },
                    { 175, "AR", "State", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3829), "Arunachal Pradesh", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3829), 2 },
                    { 176, "AS", "State", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3831), "Assam", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3832), 3 },
                    { 177, "BR", "State", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3834), "Bihar", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3834), 4 },
                    { 178, "CG", "State", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3836), "Chhattisgarh", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3836), 5 },
                    { 179, "GA", "State", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3838), "Goa", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3838), 6 },
                    { 180, "GJ", "State", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3841), "Gujarat", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3841), 7 },
                    { 181, "HR", "State", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3843), "Haryana", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3843), 8 },
                    { 182, "HP", "State", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3845), "Himachal Pradesh", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3846), 9 },
                    { 183, "JH", "State", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3847), "Jharkhand", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3848), 10 },
                    { 184, "KA", "State", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3850), "Karnataka", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3850), 11 },
                    { 185, "KL", "State", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3852), "Kerala", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3853), 12 },
                    { 186, "MP", "State", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3855), "Madhya Pradesh", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3855), 13 },
                    { 187, "MH", "State", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3857), "Maharashtra", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3857), 14 },
                    { 188, "MN", "State", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3859), "Manipur", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3860), 15 },
                    { 189, "ML", "State", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3861), "Meghalaya", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3862), 16 },
                    { 190, "MZ", "State", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3864), "Mizoram", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3864), 17 },
                    { 191, "NL", "State", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3866), "Nagaland", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3866), 18 },
                    { 192, "OD", "State", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3869), "Odisha", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3869), 19 },
                    { 193, "PB", "State", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3871), "Punjab", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3871), 20 },
                    { 194, "RJ", "State", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3873), "Rajasthan", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3874), 21 },
                    { 195, "SK", "State", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3875), "Sikkim", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3876), 22 },
                    { 196, "TN", "State", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3878), "Tamil Nadu", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3878), 23 },
                    { 197, "TS", "State", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3880), "Telangana", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3881), 24 },
                    { 198, "TR", "State", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3882), "Tripura", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3883), 25 },
                    { 199, "UK", "State", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3885), "Uttarakhand", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3885), 26 },
                    { 200, "UP", "State", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3887), "Uttar Pradesh", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3887), 27 },
                    { 201, "WB", "State", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3889), "West Bengal", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3890), 28 },
                    { 202, "OTHER", "State", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3891), "OTHER", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3892), 28 },
                    { 203, "IN", "Country", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3927), "India", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3927), 10 },
                    { 204, "OTHER", "Country", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3929), "Other", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3930), 20 },
                    { 205, "Ahmedabad", "City", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3960), "Ahmedabad", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3960), 1 },
                    { 206, "Bengaluru", "City", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3962), "Bengaluru", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3963), 2 },
                    { 207, "Bhopal", "City", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3965), "Bhopal", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3965), 3 },
                    { 208, "Chandigarh", "City", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3967), "Chandigarh", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3967), 4 },
                    { 209, "Chennai", "City", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3969), "Chennai", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3970), 5 },
                    { 210, "Coimbatore", "City", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3972), "Coimbatore", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3972), 6 },
                    { 211, "Delhi", "City", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3974), "Delhi", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3975), 7 },
                    { 212, "Hyderabad", "City", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3976), "Hyderabad", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3977), 8 },
                    { 213, "Indore", "City", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3979), "Indore", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3979), 9 },
                    { 214, "Jaipur", "City", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3981), "Jaipur", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3982), 10 },
                    { 215, "Kanpur", "City", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3984), "Kanpur", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3984), 11 },
                    { 216, "Kolkata", "City", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3986), "Kolkata", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3986), 12 },
                    { 217, "Lucknow", "City", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3988), "Lucknow", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3989), 13 },
                    { 218, "Mumbai", "City", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3990), "Mumbai", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3991), 14 },
                    { 219, "Nagpur", "City", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3993), "Nagpur", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3993), 15 },
                    { 220, "Pune", "City", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3995), "Pune", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3995), 16 },
                    { 221, "Surat", "City", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3997), "Surat", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3998), 17 },
                    { 222, "Visakhapatnam", "City", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4000), "Visakhapatnam", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4000), 18 },
                    { 223, "Other", "City", 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4002), "Other", true, false, 1, new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4003), 19 }
                });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4058), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4059) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4064), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4064) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4066), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4067) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4069), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4069) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4071), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4071) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4073), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4074) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4076), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4076) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4078), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4079) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4081), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4081) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3414), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3414) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3418), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3418) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3420), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3420) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3422), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3422) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3424), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3425) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3427), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3427) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3429), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3429) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3431), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3432) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3433), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3434) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3436), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3436) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3445), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3446) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3447), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3448) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3450), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3450) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3452), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3452) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3458), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3458) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3460), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3461) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3462), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3463) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3465), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3465) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3467), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3467) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3469), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3470) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3471), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3472) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3474), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3474) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3476), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3476) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3479), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3479) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3481), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3481) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3483), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3483) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3485), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3485) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3487), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3488) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3489), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3490) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3491), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3492) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3494), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3494) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3496), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3496) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3498), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3498) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3500), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3501) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3503), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3503) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3505), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3505) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3507), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3507) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3509), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3510) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3511), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3512) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3514), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3514) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3516), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3516) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3518), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3518) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3520), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3520) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3522), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3523) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3524), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3525) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3526), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3527) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4175), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4176) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4180), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4181) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4182), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4183) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4184), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4185) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4186), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4187) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4188), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4189) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4190), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4191) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4192), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4193) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4194), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4195) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4197), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4197) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4199), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4199) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4200), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4201) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4202), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4203) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4205), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4205) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4207), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4207) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4209), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4209) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4211), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4211) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4213), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4213) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4215), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4215) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4217), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4217) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4219), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4219) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4221), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4221) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4223), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4223) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4225), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4225) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4227), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(4227) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(2965), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(2966) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(2969), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(2977) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(2985), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(2986) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(2987), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(2988) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(2989), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(2990) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(2998), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(2998) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3000), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3001) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3002), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3003) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3004), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3005) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3007), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3007) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3009), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3009) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3011), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3011) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3013), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3013) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3015), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3015) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3017), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3017) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3019), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3019) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3021), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3021) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3023), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3024) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3025), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3026) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3027), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3028) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3029), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3030) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3031), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3032) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3033), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3034) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3035), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3036) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3037), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3038) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3039), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3040) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3041), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3042) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3043), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3044) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3045), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3046) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3047), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3048) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3049), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3050) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3051), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3052) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3053), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3054) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3056), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3057) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3058), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3059) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3060), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3061) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3062), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3063) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3064), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3065) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3066), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3067) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3068), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3069) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3070), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3071) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3072), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3073) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3074), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3075) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3076), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3077) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3078), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3079) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3080), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3081) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3121), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3122) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3124), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3124) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3126), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3126) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3128), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3128) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3130), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3130) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3132), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3132) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3134), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3134) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3136), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3136) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3138), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3138) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3140), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3140) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3142), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3142) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3144), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3144) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3146), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3146) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3148), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3148) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3150), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3150) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3152), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3152) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3154), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3154) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3156), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3156) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3158), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3158) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3160), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3161) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3162), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3163) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3164), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3165) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 69,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3166), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3167) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 70,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3168), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3169) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 71,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3170), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3171) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 72,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3172), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3173) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 73,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3174), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3175) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 74,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3176), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3177) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 75,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3178), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3179) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 76,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3180), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3181) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 77,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3182), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3183) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 78,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3184), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3185) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 79,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3186), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3187) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 80,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3188), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3189) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 81,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3190), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3191) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 82,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3192), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3193) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 83,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3194), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3195) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 84,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3196), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3197) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 85,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3198), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3199) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 86,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3200), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3201) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 87,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3202), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3203) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 88,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3204), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3205) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 89,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3206), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3207) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 90,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3208), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3209) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 91,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3210), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3211) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 92,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3212), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3213) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 93,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3214), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(3215) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(2820), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(2821) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(2825), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(2825) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(2827), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(2827) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(2829), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(2830) });

            migrationBuilder.UpdateData(
                table: "UserRoleMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(2729), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(2730) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(1929), new DateTime(2025, 10, 11, 12, 13, 35, 880, DateTimeKind.Local).AddTicks(1935), "$2a$11$C5z4nd3is0jnbovW2WBHpOYT4BiGJA9X2SdnTSzli2OyZUKZJjQNm" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 158);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 159);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 160);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 161);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 162);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 167);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 173);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 175);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 176);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 177);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 178);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 179);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 180);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 181);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 182);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 183);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 184);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 185);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 186);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 187);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 188);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 189);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 190);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 191);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 192);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 193);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 194);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 195);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 196);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 197);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 198);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 199);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 200);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 201);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 202);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 203);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 204);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 205);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 206);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 207);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 208);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 209);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 210);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 211);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 212);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 213);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 214);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 215);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 216);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 217);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 218);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 219);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 220);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 221);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 222);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 223);

            migrationBuilder.DropColumn(
                name: "AddressLine1",
                table: "Applicants");

            migrationBuilder.DropColumn(
                name: "AddressLine2",
                table: "Applicants");

            migrationBuilder.DropColumn(
                name: "CityId",
                table: "Applicants");

            migrationBuilder.DropColumn(
                name: "CountryId",
                table: "Applicants");

            migrationBuilder.DropColumn(
                name: "DOB",
                table: "Applicants");

            migrationBuilder.DropColumn(
                name: "IdentificationId",
                table: "Applicants");

            migrationBuilder.DropColumn(
                name: "IdentificationNumber",
                table: "Applicants");

            migrationBuilder.DropColumn(
                name: "OtherCity",
                table: "Applicants");

            migrationBuilder.DropColumn(
                name: "OtherCountry",
                table: "Applicants");

            migrationBuilder.DropColumn(
                name: "OtherState",
                table: "Applicants");

            migrationBuilder.DropColumn(
                name: "Pan",
                table: "Applicants");

            migrationBuilder.DropColumn(
                name: "PinCode",
                table: "Applicants");

            migrationBuilder.DropColumn(
                name: "StateId",
                table: "Applicants");

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5498), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5498) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5505), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5506) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5508), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5508) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5510), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5510) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5512), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5512) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5515), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5515) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5517), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5517) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5519), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5519) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5521), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5522) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5534), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5535) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5536), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5537) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5539), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5539) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5541), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5541) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5543), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5543) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5545), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5546) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5547), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5548) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5549), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5550) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 118,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5552), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5552) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 119,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5554), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5555) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 120,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5556), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5557) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 121,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5559), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5559) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 122,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5561), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5561) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 123,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5563), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5563) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 124,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5565), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5566) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 125,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5567), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5568) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 126,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5569), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5570) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 127,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5572), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5572) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 128,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5574), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5574) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 129,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5576), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5576) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 130,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5578), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5579) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 131,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5580), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5581) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 132,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5582), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5583) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 133,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5585), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5585) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 134,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5587), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5588) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 135,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5589), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5590) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 136,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5592), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5592) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 137,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5594), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5594) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 138,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5596), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5596) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 139,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5598), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5598) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 140,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5600), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5601) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 141,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5602), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5603) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 142,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5605), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5605) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 143,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5607), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5607) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 144,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5609), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5609) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 145,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5611), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5611) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 146,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5613), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5614) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 147,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5615), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5616) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 148,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5618), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5618) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 149,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5620), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5620) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 150,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5622), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5622) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 151,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5624), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5625) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 152,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5626), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5627) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 153,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5628), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5629) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 154,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5631), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5631) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 155,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5633), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5633) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 156,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5635), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5635) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 157,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5637), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5637) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5730), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5731) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5738), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5738) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5740), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5741) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5742), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5743) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5745), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5745) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5747), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5748) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5749), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5750) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5752), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5752) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5754), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5754) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5300), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5304) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5311), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5311) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5313), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5314) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5315), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5316) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5317), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5318) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5320), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5320) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5322), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5322) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5324), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5325) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5326), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5327) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5329), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5329) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5331), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5331) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5333), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5333) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5335), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5335) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5337), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5338) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5339), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5340) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5341), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5342) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5343), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5344) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5346), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5346) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5348), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5348) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5350), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5351) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5352), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5353) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5354), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5355) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5356), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5357) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5358), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5359) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5361), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5361) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5363), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5363) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5365), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5365) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5367), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5367) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5369), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5369) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5371), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5371) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5373), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5374) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5375), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5376) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5377), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5378) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5380), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5380) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5382), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5382) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5384), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5384) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5386), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5387) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5388), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5389) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5390), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5391) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5392), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5393) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5394), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5395) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5397), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5397) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5399), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5399) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5401), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5401) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5403), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5403) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5405), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5405) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5814), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5818) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5823), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5823) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5837), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5837) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5839), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5839) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5841), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5841) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5843), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5844) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5845), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5846) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5847), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5848) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5849), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5850) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5852), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5852) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5854), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5854) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5856), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5856) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5858), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5858) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5860), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5860) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5861), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5862) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5863), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5864) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5865), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5866) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5868), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5868) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5870), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5870) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5871), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5872) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5873), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5874) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5875), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5876) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5877), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5878) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5879), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5880) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5881), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5882) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4677), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4679) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4690), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4690) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4693), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4693) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4697), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4697) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4700), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4700) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4721), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4723) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4726), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4726) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4728), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4728) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4730), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4730) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4734), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4734) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4738), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4739) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4743), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4743) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4746), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4746) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4749), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4749) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4752), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4753) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4755), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4756) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4758), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4759) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4764), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4764) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4767), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4767) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4770), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4770) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4773), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4773) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4776), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4776) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4779), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4780) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4785), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4786) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4789), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4789) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4792), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4792) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4795), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4795) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4798), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4798) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4800), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4801) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4804), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4805) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4808), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4808) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4812), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4813) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4815), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4816) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5054), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5054) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5056), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5056) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5058), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5058) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5060), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5060) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5062), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5062) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5064), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5064) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5065), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5066) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5067), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5068) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5069), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5070) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5071), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5072) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5073), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5074) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5075), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5075) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5077), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5077) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5079), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5079) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5081), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5081) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5083), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5083) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5085), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5085) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5087), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5087) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5088), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5089) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5090), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5091) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5092), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5093) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5094), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5095) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5096), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5097) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5098), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5099) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5100), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5101) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5102), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5103) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5104), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5105) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5106), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5107) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5110), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5110) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5112), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5112) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5113), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5114) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5115), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5116) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5119), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5119) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5120), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5121) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5122), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5123) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 69,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5124), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5125) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 70,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5126), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5127) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 71,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5128), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5129) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 72,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5130), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5130) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 73,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5132), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5133) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 74,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5134), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5134) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 75,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5136), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5136) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 76,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5138), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5138) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 77,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5140), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5140) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 78,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5142), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5142) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 79,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5144), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5144) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 80,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5145), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5146) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 81,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5147), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5148) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 82,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5149), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5150) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 83,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5151), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5152) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 84,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5153), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5154) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 85,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5155), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5156) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 86,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5157), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5157) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 87,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5159), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5159) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 88,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5161), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5161) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 89,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5163), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5163) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 90,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5165), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5165) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 91,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5167), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5167) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 92,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5168), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5169) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 93,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5170), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(5171) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4541), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4543) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4555), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4555) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4560), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4560) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4563), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4564) });

            migrationBuilder.UpdateData(
                table: "UserRoleMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4437), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(4439) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(3072), new DateTime(2025, 10, 10, 15, 38, 42, 498, DateTimeKind.Local).AddTicks(3111), "$2a$11$zu4CQKMKEgpiNKp5/5aHaudgtzmPxp7JzxNKq1l7kDQ1QMzJ9TJkW" });
        }
    }
}
