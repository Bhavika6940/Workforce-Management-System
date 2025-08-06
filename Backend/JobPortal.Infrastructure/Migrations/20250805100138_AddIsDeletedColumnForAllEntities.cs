using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobPortal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddIsDeletedColumnForAllEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Roles",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Resumes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "MasterCodes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Jobs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "InterviewSchedules",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "InterviewRounds",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "CoverLetters",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Applicants",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "ApplicantEvaluations",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "IsDeleted", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 15, 31, 38, 180, DateTimeKind.Local).AddTicks(9838), false, new DateTime(2025, 8, 5, 15, 31, 38, 180, DateTimeKind.Local).AddTicks(9838) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "IsDeleted", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 15, 31, 38, 180, DateTimeKind.Local).AddTicks(9842), false, new DateTime(2025, 8, 5, 15, 31, 38, 180, DateTimeKind.Local).AddTicks(9843) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "IsDeleted", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 15, 31, 38, 180, DateTimeKind.Local).AddTicks(9845), false, new DateTime(2025, 8, 5, 15, 31, 38, 180, DateTimeKind.Local).AddTicks(9846) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "IsDeleted", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 15, 31, 38, 180, DateTimeKind.Local).AddTicks(9908), false, new DateTime(2025, 8, 5, 15, 31, 38, 180, DateTimeKind.Local).AddTicks(9908) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "IsDeleted", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 15, 31, 38, 180, DateTimeKind.Local).AddTicks(9911), false, new DateTime(2025, 8, 5, 15, 31, 38, 180, DateTimeKind.Local).AddTicks(9911) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "IsDeleted", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 15, 31, 38, 180, DateTimeKind.Local).AddTicks(9914), false, new DateTime(2025, 8, 5, 15, 31, 38, 180, DateTimeKind.Local).AddTicks(9932) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "IsDeleted", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 15, 31, 38, 180, DateTimeKind.Local).AddTicks(9947), false, new DateTime(2025, 8, 5, 15, 31, 38, 180, DateTimeKind.Local).AddTicks(9947) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "IsDeleted", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 15, 31, 38, 180, DateTimeKind.Local).AddTicks(9950), false, new DateTime(2025, 8, 5, 15, 31, 38, 180, DateTimeKind.Local).AddTicks(9950) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "CreatedOn", "IsDeleted", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 15, 31, 38, 180, DateTimeKind.Local).AddTicks(9978), false, new DateTime(2025, 8, 5, 15, 31, 38, 180, DateTimeKind.Local).AddTicks(9979) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "CreatedOn", "IsDeleted", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 15, 31, 38, 180, DateTimeKind.Local).AddTicks(9981), false, new DateTime(2025, 8, 5, 15, 31, 38, 180, DateTimeKind.Local).AddTicks(9982) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "CreatedOn", "IsDeleted", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 15, 31, 38, 180, DateTimeKind.Local).AddTicks(9984), false, new DateTime(2025, 8, 5, 15, 31, 38, 180, DateTimeKind.Local).AddTicks(9984) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "CreatedOn", "IsDeleted", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 15, 31, 38, 181, DateTimeKind.Local).AddTicks(8), false, new DateTime(2025, 8, 5, 15, 31, 38, 181, DateTimeKind.Local).AddTicks(9) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "CreatedOn", "IsDeleted", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 15, 31, 38, 181, DateTimeKind.Local).AddTicks(12), false, new DateTime(2025, 8, 5, 15, 31, 38, 181, DateTimeKind.Local).AddTicks(12) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "CreatedOn", "IsDeleted", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 15, 31, 38, 181, DateTimeKind.Local).AddTicks(14), false, new DateTime(2025, 8, 5, 15, 31, 38, 181, DateTimeKind.Local).AddTicks(15) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "CreatedOn", "IsDeleted", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 15, 31, 38, 181, DateTimeKind.Local).AddTicks(17), false, new DateTime(2025, 8, 5, 15, 31, 38, 181, DateTimeKind.Local).AddTicks(18) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "CreatedOn", "IsDeleted", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 15, 31, 38, 181, DateTimeKind.Local).AddTicks(20), false, new DateTime(2025, 8, 5, 15, 31, 38, 181, DateTimeKind.Local).AddTicks(20) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "CreatedOn", "IsDeleted", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 15, 31, 38, 181, DateTimeKind.Local).AddTicks(22), false, new DateTime(2025, 8, 5, 15, 31, 38, 181, DateTimeKind.Local).AddTicks(23) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "IsDeleted", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 15, 31, 37, 882, DateTimeKind.Local).AddTicks(4066), false, new DateTime(2025, 8, 5, 15, 31, 37, 882, DateTimeKind.Local).AddTicks(4068) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "IsDeleted", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 15, 31, 37, 882, DateTimeKind.Local).AddTicks(4070), false, new DateTime(2025, 8, 5, 15, 31, 37, 882, DateTimeKind.Local).AddTicks(4071) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "IsDeleted", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 15, 31, 37, 882, DateTimeKind.Local).AddTicks(4073), false, new DateTime(2025, 8, 5, 15, 31, 37, 882, DateTimeKind.Local).AddTicks(4073) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "IsDeleted", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 15, 31, 37, 882, DateTimeKind.Local).AddTicks(4075), false, new DateTime(2025, 8, 5, 15, 31, 37, 882, DateTimeKind.Local).AddTicks(4076) });

            migrationBuilder.UpdateData(
                table: "UserRoleMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 15, 31, 38, 176, DateTimeKind.Local).AddTicks(721), new DateTime(2025, 8, 5, 15, 31, 38, 176, DateTimeKind.Local).AddTicks(722) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "IsDeleted", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 8, 5, 15, 31, 38, 175, DateTimeKind.Local).AddTicks(8298), false, new DateTime(2025, 8, 5, 15, 31, 38, 175, DateTimeKind.Local).AddTicks(8325), "$2a$11$kVpD/kRHzSUhF0hF2GczquEuZc4XRNdpafdJb7mqwmwng/Hmj3PcS" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Roles");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Resumes");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "MasterCodes");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Jobs");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "InterviewSchedules");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "InterviewRounds");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "CoverLetters");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Applicants");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "ApplicantEvaluations");

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 11, 54, 24, 607, DateTimeKind.Local).AddTicks(1425), new DateTime(2025, 8, 5, 11, 54, 24, 607, DateTimeKind.Local).AddTicks(1429) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 11, 54, 24, 607, DateTimeKind.Local).AddTicks(1438), new DateTime(2025, 8, 5, 11, 54, 24, 607, DateTimeKind.Local).AddTicks(1440) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 11, 54, 24, 607, DateTimeKind.Local).AddTicks(1448), new DateTime(2025, 8, 5, 11, 54, 24, 607, DateTimeKind.Local).AddTicks(1450) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 11, 54, 24, 607, DateTimeKind.Local).AddTicks(1611), new DateTime(2025, 8, 5, 11, 54, 24, 607, DateTimeKind.Local).AddTicks(1613) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 11, 54, 24, 607, DateTimeKind.Local).AddTicks(1621), new DateTime(2025, 8, 5, 11, 54, 24, 607, DateTimeKind.Local).AddTicks(1623) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 11, 54, 24, 607, DateTimeKind.Local).AddTicks(1630), new DateTime(2025, 8, 5, 11, 54, 24, 607, DateTimeKind.Local).AddTicks(1641) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 11, 54, 24, 607, DateTimeKind.Local).AddTicks(1655), new DateTime(2025, 8, 5, 11, 54, 24, 607, DateTimeKind.Local).AddTicks(1657) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 11, 54, 24, 607, DateTimeKind.Local).AddTicks(1664), new DateTime(2025, 8, 5, 11, 54, 24, 607, DateTimeKind.Local).AddTicks(1666) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 11, 54, 24, 607, DateTimeKind.Local).AddTicks(1734), new DateTime(2025, 8, 5, 11, 54, 24, 607, DateTimeKind.Local).AddTicks(1737) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 11, 54, 24, 607, DateTimeKind.Local).AddTicks(1743), new DateTime(2025, 8, 5, 11, 54, 24, 607, DateTimeKind.Local).AddTicks(1745) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 11, 54, 24, 607, DateTimeKind.Local).AddTicks(1752), new DateTime(2025, 8, 5, 11, 54, 24, 607, DateTimeKind.Local).AddTicks(1754) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 11, 54, 24, 607, DateTimeKind.Local).AddTicks(1817), new DateTime(2025, 8, 5, 11, 54, 24, 607, DateTimeKind.Local).AddTicks(1819) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 11, 54, 24, 607, DateTimeKind.Local).AddTicks(1826), new DateTime(2025, 8, 5, 11, 54, 24, 607, DateTimeKind.Local).AddTicks(1828) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 11, 54, 24, 607, DateTimeKind.Local).AddTicks(1834), new DateTime(2025, 8, 5, 11, 54, 24, 607, DateTimeKind.Local).AddTicks(1836) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 11, 54, 24, 607, DateTimeKind.Local).AddTicks(1842), new DateTime(2025, 8, 5, 11, 54, 24, 607, DateTimeKind.Local).AddTicks(1846) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 11, 54, 24, 607, DateTimeKind.Local).AddTicks(1852), new DateTime(2025, 8, 5, 11, 54, 24, 607, DateTimeKind.Local).AddTicks(1854) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 11, 54, 24, 607, DateTimeKind.Local).AddTicks(1860), new DateTime(2025, 8, 5, 11, 54, 24, 607, DateTimeKind.Local).AddTicks(1862) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 11, 54, 23, 992, DateTimeKind.Local).AddTicks(8937), new DateTime(2025, 8, 5, 11, 54, 23, 992, DateTimeKind.Local).AddTicks(8943) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 11, 54, 23, 992, DateTimeKind.Local).AddTicks(8951), new DateTime(2025, 8, 5, 11, 54, 23, 992, DateTimeKind.Local).AddTicks(8952) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 11, 54, 23, 992, DateTimeKind.Local).AddTicks(8957), new DateTime(2025, 8, 5, 11, 54, 23, 992, DateTimeKind.Local).AddTicks(8958) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 11, 54, 23, 992, DateTimeKind.Local).AddTicks(8962), new DateTime(2025, 8, 5, 11, 54, 23, 992, DateTimeKind.Local).AddTicks(8963) });

            migrationBuilder.UpdateData(
                table: "UserRoleMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 11, 54, 24, 596, DateTimeKind.Local).AddTicks(9919), new DateTime(2025, 8, 5, 11, 54, 24, 596, DateTimeKind.Local).AddTicks(9922) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 8, 5, 11, 54, 24, 596, DateTimeKind.Local).AddTicks(8706), new DateTime(2025, 8, 5, 11, 54, 24, 596, DateTimeKind.Local).AddTicks(8715), "$2a$11$t3UjS1mkJfpGtNXsEgXKjuiFucivLVmXXGM3ebp4zB.7UYuq1I3WK" });
        }
    }
}
