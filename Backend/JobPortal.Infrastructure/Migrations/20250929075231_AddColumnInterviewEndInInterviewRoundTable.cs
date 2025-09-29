using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobPortal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddColumnInterviewEndInInterviewRoundTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "InterviewEnd",
                table: "InterviewRounds",
                type: "datetime2",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1999), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2000) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2003), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2003) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2005), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2005) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2025), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2025) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2027), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2027) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2029), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2030) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2031), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2032) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2033), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2034) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2051), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2051) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2053), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2054) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2055), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2056) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2072), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2073) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2074), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2075) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2077), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2077) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2079), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2079) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2081), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2081) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2083), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2084) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2130), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2131) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2133), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2134) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2136), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2136) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2138), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2138) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2140), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2141) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2143), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2143) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2145), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2145) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2147), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2148) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2150), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2150) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1622), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1623) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1625), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1625) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1627), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1627) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1629), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1629) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1631), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1632) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1654), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1654) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1656), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1656) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1658), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1658) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1660), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1660) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1662), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1663) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1664), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1665) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1790), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1790) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1792), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1793) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1794), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1795) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1796), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1797) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1798), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1799) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1803), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1804) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1805), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1806) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1834), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1834) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1836), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1837) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1838), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1839) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1840), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1841) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1842), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1843) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1845), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1845) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1862), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1863) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1864), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1865) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1866), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1867) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1868), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1869) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1870), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1871) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1873), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1873) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1890), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1890) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1905), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1906) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1907), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1908) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1909), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1910) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1912), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1912) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1931), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1931) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1933), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1934) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1935), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1936) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1937), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1938) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1939), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1940) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1956), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1957) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1958), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1959) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1960), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1961) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1962), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1963) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1965), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1965) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2184), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2185) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2188), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2189) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2190), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2190) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2192), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2192) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2194), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2194) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2196), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2196) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2198), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2198) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2200), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2200) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2202), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2202) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2204), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2204) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2206), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2206) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2207), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2208) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2210), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2210) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2212), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2212) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2214), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(2214) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1178), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1180) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1181), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1187) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1198), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1199) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1200), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1201) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1202), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1203) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1271), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1272) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1273), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1274) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1275), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1276) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1277), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1277) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1279), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1279) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1281), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1281) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1302), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1302) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1304), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1304) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1330), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1331) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1332), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1333) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1334), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1335) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1336), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1337) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1338), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1338) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1378), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1379) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1380), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1381) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1382), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1383) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1384), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1385) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1386), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1387) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1388), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1388) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1416), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1416) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1418), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1418) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1420), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1420) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1422), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1422) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1424), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1424) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1426), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1426) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1463), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1464) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1479), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1480) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1481), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1482) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1483), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1484) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1485), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1486) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1539), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1539) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1541), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1541) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1543), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1543) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1545), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1545) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1547), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1547) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1564), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1565) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1566), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1567) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1568), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1569) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1570), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1570) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1572), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1572) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1589), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1590) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1591), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1592) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1593), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1594) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1093), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1095) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1098), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1099) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1100), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1101) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1103), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1103) });

            migrationBuilder.UpdateData(
                table: "UserRoleMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1017), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(1018) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(196), new DateTime(2025, 9, 29, 13, 22, 30, 613, DateTimeKind.Local).AddTicks(203), "$2a$11$C5JyILKo/wrIjSdmvAEVq.ZpavABW85ZNcmShcVUVuDkebVspyzj." });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InterviewEnd",
                table: "InterviewRounds");

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7185), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7186) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7188), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7189) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7191), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7191) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7220), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7221) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7223), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7223) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7225), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7226) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7228), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7228) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7230), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7230) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7251), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7251) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7253), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7254) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7255), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7256) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7275), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7276) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7278), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7278) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7280), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7281) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7282), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7283) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7285), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7285) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7287), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7288) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7343), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7345) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7347), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7347) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7349), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7350) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7352), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7352) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7354), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7355) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7356), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7357) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7359), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7359) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7361), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7362) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7364), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7364) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6876), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6879) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6881), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6881) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6883), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6884) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6885), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6886) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6888), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6888) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6917), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6917) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6919), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6920) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6921), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6922) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6923), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6924) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6926), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6926) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6928), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6928) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6948), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6948) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6950), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6951) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6952), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6953) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6955), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6955) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6957), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6957) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6959), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6960) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6961), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6962) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6982), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6983) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6985), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6985) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6987), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6987) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6989), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6989) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6991), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6992) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6993), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6994) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7013), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7013) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7015), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7015) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7017), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7018) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7019), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7020) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7022), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7022) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7024), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7024) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7042), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7043) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7058), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7059) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7060), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7061) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7063), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7063) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7065), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7065) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7084), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7084) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7086), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7087) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7088), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7089) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7091), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7091) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7093), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7093) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7111), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7111) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7113), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7113) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7124), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7125) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7127), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7127) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7129), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7129) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7411), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7415) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7418), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7419) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7420), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7421) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7422), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7423) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7424), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7425) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7427), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7427) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7429), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7429) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7431), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7431) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7433), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7433) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7435), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7435) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7437), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7437) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7439), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7439) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7441), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7442) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7443), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7444) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7445), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7446) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6548), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6548) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6550), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6551) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6552), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6553) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6554), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6555) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6556), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6557) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6601), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6601) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6603), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6604) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6605), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6606) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6607), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6608) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6609), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6610) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6611), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6612) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6632), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6633) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6634), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6635) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6637), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6637) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6639), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6639) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6641), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6641) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6643), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6643) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6645), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6645) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6670), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6670) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6672), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6672) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6674), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6674) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6676), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6676) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6678), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6678) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6680), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6680) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6700), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6700) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6702), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6702) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6704), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6705) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6706), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6707) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6708), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6709) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6710), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6711) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6729), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6730) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6748), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6749) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6750), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6751) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6752), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6753) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6754), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6755) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6774), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6774) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6776), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6776) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6778), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6779) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6780), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6781) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6782), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6783) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6801), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6801) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6803), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6803) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6805), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6805) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6807), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6807) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6809), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6809) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6836), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6837) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6838), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6839) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6841), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6841) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6477), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6478) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6481), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6482) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6484), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6484) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6486), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6486) });

            migrationBuilder.UpdateData(
                table: "UserRoleMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6395), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6395) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(4989), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(5028), "$2a$11$HWsvv3.M.27PkXkKs.l.QeSryEr7r/uCQ/BfGHdlN5kkUd3ZvyMpa" });
        }
    }
}
