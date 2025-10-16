using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobPortal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ApplicantEducationMappingChanged : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Educations_MasterCodes_MasterCodeId",
                table: "Educations");

            migrationBuilder.DropIndex(
                name: "IX_Educations_MasterCodeId",
                table: "Educations");

            migrationBuilder.DropColumn(
                name: "EducationCodeId",
                table: "Educations");

            migrationBuilder.DropColumn(
                name: "MasterCodeId",
                table: "Educations");

            migrationBuilder.AddColumn<int>(
                name: "EducationCodeId",
                table: "ApplicantEducationMappings",
                type: "int",
                nullable: false,
                defaultValue: 0);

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApplicantEducationMappings_MasterCodes_MasterCodeId",
                table: "ApplicantEducationMappings");

            migrationBuilder.DropIndex(
                name: "IX_ApplicantEducationMappings_MasterCodeId",
                table: "ApplicantEducationMappings");

            migrationBuilder.DropColumn(
                name: "EducationCodeId",
                table: "ApplicantEducationMappings");

            migrationBuilder.DropColumn(
                name: "MasterCodeId",
                table: "ApplicantEducationMappings");

            migrationBuilder.AddColumn<int>(
                name: "EducationCodeId",
                table: "Educations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MasterCodeId",
                table: "Educations",
                type: "int",
                nullable: false,
                defaultValue: 0);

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
    }
}
