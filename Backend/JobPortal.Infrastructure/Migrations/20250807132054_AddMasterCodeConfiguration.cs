using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobPortal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMasterCodeConfiguration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "DisplayName",
                table: "MasterCodes",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "CodeType",
                table: "MasterCodes",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 7, 18, 50, 54, 156, DateTimeKind.Local).AddTicks(3369), new DateTime(2025, 8, 7, 18, 50, 54, 156, DateTimeKind.Local).AddTicks(3370) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 7, 18, 50, 54, 156, DateTimeKind.Local).AddTicks(3373), new DateTime(2025, 8, 7, 18, 50, 54, 156, DateTimeKind.Local).AddTicks(3373) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 7, 18, 50, 54, 156, DateTimeKind.Local).AddTicks(3376), new DateTime(2025, 8, 7, 18, 50, 54, 156, DateTimeKind.Local).AddTicks(3376) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 7, 18, 50, 54, 156, DateTimeKind.Local).AddTicks(3417), new DateTime(2025, 8, 7, 18, 50, 54, 156, DateTimeKind.Local).AddTicks(3417) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 7, 18, 50, 54, 156, DateTimeKind.Local).AddTicks(3420), new DateTime(2025, 8, 7, 18, 50, 54, 156, DateTimeKind.Local).AddTicks(3420) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 7, 18, 50, 54, 156, DateTimeKind.Local).AddTicks(3422), new DateTime(2025, 8, 7, 18, 50, 54, 156, DateTimeKind.Local).AddTicks(3423) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 7, 18, 50, 54, 156, DateTimeKind.Local).AddTicks(3425), new DateTime(2025, 8, 7, 18, 50, 54, 156, DateTimeKind.Local).AddTicks(3426) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 7, 18, 50, 54, 156, DateTimeKind.Local).AddTicks(3428), new DateTime(2025, 8, 7, 18, 50, 54, 156, DateTimeKind.Local).AddTicks(3428) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 7, 18, 50, 54, 156, DateTimeKind.Local).AddTicks(3456), new DateTime(2025, 8, 7, 18, 50, 54, 156, DateTimeKind.Local).AddTicks(3457) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 7, 18, 50, 54, 156, DateTimeKind.Local).AddTicks(3459), new DateTime(2025, 8, 7, 18, 50, 54, 156, DateTimeKind.Local).AddTicks(3459) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 7, 18, 50, 54, 156, DateTimeKind.Local).AddTicks(3462), new DateTime(2025, 8, 7, 18, 50, 54, 156, DateTimeKind.Local).AddTicks(3462) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 7, 18, 50, 54, 156, DateTimeKind.Local).AddTicks(3483), new DateTime(2025, 8, 7, 18, 50, 54, 156, DateTimeKind.Local).AddTicks(3483) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 7, 18, 50, 54, 156, DateTimeKind.Local).AddTicks(3485), new DateTime(2025, 8, 7, 18, 50, 54, 156, DateTimeKind.Local).AddTicks(3486) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 7, 18, 50, 54, 156, DateTimeKind.Local).AddTicks(3488), new DateTime(2025, 8, 7, 18, 50, 54, 156, DateTimeKind.Local).AddTicks(3489) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 7, 18, 50, 54, 156, DateTimeKind.Local).AddTicks(3491), new DateTime(2025, 8, 7, 18, 50, 54, 156, DateTimeKind.Local).AddTicks(3491) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 7, 18, 50, 54, 156, DateTimeKind.Local).AddTicks(3493), new DateTime(2025, 8, 7, 18, 50, 54, 156, DateTimeKind.Local).AddTicks(3494) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 7, 18, 50, 54, 156, DateTimeKind.Local).AddTicks(3496), new DateTime(2025, 8, 7, 18, 50, 54, 156, DateTimeKind.Local).AddTicks(3496) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 7, 18, 50, 54, 15, DateTimeKind.Local).AddTicks(4559), new DateTime(2025, 8, 7, 18, 50, 54, 15, DateTimeKind.Local).AddTicks(4560) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 7, 18, 50, 54, 15, DateTimeKind.Local).AddTicks(4562), new DateTime(2025, 8, 7, 18, 50, 54, 15, DateTimeKind.Local).AddTicks(4563) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 7, 18, 50, 54, 15, DateTimeKind.Local).AddTicks(4565), new DateTime(2025, 8, 7, 18, 50, 54, 15, DateTimeKind.Local).AddTicks(4565) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 7, 18, 50, 54, 15, DateTimeKind.Local).AddTicks(4567), new DateTime(2025, 8, 7, 18, 50, 54, 15, DateTimeKind.Local).AddTicks(4568) });

            migrationBuilder.UpdateData(
                table: "UserRoleMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 7, 18, 50, 54, 148, DateTimeKind.Local).AddTicks(5729), new DateTime(2025, 8, 7, 18, 50, 54, 148, DateTimeKind.Local).AddTicks(5730) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 8, 7, 18, 50, 54, 148, DateTimeKind.Local).AddTicks(5163), new DateTime(2025, 8, 7, 18, 50, 54, 148, DateTimeKind.Local).AddTicks(5187), "$2a$11$.whC98oYwvxhuHpuX/gR1epC2WxG83ztZIR9LKRE2XIjBKiciyp9C" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "DisplayName",
                table: "MasterCodes",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "CodeType",
                table: "MasterCodes",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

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
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 6, 11, 28, 49, 231, DateTimeKind.Local).AddTicks(896), new DateTime(2025, 8, 6, 11, 28, 49, 231, DateTimeKind.Local).AddTicks(898) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 8, 6, 11, 28, 49, 230, DateTimeKind.Local).AddTicks(9985), new DateTime(2025, 8, 6, 11, 28, 49, 231, DateTimeKind.Local).AddTicks(14), "$2a$11$jq5MYOhedbFOVIhtegCv0e1G19JsVSxX2Mh9D8T3qCjs4aVbNU6Vu" });
        }
    }
}
