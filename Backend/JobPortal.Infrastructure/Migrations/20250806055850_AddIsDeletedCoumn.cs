using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobPortal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddIsDeletedCoumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "UserRoleMappings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "JobStatusMapping",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "ApplicantResumeMappings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "ApplicantJobMappings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "ApplicantCoverLetterMappings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 6, 11, 28, 49, 237, DateTimeKind.Local).AddTicks(4113), new DateTime(2025, 8, 6, 11, 28, 49, 237, DateTimeKind.Local).AddTicks(4115) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 6, 11, 28, 49, 237, DateTimeKind.Local).AddTicks(4120), new DateTime(2025, 8, 6, 11, 28, 49, 237, DateTimeKind.Local).AddTicks(4121) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 6, 11, 28, 49, 237, DateTimeKind.Local).AddTicks(4124), new DateTime(2025, 8, 6, 11, 28, 49, 237, DateTimeKind.Local).AddTicks(4125) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 6, 11, 28, 49, 237, DateTimeKind.Local).AddTicks(4190), new DateTime(2025, 8, 6, 11, 28, 49, 237, DateTimeKind.Local).AddTicks(4190) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 6, 11, 28, 49, 237, DateTimeKind.Local).AddTicks(4194), new DateTime(2025, 8, 6, 11, 28, 49, 237, DateTimeKind.Local).AddTicks(4195) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 6, 11, 28, 49, 237, DateTimeKind.Local).AddTicks(4198), new DateTime(2025, 8, 6, 11, 28, 49, 237, DateTimeKind.Local).AddTicks(4198) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 6, 11, 28, 49, 237, DateTimeKind.Local).AddTicks(4202), new DateTime(2025, 8, 6, 11, 28, 49, 237, DateTimeKind.Local).AddTicks(4203) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 6, 11, 28, 49, 237, DateTimeKind.Local).AddTicks(4206), new DateTime(2025, 8, 6, 11, 28, 49, 237, DateTimeKind.Local).AddTicks(4207) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 6, 11, 28, 49, 237, DateTimeKind.Local).AddTicks(4248), new DateTime(2025, 8, 6, 11, 28, 49, 237, DateTimeKind.Local).AddTicks(4248) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 6, 11, 28, 49, 237, DateTimeKind.Local).AddTicks(4252), new DateTime(2025, 8, 6, 11, 28, 49, 237, DateTimeKind.Local).AddTicks(4252) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 6, 11, 28, 49, 237, DateTimeKind.Local).AddTicks(4256), new DateTime(2025, 8, 6, 11, 28, 49, 237, DateTimeKind.Local).AddTicks(4257) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 6, 11, 28, 49, 237, DateTimeKind.Local).AddTicks(4294), new DateTime(2025, 8, 6, 11, 28, 49, 237, DateTimeKind.Local).AddTicks(4295) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 6, 11, 28, 49, 237, DateTimeKind.Local).AddTicks(4299), new DateTime(2025, 8, 6, 11, 28, 49, 237, DateTimeKind.Local).AddTicks(4299) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 6, 11, 28, 49, 237, DateTimeKind.Local).AddTicks(4302), new DateTime(2025, 8, 6, 11, 28, 49, 237, DateTimeKind.Local).AddTicks(4303) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 6, 11, 28, 49, 237, DateTimeKind.Local).AddTicks(4306), new DateTime(2025, 8, 6, 11, 28, 49, 237, DateTimeKind.Local).AddTicks(4307) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 6, 11, 28, 49, 237, DateTimeKind.Local).AddTicks(4310), new DateTime(2025, 8, 6, 11, 28, 49, 237, DateTimeKind.Local).AddTicks(4310) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 6, 11, 28, 49, 237, DateTimeKind.Local).AddTicks(4313), new DateTime(2025, 8, 6, 11, 28, 49, 237, DateTimeKind.Local).AddTicks(4314) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 6, 11, 28, 49, 75, DateTimeKind.Local).AddTicks(5950), new DateTime(2025, 8, 6, 11, 28, 49, 75, DateTimeKind.Local).AddTicks(5953) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 6, 11, 28, 49, 75, DateTimeKind.Local).AddTicks(5957), new DateTime(2025, 8, 6, 11, 28, 49, 75, DateTimeKind.Local).AddTicks(5958) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 6, 11, 28, 49, 75, DateTimeKind.Local).AddTicks(5961), new DateTime(2025, 8, 6, 11, 28, 49, 75, DateTimeKind.Local).AddTicks(5962) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 6, 11, 28, 49, 75, DateTimeKind.Local).AddTicks(5965), new DateTime(2025, 8, 6, 11, 28, 49, 75, DateTimeKind.Local).AddTicks(5966) });

            migrationBuilder.UpdateData(
                table: "UserRoleMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "IsDeleted", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 6, 11, 28, 49, 231, DateTimeKind.Local).AddTicks(896), false, new DateTime(2025, 8, 6, 11, 28, 49, 231, DateTimeKind.Local).AddTicks(898) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 8, 6, 11, 28, 49, 230, DateTimeKind.Local).AddTicks(9985), new DateTime(2025, 8, 6, 11, 28, 49, 231, DateTimeKind.Local).AddTicks(14), "$2a$11$jq5MYOhedbFOVIhtegCv0e1G19JsVSxX2Mh9D8T3qCjs4aVbNU6Vu" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "UserRoleMappings");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "JobStatusMapping");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "ApplicantResumeMappings");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "ApplicantJobMappings");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "ApplicantCoverLetterMappings");

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 15, 31, 38, 180, DateTimeKind.Local).AddTicks(9838), new DateTime(2025, 8, 5, 15, 31, 38, 180, DateTimeKind.Local).AddTicks(9838) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 15, 31, 38, 180, DateTimeKind.Local).AddTicks(9842), new DateTime(2025, 8, 5, 15, 31, 38, 180, DateTimeKind.Local).AddTicks(9843) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 15, 31, 38, 180, DateTimeKind.Local).AddTicks(9845), new DateTime(2025, 8, 5, 15, 31, 38, 180, DateTimeKind.Local).AddTicks(9846) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 15, 31, 38, 180, DateTimeKind.Local).AddTicks(9908), new DateTime(2025, 8, 5, 15, 31, 38, 180, DateTimeKind.Local).AddTicks(9908) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 15, 31, 38, 180, DateTimeKind.Local).AddTicks(9911), new DateTime(2025, 8, 5, 15, 31, 38, 180, DateTimeKind.Local).AddTicks(9911) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 15, 31, 38, 180, DateTimeKind.Local).AddTicks(9914), new DateTime(2025, 8, 5, 15, 31, 38, 180, DateTimeKind.Local).AddTicks(9932) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 15, 31, 38, 180, DateTimeKind.Local).AddTicks(9947), new DateTime(2025, 8, 5, 15, 31, 38, 180, DateTimeKind.Local).AddTicks(9947) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 15, 31, 38, 180, DateTimeKind.Local).AddTicks(9950), new DateTime(2025, 8, 5, 15, 31, 38, 180, DateTimeKind.Local).AddTicks(9950) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 15, 31, 38, 180, DateTimeKind.Local).AddTicks(9978), new DateTime(2025, 8, 5, 15, 31, 38, 180, DateTimeKind.Local).AddTicks(9979) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 15, 31, 38, 180, DateTimeKind.Local).AddTicks(9981), new DateTime(2025, 8, 5, 15, 31, 38, 180, DateTimeKind.Local).AddTicks(9982) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 15, 31, 38, 180, DateTimeKind.Local).AddTicks(9984), new DateTime(2025, 8, 5, 15, 31, 38, 180, DateTimeKind.Local).AddTicks(9984) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 15, 31, 38, 181, DateTimeKind.Local).AddTicks(8), new DateTime(2025, 8, 5, 15, 31, 38, 181, DateTimeKind.Local).AddTicks(9) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 15, 31, 38, 181, DateTimeKind.Local).AddTicks(12), new DateTime(2025, 8, 5, 15, 31, 38, 181, DateTimeKind.Local).AddTicks(12) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 15, 31, 38, 181, DateTimeKind.Local).AddTicks(14), new DateTime(2025, 8, 5, 15, 31, 38, 181, DateTimeKind.Local).AddTicks(15) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 15, 31, 38, 181, DateTimeKind.Local).AddTicks(17), new DateTime(2025, 8, 5, 15, 31, 38, 181, DateTimeKind.Local).AddTicks(18) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 15, 31, 38, 181, DateTimeKind.Local).AddTicks(20), new DateTime(2025, 8, 5, 15, 31, 38, 181, DateTimeKind.Local).AddTicks(20) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 15, 31, 38, 181, DateTimeKind.Local).AddTicks(22), new DateTime(2025, 8, 5, 15, 31, 38, 181, DateTimeKind.Local).AddTicks(23) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 15, 31, 37, 882, DateTimeKind.Local).AddTicks(4066), new DateTime(2025, 8, 5, 15, 31, 37, 882, DateTimeKind.Local).AddTicks(4068) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 15, 31, 37, 882, DateTimeKind.Local).AddTicks(4070), new DateTime(2025, 8, 5, 15, 31, 37, 882, DateTimeKind.Local).AddTicks(4071) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 15, 31, 37, 882, DateTimeKind.Local).AddTicks(4073), new DateTime(2025, 8, 5, 15, 31, 37, 882, DateTimeKind.Local).AddTicks(4073) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 5, 15, 31, 37, 882, DateTimeKind.Local).AddTicks(4075), new DateTime(2025, 8, 5, 15, 31, 37, 882, DateTimeKind.Local).AddTicks(4076) });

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
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 8, 5, 15, 31, 38, 175, DateTimeKind.Local).AddTicks(8298), new DateTime(2025, 8, 5, 15, 31, 38, 175, DateTimeKind.Local).AddTicks(8325), "$2a$11$kVpD/kRHzSUhF0hF2GczquEuZc4XRNdpafdJb7mqwmwng/Hmj3PcS" });
        }
    }
}
