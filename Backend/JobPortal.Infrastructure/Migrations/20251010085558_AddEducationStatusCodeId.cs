using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobPortal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddEducationStatusCodeId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Educations_MasterCodes_EducationTypeId",
                table: "Educations");

            migrationBuilder.DropIndex(
                name: "IX_Educations_EducationTypeId",
                table: "Educations");

            migrationBuilder.RenameColumn(
                name: "StatusCodeId",
                table: "Educations",
                newName: "MasterCodeId");

            migrationBuilder.RenameColumn(
                name: "EducationTypeId",
                table: "Educations",
                newName: "EducationCodeId");

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5999), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5999) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6007), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6008) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6009), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6010) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6012), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6012) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6014), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6014) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6016), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6017) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6019), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6019) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6021), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6021) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6023), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6024) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6026), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6026) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6028), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6029) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6030), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6031) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6033), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6033) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6035), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6035) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6037), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6038) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6040), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6040) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6042), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6042) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 118,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6044), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6045) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 119,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6047), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6047) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 120,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6049), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6049) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 121,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6051), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6052) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 122,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6053), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6054) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 123,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6056), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6056) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 124,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6058), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6058) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 125,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6060), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6061) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 126,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6063), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6063) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 127,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6065), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6065) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 128,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6067), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6067) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 129,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6069), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6070) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 130,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6072), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6072) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 131,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6074), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6074) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 132,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6076), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6077) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 133,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6078), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6079) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 134,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6081), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6081) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 135,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6083), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6084) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 136,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6086), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6086) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 137,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6088), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6088) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 138,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6090), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6091) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 139,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6092), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6093) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 140,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6095), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6095) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 141,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6097), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6097) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 142,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6099), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6100) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 143,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6102), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6102) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 144,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6104), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6104) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 145,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6106), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6106) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 146,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6108), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6109) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 147,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6111), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6111) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 148,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6113), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6113) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 149,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6229), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6229) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 150,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6231), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6232) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 151,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6234), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6234) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 152,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6236), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6236) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 153,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6238), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6238) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 154,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6240), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6241) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 155,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6243), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6243) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 156,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6245), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6245) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 157,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6247), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6248) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6352), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6354) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6360), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6360) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6362), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6363) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6365), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6365) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6367), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6367) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6370), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6370) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6372), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6372) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6374), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6375) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6377), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6377) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5762), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5762) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5768), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5768) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5770), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5771) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5772), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5773) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5775), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5775) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5777), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5778) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5779), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5780) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5781), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5782) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5784), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5784) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5786), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5786) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5788), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5789) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5790), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5791) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5792), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5793) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5795), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5795) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5797), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5797) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5799), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5799) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5801), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5802) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5804), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5804) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5806), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5806) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5808), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5808) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5810), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5810) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5812), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5813) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5814), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5815) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5816), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5817) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5819), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5819) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5821), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5821) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5823), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5823) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5825), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5826) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5827), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5828) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5829), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5830) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5832), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5832) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5834), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5834) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5836), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5836) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5853), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5853) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5855), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5855) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5857), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5857) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5859), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5859) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5861), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5862) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5863), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5864) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5865), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5866) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5867), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5868) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5870), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5870) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5872), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5872) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5874), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5874) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5876), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5877) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5878), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5879) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6444), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6447) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6451), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6451) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6453), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6453) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6455), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6455) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6457), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6457) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6459), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6459) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6461), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6461) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6463), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6463) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6465), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6465) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6467), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6468) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6469), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6470) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6471), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6471) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6473), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6473) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6475), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6476) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6477), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6477) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6479), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6479) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6481), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6481) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6483), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6484) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6485), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6486) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6487), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6488) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6489), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6490) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6491), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6492) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6493), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6494) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6495), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6496) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6497), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(6497) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5358), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5358) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5363), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5377) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5386), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5386) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5387), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5388) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5389), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5390) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5400), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5400) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5402), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5402) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5404), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5404) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5406), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5406) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5408), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5409) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5410), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5411) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5412), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5413) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5414), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5415) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5416), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5417) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5418), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5419) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5420), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5421) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5422), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5423) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5425), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5425) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5427), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5427) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5429), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5429) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5431), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5431) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5433), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5433) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5435), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5435) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5437), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5437) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5438), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5439) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5441), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5441) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5442), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5443) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5445), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5445) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5447), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5447) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5449), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5449) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5450), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5451) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5471), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5472) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5474), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5474) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5477), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5477) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5479), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5479) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5481), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5481) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5483), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5483) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5485), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5485) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5487), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5487) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5488), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5489) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5490), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5491) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5492), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5493) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5494), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5495) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5496), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5497) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5498), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5499) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5500), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5501) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5502), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5503) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5504), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5505) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5506), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5507) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5508), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5511) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5512), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5513) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5514), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5515) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5516), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5517) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5518), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5519) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5520), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5521) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5522), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5523) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5524), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5525) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5526), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5527) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5528), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5529) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5530), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5531) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5532), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5533) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5534), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5534) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5536), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5536) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5538), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5538) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5540), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5540) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5542), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5543) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5544), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5545) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5546), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5547) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 69,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5548), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5549) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 70,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5561), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5561) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 71,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5563), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5563) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 72,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5565), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5565) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 73,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5567), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5567) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 74,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5569), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5569) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 75,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5571), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5571) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 76,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5573), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5573) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 77,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5574), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5575) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 78,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5576), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5577) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 79,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5578), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5579) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 80,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5580), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5581) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 81,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5582), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5583) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 82,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5584), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5585) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 83,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5586), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5587) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 84,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5588), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5589) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 85,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5590), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5591) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 86,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5592), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5593) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 87,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5594), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5595) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 88,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5596), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5597) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 89,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5598), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5599) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 90,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5600), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5601) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 91,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5602), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5603) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 92,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5604), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5605) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 93,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5606), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5607) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5148), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5148) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5152), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5153) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5155), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5155) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5157), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5157) });

            migrationBuilder.UpdateData(
                table: "UserRoleMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5019), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(5021) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(3747), new DateTime(2025, 10, 10, 14, 25, 58, 248, DateTimeKind.Local).AddTicks(3754), "$2a$11$pxW9Cc7lgEUs5ovhdGkKmenQdMrXRGiHYoY0Z6.LEuLbvDkMzM/6K" });

            migrationBuilder.CreateIndex(
                name: "IX_Educations_MasterCodeId",
                table: "Educations",
                column: "MasterCodeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Educations_MasterCodes_MasterCodeId",
                table: "Educations",
                column: "MasterCodeId",
                principalTable: "MasterCodes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Educations_MasterCodes_MasterCodeId",
                table: "Educations");

            migrationBuilder.DropIndex(
                name: "IX_Educations_MasterCodeId",
                table: "Educations");

            migrationBuilder.RenameColumn(
                name: "MasterCodeId",
                table: "Educations",
                newName: "StatusCodeId");

            migrationBuilder.RenameColumn(
                name: "EducationCodeId",
                table: "Educations",
                newName: "EducationTypeId");

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9320), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9321) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9324), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9325) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9327), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9327) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9329), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9329) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9331), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9332) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9334), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9334) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9336), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9336) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9338), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9339) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9341), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9341) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9343), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9344) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9345), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9346) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9348), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9348) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9350), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9350) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9352), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9353) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9354), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9355) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9357), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9357) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9359), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9359) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 118,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9361), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9362) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 119,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9364), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9364) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 120,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9366), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9366) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 121,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9368), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9369) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 122,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9370), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9371) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 123,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9373), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9373) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 124,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9375), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9375) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 125,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9377), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9378) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 126,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9379), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9380) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 127,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9382), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9382) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 128,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9384), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9384) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 129,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9386), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9387) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 130,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9388), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9389) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 131,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9391), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9391) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 132,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9393), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9393) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 133,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9395), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9396) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 134,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9398), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9398) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 135,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9400), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9400) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 136,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9402), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9403) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 137,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9404), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9405) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 138,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9407), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9407) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 139,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9409), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9409) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 140,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9411), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9412) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 141,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9413), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9414) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 142,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9416), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9416) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 143,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9418), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9418) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 144,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9420), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9421) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 145,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9422), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9423) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 146,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9425), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9425) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 147,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9427), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9427) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 148,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9429), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9430) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 149,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9432), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9432) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 150,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9434), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9434) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 151,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9436), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9437) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 152,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9438), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9439) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 153,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9441), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9441) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 154,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9443), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9443) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 155,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9445), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9446) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 156,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9447), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9448) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 157,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9450), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9450) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9531), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9532) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9535), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9536) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9538), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9538) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9540), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9541) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9543), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9543) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9545), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9546) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9548), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9548) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9550), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9551) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9558), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9559) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9059), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9060) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9067), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9067) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9069), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9069) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9071), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9071) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9073), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9074) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9076), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9076) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9078), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9078) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9080), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9080) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9082), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9082) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9084), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9085) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9087), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9087) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9089), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9089) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9091), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9091) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9093), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9093) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9095), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9096) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9097), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9098) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9099), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9100) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9102), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9102) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9104), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9104) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9106), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9107) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9108), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9109) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9110), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9111) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9113), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9113) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9115), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9115) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9117), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9117) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9119), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9120) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9121), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9122) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9123), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9124) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9126), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9126) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9128), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9128) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9130), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9130) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9132), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9132) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9134), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9135) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9137), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9137) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9139), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9139) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9141), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9141) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9143), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9143) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9145), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9146) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9147), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9148) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9149), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9150) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9152), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9152) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9154), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9154) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9156), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9168) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9170), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9171) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9173), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9173) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9175), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9175) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9615), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9616) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9619), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9619) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9621), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9621) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9623), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9623) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9625), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9625) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9627), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9628) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9630), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9630) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9632), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9632) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9634), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9634) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9636), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9637) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9638), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9639) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9640), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9641) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9642), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9643) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9645), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9645) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9647), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9647) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9649), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9649) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9651), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9651) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9653), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9654) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9655), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9656) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9657), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9658) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9659), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9660) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9662), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9662) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9664), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9664) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9666), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9666) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9668), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(9668) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8717), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8718) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8721), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8727) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8734), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8735) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8736), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8736) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8738), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8738) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8746), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8747) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8748), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8749) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8750), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8751) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8752), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8753) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8755), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8755) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8757), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8757) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8759), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8759) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8761), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8761) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8763), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8763) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8765), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8765) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8767), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8767) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8768), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8769) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8771), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8771) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8773), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8773) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8775), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8775) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8802), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8803) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8804), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8805) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8806), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8807) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8808), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8809) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8810), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8811) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8812), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8813) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8814), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8815) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8816), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8817) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8818), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8818) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8820), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8820) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8822), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8822) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8824), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8824) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8826), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8826) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8828), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8829) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8830), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8831) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8832), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8833) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8834), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8835) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8836), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8837) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8838), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8839) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8840), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8841) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8842), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8843) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8844), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8845) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8846), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8847) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8848), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8849) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8850), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8851) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8852), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8853) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8854), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8855) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8856), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8857) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8858), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8859) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8860), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8861) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8862), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8862) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8864), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8864) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8866), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8866) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8868), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8868) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8870), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8870) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8872), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8872) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8874), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8874) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8876), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8876) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8878), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8878) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8880), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8880) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8882), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8882) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8884), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8884) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8886), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8886) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8888), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8888) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8890), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8890) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8892), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8893) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8894), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8895) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8896), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8897) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 69,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8898), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8899) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 70,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8900), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8901) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 71,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8902), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8903) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 72,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8904), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8905) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 73,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8906), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8906) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 74,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8908), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8908) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 75,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8910), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8910) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 76,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8912), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8912) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 77,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8914), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8914) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 78,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8916), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8916) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 79,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8918), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8918) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 80,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8920), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8920) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 81,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8922), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8922) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 82,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8924), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8924) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 83,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8926), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8926) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 84,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8928), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8928) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 85,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8930), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8930) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 86,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8932), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8932) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 87,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8934), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8934) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 88,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8936), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8936) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 89,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8937), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8938) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 90,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8939), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8940) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 91,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8941), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8942) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 92,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8943), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8944) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 93,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8945), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8946) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8595), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8596) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8599), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8599) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8601), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8602) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8603), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8604) });

            migrationBuilder.UpdateData(
                table: "UserRoleMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8541), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(8541) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(7860), new DateTime(2025, 10, 10, 14, 17, 38, 634, DateTimeKind.Local).AddTicks(7864), "$2a$11$a/aMTOSI92ilaoW.okOkYugsen9s8gJ3uXRxe6LZ/PbcZ3yQZpxxW" });

            migrationBuilder.CreateIndex(
                name: "IX_Educations_EducationTypeId",
                table: "Educations",
                column: "EducationTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Educations_MasterCodes_EducationTypeId",
                table: "Educations",
                column: "EducationTypeId",
                principalTable: "MasterCodes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
