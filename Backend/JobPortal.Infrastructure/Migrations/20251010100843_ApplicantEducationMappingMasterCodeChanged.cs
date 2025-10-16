using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobPortal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ApplicantEducationMappingMasterCodeChanged : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApplicantEducationMappings_MasterCodes_MasterCodeId",
                table: "ApplicantEducationMappings");

            migrationBuilder.DropIndex(
                name: "IX_ApplicantEducationMappings_MasterCodeId",
                table: "ApplicantEducationMappings");

            migrationBuilder.DropColumn(
                name: "MasterCodeId",
                table: "ApplicantEducationMappings");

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

            migrationBuilder.CreateIndex(
                name: "IX_ApplicantEducationMappings_EducationCodeId",
                table: "ApplicantEducationMappings",
                column: "EducationCodeId");

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicantEducationMappings_MasterCodes_EducationCodeId",
                table: "ApplicantEducationMappings",
                column: "EducationCodeId",
                principalTable: "MasterCodes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApplicantEducationMappings_MasterCodes_EducationCodeId",
                table: "ApplicantEducationMappings");

            migrationBuilder.DropIndex(
                name: "IX_ApplicantEducationMappings_EducationCodeId",
                table: "ApplicantEducationMappings");

            migrationBuilder.AddColumn<int>(
                name: "MasterCodeId",
                table: "ApplicantEducationMappings",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1644), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1644) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1651), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1651) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1653), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1653) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1655), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1656) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1657), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1658) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1660), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1661) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1663), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1663) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1665), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1666) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1668), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1668) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1670), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1671) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1673), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1673) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1675), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1676) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1677), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1678) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1680), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1680) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1682), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1682) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1684), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1685) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1686), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1687) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 118,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1689), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1690) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 119,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1692), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1692) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 120,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1694), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1695) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 121,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1697), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1698) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 122,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1700), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1700) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 123,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1702), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1702) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 124,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1704), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1705) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 125,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1706), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1707) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 126,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1709), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1709) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 127,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1711), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1711) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 128,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1713), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1714) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 129,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1715), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1716) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 130,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1718), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1718) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 131,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1720), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1720) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 132,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1722), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1723) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 133,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1725), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1725) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 134,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1734), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1734) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 135,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1736), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1737) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 136,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1738), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1739) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 137,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1741), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1741) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 138,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1743), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1744) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 139,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1746), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1746) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 140,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1748), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1748) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 141,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1750), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1751) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 142,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1753), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1753) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 143,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1755), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1755) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 144,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1757), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1757) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 145,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1759), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1760) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 146,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1762), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1762) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 147,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1764), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1765) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 148,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1766), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1767) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 149,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1769), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1769) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 150,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1771), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1771) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 151,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1773), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1774) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 152,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1775), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1776) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 153,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1778), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1778) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 154,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1780), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1781) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 155,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1782), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1783) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 156,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1784), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1785) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 157,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1787), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1787) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1853), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1854) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1858), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1859) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1861), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1861) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1863), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1864) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1865), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1866) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1868), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1869) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1871), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1871) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1873), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1873) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1877), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1877) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1469), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1471) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1477), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1478) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1479), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1480) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1482), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1482) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1484), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1484) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1487), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1487) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1489), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1490) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1491), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1492) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1494), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1494) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1496), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1497) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1499), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1499) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1501), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1501) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1503), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1504) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1505), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1506) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1508), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1508) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1510), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1510) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1512), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1512) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1515), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1515) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1517), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1517) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1527), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1527) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1529), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1530) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1533), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1533) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1535), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1535) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1537), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1537) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1539), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1539) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1541), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1542) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1544), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1544) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1546), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1547) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1549), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1549) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1551), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1551) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1553), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1554) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1555), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1556) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1557), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1558) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1560), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1561) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1563), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1563) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1565), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1565) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1567), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1568) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1570), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1570) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1572), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1572) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1574), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1575) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1576), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1577) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1579), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1579) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1581), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1581) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1583), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1584) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1585), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1586) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1588), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1588) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1920), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1921) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1924), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1925) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1927), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1927) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1928), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1929) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1930), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1931) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1933), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1933) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1935), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1935) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1937), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1938) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1939), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1939) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1942), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1942) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1944), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1944) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1946), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1946) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1948), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1948) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1950), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1950) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1952), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1952) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1953), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1954) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1955), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1956) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1958), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1959) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1960), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1961) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1962), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1963) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1964), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1965) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1966), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1967) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1968), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1969) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1970), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1971) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1972), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1973) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1157), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1157) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1161), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1161) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1163), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1164) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1165), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1166) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1167), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1168) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1180), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1180) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1182), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1182) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1184), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1184) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1186), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1186) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1188), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1189) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1190), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1191) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1192), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1193) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1194), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1195) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1196), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1197) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1198), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1199) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1200), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1201) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1202), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1203) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1205), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1205) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1207), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1208) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1209), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1210) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1211), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1212) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1214), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1215) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1216), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1217) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1218), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1219) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1220), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1221) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1222), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1223) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1224), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1225) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1226), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1227) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1228), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1229) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1230), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1231) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1232), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1233) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1234), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1235) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1236), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1237) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1239), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1239) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1241), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1241) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1243), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1243) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1245), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1245) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1247), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1247) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1249), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1249) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1252), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1252) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1254), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1254) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1256), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1256) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1258), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1258) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1260), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1260) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1262), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1262) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1264), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1264) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1266), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1266) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1268), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1269) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1270), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1271) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1272), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1273) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1274), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1275) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1276), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1277) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1278), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1279) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1280), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1281) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1282), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1283) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1285), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1285) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1288), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1288) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1290), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1290) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1292), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1292) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1294), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1294) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1296), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1296) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1298), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1299) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1300), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1301) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1302), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1303) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1330), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1330) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1333), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1333) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1335), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1335) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1337), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1337) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 69,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1339), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1339) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 70,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1341), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1341) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 71,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1343), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1343) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 72,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1345), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1345) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 73,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1347), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1347) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 74,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1349), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1349) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 75,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1351), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1351) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 76,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1353), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1353) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 77,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1355), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1355) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 78,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1357), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1357) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 79,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1359), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1359) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 80,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1361), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1361) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 81,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1363), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1363) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 82,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1365), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1365) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 83,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1367), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1367) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 84,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1369), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1370) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 85,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1371), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1372) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 86,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1373), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1374) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 87,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1375), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1376) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 88,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1377), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1378) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 89,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1379), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1380) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 90,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1382), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1382) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 91,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1384), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1384) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 92,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1386), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1386) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 93,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1387), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1388) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1088), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1088) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1093), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1094) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1096), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1096) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1098), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1099) });

            migrationBuilder.UpdateData(
                table: "UserRoleMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1019), new DateTime(2025, 10, 10, 15, 32, 34, 349, DateTimeKind.Local).AddTicks(1020) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 10, 10, 15, 32, 34, 346, DateTimeKind.Local).AddTicks(4378), new DateTime(2025, 10, 10, 15, 32, 34, 346, DateTimeKind.Local).AddTicks(4393), "$2a$11$koaucmUrJ5zpk2YuNjQG2OP7XmVuuaQxkVcOENqCRaHvf2cc3f4Tq" });

            migrationBuilder.CreateIndex(
                name: "IX_ApplicantEducationMappings_MasterCodeId",
                table: "ApplicantEducationMappings",
                column: "MasterCodeId");

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicantEducationMappings_MasterCodes_MasterCodeId",
                table: "ApplicantEducationMappings",
                column: "MasterCodeId",
                principalTable: "MasterCodes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
