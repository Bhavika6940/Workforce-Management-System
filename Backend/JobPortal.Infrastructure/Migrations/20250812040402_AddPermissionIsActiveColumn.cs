using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobPortal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPermissionIsActiveColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "RolePermissionMappings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 299, DateTimeKind.Local).AddTicks(956), new DateTime(2025, 8, 12, 9, 34, 1, 299, DateTimeKind.Local).AddTicks(957) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 299, DateTimeKind.Local).AddTicks(961), new DateTime(2025, 8, 12, 9, 34, 1, 299, DateTimeKind.Local).AddTicks(962) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 299, DateTimeKind.Local).AddTicks(964), new DateTime(2025, 8, 12, 9, 34, 1, 299, DateTimeKind.Local).AddTicks(965) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 299, DateTimeKind.Local).AddTicks(1061), new DateTime(2025, 8, 12, 9, 34, 1, 299, DateTimeKind.Local).AddTicks(1062) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 299, DateTimeKind.Local).AddTicks(1064), new DateTime(2025, 8, 12, 9, 34, 1, 299, DateTimeKind.Local).AddTicks(1065) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 299, DateTimeKind.Local).AddTicks(1067), new DateTime(2025, 8, 12, 9, 34, 1, 299, DateTimeKind.Local).AddTicks(1076) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 299, DateTimeKind.Local).AddTicks(1086), new DateTime(2025, 8, 12, 9, 34, 1, 299, DateTimeKind.Local).AddTicks(1087) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 299, DateTimeKind.Local).AddTicks(1089), new DateTime(2025, 8, 12, 9, 34, 1, 299, DateTimeKind.Local).AddTicks(1090) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 299, DateTimeKind.Local).AddTicks(1118), new DateTime(2025, 8, 12, 9, 34, 1, 299, DateTimeKind.Local).AddTicks(1119) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 299, DateTimeKind.Local).AddTicks(1121), new DateTime(2025, 8, 12, 9, 34, 1, 299, DateTimeKind.Local).AddTicks(1122) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 299, DateTimeKind.Local).AddTicks(1124), new DateTime(2025, 8, 12, 9, 34, 1, 299, DateTimeKind.Local).AddTicks(1125) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 299, DateTimeKind.Local).AddTicks(1149), new DateTime(2025, 8, 12, 9, 34, 1, 299, DateTimeKind.Local).AddTicks(1150) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 299, DateTimeKind.Local).AddTicks(1152), new DateTime(2025, 8, 12, 9, 34, 1, 299, DateTimeKind.Local).AddTicks(1153) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 299, DateTimeKind.Local).AddTicks(1155), new DateTime(2025, 8, 12, 9, 34, 1, 299, DateTimeKind.Local).AddTicks(1156) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 299, DateTimeKind.Local).AddTicks(1158), new DateTime(2025, 8, 12, 9, 34, 1, 299, DateTimeKind.Local).AddTicks(1158) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 299, DateTimeKind.Local).AddTicks(1168), new DateTime(2025, 8, 12, 9, 34, 1, 299, DateTimeKind.Local).AddTicks(1168) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 299, DateTimeKind.Local).AddTicks(1170), new DateTime(2025, 8, 12, 9, 34, 1, 299, DateTimeKind.Local).AddTicks(1171) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(339), new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(340) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(343), new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(343) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(346), new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(346) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(349), new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(349) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(351), new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(352) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(374), new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(374) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(377), new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(377) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(379), new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(380) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(381), new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(382) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(384), new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(384) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(386), new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(387) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(406), new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(406) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(408), new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(409) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(411), new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(411) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(413), new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(414) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(416), new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(416) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(418), new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(419) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(421), new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(421) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(439), new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(440) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(442), new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(443) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(444), new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(445) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(447), new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(447) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(449), new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(450) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(452), new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(452) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(469), new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(470) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(472), new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(472) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(474), new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(475) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(477), new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(477) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(479), new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(480) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(481), new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(482) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(506), new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(507) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(522), new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(522) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(524), new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(525) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(527), new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(527) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(529), new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(530) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(547), new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(547) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(549), new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(550) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(552), new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(552) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(554), new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(555) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(556), new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(557) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(574), new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(575) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(577), new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(578) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(579), new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(580) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(582), new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(583) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(584), new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(585) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "IsActive", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(607), false, new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(608) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "IsActive", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(611), false, new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(611) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "IsActive", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(613), false, new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(613) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "IsActive", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(615), false, new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(616) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "IsActive", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(617), false, new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(618) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "IsActive", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(639), false, new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(639) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "IsActive", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(641), false, new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(642) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "IsActive", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(643), false, new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(644) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "IsActive", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(646), false, new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(646) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "IsActive", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(648), false, new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(649) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "IsActive", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(650), false, new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(651) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "IsActive", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(671), false, new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(672) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "IsActive", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(673), false, new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(674) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "IsActive", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(676), false, new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(676) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "IsActive", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(678), false, new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(678) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "IsActive", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(680), false, new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(681) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "IsActive", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(682), false, new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(683) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "IsActive", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(685), false, new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(686) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "IsActive", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(705), false, new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(706) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "IsActive", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(708), false, new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(708) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "IsActive", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(710), false, new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(711) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "IsActive", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(712), false, new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(713) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "IsActive", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(714), false, new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(715) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "IsActive", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(717), false, new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(717) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "IsActive", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(735), false, new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(736) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "IsActive", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(738), false, new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(738) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "IsActive", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(740), false, new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(740) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "IsActive", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(742), false, new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(742) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "IsActive", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(744), false, new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(744) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "IsActive", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(746), false, new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(747) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "IsActive", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(764), false, new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(765) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "IsActive", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(780), false, new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(781) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "IsActive", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(783), false, new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(783) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "IsActive", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(785), false, new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(786) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "IsActive", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(787), false, new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(788) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "IsActive", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(853), false, new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(854) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "IsActive", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(856), false, new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(856) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "IsActive", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(858), false, new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(858) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "IsActive", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(860), false, new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(861) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "IsActive", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(862), false, new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(863) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "IsActive", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(880), false, new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(881) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "IsActive", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(883), false, new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(883) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "IsActive", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(885), false, new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(885) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "IsActive", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(887), false, new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(888) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "IsActive", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(889), false, new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(890) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "CreatedOn", "IsActive", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(907), false, new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(908) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "CreatedOn", "IsActive", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(909), false, new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(910) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "CreatedOn", "IsActive", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(912), false, new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(912) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(194), new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(195) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(198), new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(199) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(201), new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(201) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(203), new DateTime(2025, 8, 12, 9, 34, 1, 89, DateTimeKind.Local).AddTicks(204) });

            migrationBuilder.UpdateData(
                table: "UserRoleMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 293, DateTimeKind.Local).AddTicks(3278), new DateTime(2025, 8, 12, 9, 34, 1, 293, DateTimeKind.Local).AddTicks(3279) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 8, 12, 9, 34, 1, 293, DateTimeKind.Local).AddTicks(2534), new DateTime(2025, 8, 12, 9, 34, 1, 293, DateTimeKind.Local).AddTicks(2560), "$2a$11$GajPRLOJyVFAW424C3/UNuixiP/78jNZUc936uirEmmmUeuE/CczK" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "RolePermissionMappings");

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 248, DateTimeKind.Local).AddTicks(695), new DateTime(2025, 8, 12, 0, 5, 20, 248, DateTimeKind.Local).AddTicks(696) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 248, DateTimeKind.Local).AddTicks(700), new DateTime(2025, 8, 12, 0, 5, 20, 248, DateTimeKind.Local).AddTicks(700) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 248, DateTimeKind.Local).AddTicks(703), new DateTime(2025, 8, 12, 0, 5, 20, 248, DateTimeKind.Local).AddTicks(703) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 248, DateTimeKind.Local).AddTicks(781), new DateTime(2025, 8, 12, 0, 5, 20, 248, DateTimeKind.Local).AddTicks(782) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 248, DateTimeKind.Local).AddTicks(785), new DateTime(2025, 8, 12, 0, 5, 20, 248, DateTimeKind.Local).AddTicks(785) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 248, DateTimeKind.Local).AddTicks(787), new DateTime(2025, 8, 12, 0, 5, 20, 248, DateTimeKind.Local).AddTicks(819) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 248, DateTimeKind.Local).AddTicks(837), new DateTime(2025, 8, 12, 0, 5, 20, 248, DateTimeKind.Local).AddTicks(838) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 248, DateTimeKind.Local).AddTicks(840), new DateTime(2025, 8, 12, 0, 5, 20, 248, DateTimeKind.Local).AddTicks(841) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 248, DateTimeKind.Local).AddTicks(865), new DateTime(2025, 8, 12, 0, 5, 20, 248, DateTimeKind.Local).AddTicks(866) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 248, DateTimeKind.Local).AddTicks(868), new DateTime(2025, 8, 12, 0, 5, 20, 248, DateTimeKind.Local).AddTicks(869) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 248, DateTimeKind.Local).AddTicks(871), new DateTime(2025, 8, 12, 0, 5, 20, 248, DateTimeKind.Local).AddTicks(872) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 248, DateTimeKind.Local).AddTicks(892), new DateTime(2025, 8, 12, 0, 5, 20, 248, DateTimeKind.Local).AddTicks(892) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 248, DateTimeKind.Local).AddTicks(895), new DateTime(2025, 8, 12, 0, 5, 20, 248, DateTimeKind.Local).AddTicks(895) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 248, DateTimeKind.Local).AddTicks(897), new DateTime(2025, 8, 12, 0, 5, 20, 248, DateTimeKind.Local).AddTicks(898) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 248, DateTimeKind.Local).AddTicks(900), new DateTime(2025, 8, 12, 0, 5, 20, 248, DateTimeKind.Local).AddTicks(901) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 248, DateTimeKind.Local).AddTicks(903), new DateTime(2025, 8, 12, 0, 5, 20, 248, DateTimeKind.Local).AddTicks(903) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 248, DateTimeKind.Local).AddTicks(905), new DateTime(2025, 8, 12, 0, 5, 20, 248, DateTimeKind.Local).AddTicks(906) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7022), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7023) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7026), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7027) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7030), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7031) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7033), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7034) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7037), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7037) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7072), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7073) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7076), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7077) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7079), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7080) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7083), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7083) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7085), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7086) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7088), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7089) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7115), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7115) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7118), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7118) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7120), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7121) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7123), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7123) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7125), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7126) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7128), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7128) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7130), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7131) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7151), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7152) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7154), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7154) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7156), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7157) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7159), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7159) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7161), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7162) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7164), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7164) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7183), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7183) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7185), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7186) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7188), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7188) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7190), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7191) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7193), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7193) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7195), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7196) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7213), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7214) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7229), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7230) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7234), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7234) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7238), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7238) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7240), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7240) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7259), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7259) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7261), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7262) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7264), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7264) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7266), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7267) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7269), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7269) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7286), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7287) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7366), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7367) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7369), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7369) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7371), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7372) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7374), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7375) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7400), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7401) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7404), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7404) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7406), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7407) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7408), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7409) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7410), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7411) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7433), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7433) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7435), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7436) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7438), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7438) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7440), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7441) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7442), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7443) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7444), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7445) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7464), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7465) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7466), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7467) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7468), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7469) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7471), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7471) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7473), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7473) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7475), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7475) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7478), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7478) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7498), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7499) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7501), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7501) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7503), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7504) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7505), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7506) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7507), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7508) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7510), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7510) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7528), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7529) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7530), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7531) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7533), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7533) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7535), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7535) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7537), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7538) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7539), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7540) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7558), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7559) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7574), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7575) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7576), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7577) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7579), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7579) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7581), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7581) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7599), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7600) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7602), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7602) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7604), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7604) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7606), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7606) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7608), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7609) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7625), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7626) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7628), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7628) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7630), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7630) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7632), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7632) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7634), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7635) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7652), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7653) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7655), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7655) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7657), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(7657) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(6732), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(6733) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(6749), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(6750) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(6753), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(6754) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(6757), new DateTime(2025, 8, 12, 0, 5, 20, 44, DateTimeKind.Local).AddTicks(6757) });

            migrationBuilder.UpdateData(
                table: "UserRoleMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 241, DateTimeKind.Local).AddTicks(187), new DateTime(2025, 8, 12, 0, 5, 20, 241, DateTimeKind.Local).AddTicks(188) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 8, 12, 0, 5, 20, 240, DateTimeKind.Local).AddTicks(9354), new DateTime(2025, 8, 12, 0, 5, 20, 240, DateTimeKind.Local).AddTicks(9376), "$2a$11$Fc/77IVOTK5OJTQzxUZFxe35QIwNnZg4mrB.v6H3GvePQnodwOnIy" });
        }
    }
}
