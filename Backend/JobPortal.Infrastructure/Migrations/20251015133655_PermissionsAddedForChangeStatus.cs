using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace JobPortal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class PermissionsAddedForChangeStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1399), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1400) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1411), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1412) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1414), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1414) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1416), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1416) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1418), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1419) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "DisplayName", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1421), "Shortlisted – Interview Pending", new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1421) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "DisplayName", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1423), "Applicant Rejected", new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1424) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1425), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1426) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1428), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1428) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1430), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1431) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1432), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1433) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1435), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1435) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1437), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1437) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1439), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1440) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1441), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1442) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1444), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1444) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1446), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1446) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 118,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1449), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1449) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 119,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1451), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1451) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 120,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1453), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1454) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 121,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1455), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1456) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 122,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1458), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1458) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 123,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1460), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1460) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 124,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1462), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1463) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 125,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1464), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1465) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 126,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1467), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1467) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 127,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1469), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1469) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 128,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1471), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1471) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 129,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1473), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1474) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 130,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1476), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1476) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 131,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1478), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1478) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 132,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1480), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1480) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 133,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1482), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1483) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 134,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1485), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1485) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 135,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1487), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1488) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 136,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1489), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1490) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 137,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1492), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1492) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 138,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1494), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1494) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 139,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1496), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1497) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 140,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1498), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1499) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 141,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1501), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1501) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 142,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1503), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1503) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 143,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1505), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1506) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 144,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1507), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1508) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 145,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1510), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1510) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 146,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1512), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1512) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 147,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1514), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1515) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 148,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1516), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1517) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 149,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1519), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1519) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 150,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1521), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1521) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 151,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1523), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1524) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 152,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1525), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1526) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 153,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1528), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1528) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 154,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1530), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1530) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 155,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1532), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1533) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 156,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1534), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1535) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 157,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1537), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1537) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 158,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1539), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1539) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 159,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1541), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1541) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 160,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1543), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1544) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 161,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1546), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1546) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 162,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1548), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1548) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 167,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1550), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1551) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 173,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1552), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1553) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 175,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1609), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1609) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 176,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1611), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1612) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 177,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1614), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1614) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 178,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1616), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1616) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 179,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1618), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1619) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 180,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1621), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1621) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 181,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1623), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1623) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 182,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1625), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1626) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 183,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1633), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1634) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 184,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1636), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1636) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 185,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1638), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1639) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 186,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1640), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1641) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 187,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1643), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1643) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 188,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1645), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1645) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 189,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1647), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1648) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 190,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1649), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1650) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 191,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1652), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1652) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 192,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1654), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1655) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 193,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1656), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1657) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 194,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1659), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1659) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 195,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1661), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1662) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 196,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1663), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1664) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 197,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1666), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1666) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 198,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1668), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1668) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 199,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1670), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1671) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 200,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1672), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1673) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 201,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1675), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1675) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 202,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1677), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1677) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 203,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1717), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1718) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 204,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1720), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1720) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 205,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1737), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1737) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 206,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1739), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1740) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 207,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1742), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1742) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 208,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1744), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1744) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 209,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1746), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1747) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 210,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1764), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1765) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 211,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1767), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1767) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 212,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1769), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1769) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 213,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1771), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1771) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 214,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1774), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1774) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 215,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1776), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1776) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 216,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1778), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1778) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 217,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1780), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1781) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 218,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1783), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1783) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 219,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1785), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1786) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 220,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1787), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1788) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 221,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1790), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1790) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 222,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1792), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1793) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 223,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1795), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1795) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 224,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1877), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1878) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 225,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1880), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1880) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 226,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1882), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1883) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 227,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1885), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1885) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 228,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1887), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1887) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 229,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1889), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1890) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 230,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1892), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1892) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 231,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1894), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1895) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 232,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1896), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1897) });

            migrationBuilder.InsertData(
                table: "MasterCodes",
                columns: new[] { "Id", "CodeName", "CodeType", "CreatedBy", "CreatedOn", "DisplayName", "IsActive", "IsDeleted", "ModifiedBy", "ModifiedOn", "SortOrder" },
                values: new object[,]
                {
                    { 234, "PreparingOffer", "ApplicationStatus", 1, new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1899), "Preparing Offer Letter", true, false, 1, new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1899), 150 },
                    { 235, "OfferOnHold", "ApplicationStatus", 1, new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1901), "Offer On Hold", true, false, 1, new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1902), 160 }
                });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1957), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1958) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1962), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1962) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1964), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1964) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1966), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1967) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1969), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1969) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1977), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1978) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1980), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1980) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1982), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1982) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1984), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1985) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1217), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1218) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1222), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1223) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1225), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1225) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1227), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1227) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1229), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1230) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1232), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1232) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1234), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1234) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1236), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1237) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1238), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1239) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1241), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1241) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1243), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1244) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1245), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1246) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1248), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1248) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1252), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1253) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1255), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1255) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1257), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1257) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1259), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1260) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1262), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1262) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1264), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1264) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1266), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1266) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1268), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1269) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1270), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1271) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1273), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1273) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1275), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1275) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1277), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1277) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1279), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1280) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1282), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1282) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1284), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1285) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1286), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1287) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1288), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1289) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1291), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1291) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1293), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1293) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1295), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1296) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1298), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1298) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1300), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1300) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1302), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1302) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1304), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1305) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1306), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1307) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1309), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1309) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1311), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1311) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1313), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1313) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1315), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1316) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1317), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1318) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1319), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1320) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1322), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1322) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1324), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1324) });

            migrationBuilder.InsertData(
                table: "Permissions",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "DisplayName", "IsActive", "IsDeleted", "ModifiedBy", "ModifiedOn", "Name" },
                values: new object[] { 47, 1, new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1326), "APPLICANTEVALUATION - CHANGE STATUS", true, false, 1, new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1326), "APPLICANTEVALUATION_CHANGE_STATUS" });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2038), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2039) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2042), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2043) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2044), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2045) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2046), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2047) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2048), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2049) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2050), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2051) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2052), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2053) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2054), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2055) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2056), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2057) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2059), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2059) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2061), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2061) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2063), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2063) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2065), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2065) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2066), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2067) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2068), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2069) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2070), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2071) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2072), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2073) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2075), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2075) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2077), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2077) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2079), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2079) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2081), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2081) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2083), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2083) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2085), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2085) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2087), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2087) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2089), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(2089) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(824), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(824) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(827), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(834) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(843), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(843) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(845), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(845) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(847), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(847) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(855), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(855) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(857), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(857) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(859), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(859) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(861), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(861) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(863), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(863) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(865), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(865) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(867), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(867) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(869), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(869) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(871), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(871) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(873), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(874) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(875), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(876) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(877), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(877) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(879), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(880) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(882), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(882) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(884), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(884) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(886), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(886) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(888), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(888) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(890), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(890) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(892), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(892) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(894), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(894) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(896), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(896) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(898), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(898) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(900), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(900) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(902), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(902) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(904), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(904) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(906), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(906) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(908), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(908) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(933), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(933) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(936), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(936) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(938), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(938) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(940), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(940) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(942), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(942) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(944), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(944) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(946), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(946) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(948), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(948) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(950), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(950) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(952), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(952) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(954), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(954) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(956), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(956) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(958), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(958) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(960), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(960) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(962), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(962) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(964), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(964) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(966), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(966) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(968), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(968) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(970), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(970) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(972), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(972) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(974), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(974) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(976), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(976) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(978), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(978) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(980), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(980) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(981), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(982) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(983), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(984) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(985), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(986) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(987), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(988) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(989), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(990) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(991), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(992) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(993), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(994) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(995), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(996) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(997), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(998) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1000), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1000) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1002), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1002) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1004), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1004) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 69,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1006), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1006) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 70,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1008), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1008) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 71,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1010), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1010) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 72,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1012), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1012) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 73,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1014), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1014) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 74,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1016), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1016) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 75,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1018), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1018) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 76,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1020), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1020) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 77,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1022), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1022) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 78,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1024), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1024) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 79,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1026), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1026) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 80,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1028), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1028) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 81,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1030), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1030) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 82,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1032), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1032) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 83,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1034), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1034) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 84,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1036), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1036) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 85,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1038), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1038) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 86,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1040), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1040) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 87,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1042), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1042) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 88,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1044), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1044) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 89,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1046), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1046) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 90,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1048), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1048) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 91,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1050), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1050) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 92,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1052), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1052) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 93,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1054), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1054) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(690), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(691) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(694), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(695) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(697), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(697) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(699), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(700) });

            migrationBuilder.UpdateData(
                table: "UserRoleMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(603), new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(605) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 10, 15, 19, 6, 54, 452, DateTimeKind.Local).AddTicks(9697), new DateTime(2025, 10, 15, 19, 6, 54, 452, DateTimeKind.Local).AddTicks(9701), "$2a$11$VYnLY737m3/shffMixqyEeaHtTyPs/yPW2Duw7qRZ6aINTmoyiADG" });

            migrationBuilder.InsertData(
                table: "RolePermissionMappings",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "IsActive", "IsDeleted", "ModifiedBy", "ModifiedOn", "PermissionId", "RoleId" },
                values: new object[,]
                {
                    { 94, 1, new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1173), true, false, 1, new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1174), 47, 1 },
                    { 95, 1, new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1176), true, false, 1, new DateTime(2025, 10, 15, 19, 6, 54, 453, DateTimeKind.Local).AddTicks(1176), 47, 3 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 234);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 235);

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 95);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2682), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2683) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2687), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2688) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2690), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2690) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2692), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2693) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2695), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2695) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "DisplayName", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2698), "Selected", new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2698) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "DisplayName", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2700), "Rejected", new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2701) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2703), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2703) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2705), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2705) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2708), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2708) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2710), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2711) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2713), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2714) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2716), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2716) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2718), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2719) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2721), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2721) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2723), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2724) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2726), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2726) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 118,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2729), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2729) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 119,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2731), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2732) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 120,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2734), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2734) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 121,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2736), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2737) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 122,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2739), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2739) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 123,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2742), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2742) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 124,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2744), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2744) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 125,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2746), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2747) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 126,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2749), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2749) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 127,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2751), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2752) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 128,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2754), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2754) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 129,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2756), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2757) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 130,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2759), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2759) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 131,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2762), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2762) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 132,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2764), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2764) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 133,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2766), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2767) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 134,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2769), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2770) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 135,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2772), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2772) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 136,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2774), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2775) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 137,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2777), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2777) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 138,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2779), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2780) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 139,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2782), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2782) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 140,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2784), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2785) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 141,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2787), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2787) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 142,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2789), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2790) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 143,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2792), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2793) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 144,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2795), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2796) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 145,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2797), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2798) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 146,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2800), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2800) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 147,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2802), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2803) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 148,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2805), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2805) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 149,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2807), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2808) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 150,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2810), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2810) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 151,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2813), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2813) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 152,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2816), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2816) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 153,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2818), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2819) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 154,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2821), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2821) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 155,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2823), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2824) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 156,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2825), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2826) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 157,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2828), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2829) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 158,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2831), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2831) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 159,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2839), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2840) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 160,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2842), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2842) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 161,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2844), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2845) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 162,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2847), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2848) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 167,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2850), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2850) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 173,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2852), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2853) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 175,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2933), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2933) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 176,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2936), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2936) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 177,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2938), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2939) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 178,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2941), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2941) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 179,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2943), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2944) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 180,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2946), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2947) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 181,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2949), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2949) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 182,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2951), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2952) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 183,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2954), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2954) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 184,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2956), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2957) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 185,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2959), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2960) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 186,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2961), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2962) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 187,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2964), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2965) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 188,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2966), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2967) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 189,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2969), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2969) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 190,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2971), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2972) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 191,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2974), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2974) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 192,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2977), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2977) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 193,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2979), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2980) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 194,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2982), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2982) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 195,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2984), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2984) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 196,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2986), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2987) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 197,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2989), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2989) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 198,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2991), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2992) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 199,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2994), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2994) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 200,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2996), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2997) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 201,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2999), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3000) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 202,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3002), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3002) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 203,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3039), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3040) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 204,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3042), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3043) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 205,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3082), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3083) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 206,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3085), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3086) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 207,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3088), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3088) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 208,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3090), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3091) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 209,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3093), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3093) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 210,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3095), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3096) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 211,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3098), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3098) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 212,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3100), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3101) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 213,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3103), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3103) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 214,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3105), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3106) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 215,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3108), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3108) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 216,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3110), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3111) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 217,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3113), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3114) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 218,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3116), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3117) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 219,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3119), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3119) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 220,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3121), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3122) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 221,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3124), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3125) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 222,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3135), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3136) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 223,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3138), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3138) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 224,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3189), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3189) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 225,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3191), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3192) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 226,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3194), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3194) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 227,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3196), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3197) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 228,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3198), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3199) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 229,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3201), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3202) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 230,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3204), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3204) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 231,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3207), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3208) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 232,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3209), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3210) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3326), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3326) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3330), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3331) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3333), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3333) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3335), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3336) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3338), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3338) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3341), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3342) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3344), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3344) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3346), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3347) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3349), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3349) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2453), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2455) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2461), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2462) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2464), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2464) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2466), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2467) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2468), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2469) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2471), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2472) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2474), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2475) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2477), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2477) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2479), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2480) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2482), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2482) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2484), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2485) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2487), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2487) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2489), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2490) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2492), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2492) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2499), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2499) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2501), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2502) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2504), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2504) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2506), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2507) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2509), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2509) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2511), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2512) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2514), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2514) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2516), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2517) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2519), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2519) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2521), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2521) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2523), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2524) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2526), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2526) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2528), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2529) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2531), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2531) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2533), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2534) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2535), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2536) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2538), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2538) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2540), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2541) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2542), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2543) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2545), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2546) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2548), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2548) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2557), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2557) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2560), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2560) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2562), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2562) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2564), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2565) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2567), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2567) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2569), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2570) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2571), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2572) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2574), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2574) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2576), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2577) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2579), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2579) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2581), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2581) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3416), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3417) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3421), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3421) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3423), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3423) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3425), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3426) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3427), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3428) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3430), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3430) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3432), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3432) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3434), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3434) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3436), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3436) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3438), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3439) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3440), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3441) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3442), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3443) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3444), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3445) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3447), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3447) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3449), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3449) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3451), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3451) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3453), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3454) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3456), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3456) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3458), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3458) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3460), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3460) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3462), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3462) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3464), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3464) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3466), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3466) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3468), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3468) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3470), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3471) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2034), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2035) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2040), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2046) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2054), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2055) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2056), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2057) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2059), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2059) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2068), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2068) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2070), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2070) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2072), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2072) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2074), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2075) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2077), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2077) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2079), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2080) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2081), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2082) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2083), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2084) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2086), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2086) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2088), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2088) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2090), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2090) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2092), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2092) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2095), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2095) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2097), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2097) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2099), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2099) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2101), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2102) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2103), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2104) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2105), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2106) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2108), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2108) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2110), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2110) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2112), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2113) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2114), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2115) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2116), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2117) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2118), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2119) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2121), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2121) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2123), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2123) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2125), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2125) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2127), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2128) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2130), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2131) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2132), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2133) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2134), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2135) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2137), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2137) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2139), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2139) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2141), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2141) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2143), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2143) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2145), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2146) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2148), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2148) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2150), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2150) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2152), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2153) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2154), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2155) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2156), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2157) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2159), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2159) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2161), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2161) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2163), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2164) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2165), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2166) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2167), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2168) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2169), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2170) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2172), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2172) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2174), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2176) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2177), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2178) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2179), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2180) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2181), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2182) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2184), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2184) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2186), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2186) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2188), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2188) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2190), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2191) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2192), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2193) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2195), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2195) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2197), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2197) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2199), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2199) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2202), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2203) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2205), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2205) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2207), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2207) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 69,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2209), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2209) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 70,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2211), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2212) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 71,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2213), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2214) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 72,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2216), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2217) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 73,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2219), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2219) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 74,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2221), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2221) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 75,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2223), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2223) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 76,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2225), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2226) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 77,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2227), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2228) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 78,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2230), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2230) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 79,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2232), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2232) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 80,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2234), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2234) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 81,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2245), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2245) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 82,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2247), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2247) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 83,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2249), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2250) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 84,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2251), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2252) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 85,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2253), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2254) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 86,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2256), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2256) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 87,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2258), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2258) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 88,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2260), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2260) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 89,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2262), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2262) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 90,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2264), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2265) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 91,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2266), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2267) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 92,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2268), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2269) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 93,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2271), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2271) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(1845), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(1846) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(1850), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(1851) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(1853), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(1853) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(1855), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(1856) });

            migrationBuilder.UpdateData(
                table: "UserRoleMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(1736), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(1736) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(737), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(742), "$2a$11$Zh5seKNCeRScKBlA1vVem.FP5xv1SX1BUb7RBvpbdOX2W8olUjlHm" });
        }
    }
}
