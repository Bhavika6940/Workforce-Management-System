using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobPortal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ResumeContentTypeLengthIncreased : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "ContentType",
                table: "Resumes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 19, 11, 19, 355, DateTimeKind.Local).AddTicks(8391), new DateTime(2025, 7, 31, 19, 11, 19, 355, DateTimeKind.Local).AddTicks(8393) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 19, 11, 19, 355, DateTimeKind.Local).AddTicks(8400), new DateTime(2025, 7, 31, 19, 11, 19, 355, DateTimeKind.Local).AddTicks(8402) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 19, 11, 19, 355, DateTimeKind.Local).AddTicks(8408), new DateTime(2025, 7, 31, 19, 11, 19, 355, DateTimeKind.Local).AddTicks(8409) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 19, 11, 19, 355, DateTimeKind.Local).AddTicks(8496), new DateTime(2025, 7, 31, 19, 11, 19, 355, DateTimeKind.Local).AddTicks(8498) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 19, 11, 19, 355, DateTimeKind.Local).AddTicks(8503), new DateTime(2025, 7, 31, 19, 11, 19, 355, DateTimeKind.Local).AddTicks(8505) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 19, 11, 19, 355, DateTimeKind.Local).AddTicks(8511), new DateTime(2025, 7, 31, 19, 11, 19, 355, DateTimeKind.Local).AddTicks(8512) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 19, 11, 19, 355, DateTimeKind.Local).AddTicks(8517), new DateTime(2025, 7, 31, 19, 11, 19, 355, DateTimeKind.Local).AddTicks(8519) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 19, 11, 19, 355, DateTimeKind.Local).AddTicks(8524), new DateTime(2025, 7, 31, 19, 11, 19, 355, DateTimeKind.Local).AddTicks(8526) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 19, 11, 19, 7, DateTimeKind.Local).AddTicks(8585), new DateTime(2025, 7, 31, 19, 11, 19, 7, DateTimeKind.Local).AddTicks(8587) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 19, 11, 19, 7, DateTimeKind.Local).AddTicks(8593), new DateTime(2025, 7, 31, 19, 11, 19, 7, DateTimeKind.Local).AddTicks(8595) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 19, 11, 19, 7, DateTimeKind.Local).AddTicks(8599), new DateTime(2025, 7, 31, 19, 11, 19, 7, DateTimeKind.Local).AddTicks(8600) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 19, 11, 19, 7, DateTimeKind.Local).AddTicks(8604), new DateTime(2025, 7, 31, 19, 11, 19, 7, DateTimeKind.Local).AddTicks(8606) });

            migrationBuilder.UpdateData(
                table: "UserRoleMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 19, 11, 19, 347, DateTimeKind.Local).AddTicks(259), new DateTime(2025, 7, 31, 19, 11, 19, 347, DateTimeKind.Local).AddTicks(262) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 7, 31, 19, 11, 19, 346, DateTimeKind.Local).AddTicks(9043), new DateTime(2025, 7, 31, 19, 11, 19, 346, DateTimeKind.Local).AddTicks(9073), "$2a$11$RtcOr3mEsdUvGfY.x9Goiu2geVtbcXy3NAdk0MBx7CyeeH.KnENkm" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "ContentType",
                table: "Resumes",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 21, 34, 40, 250, DateTimeKind.Local).AddTicks(4436), new DateTime(2025, 7, 30, 21, 34, 40, 250, DateTimeKind.Local).AddTicks(4443) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 21, 34, 40, 250, DateTimeKind.Local).AddTicks(4452), new DateTime(2025, 7, 30, 21, 34, 40, 250, DateTimeKind.Local).AddTicks(4454) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 21, 34, 40, 250, DateTimeKind.Local).AddTicks(4461), new DateTime(2025, 7, 30, 21, 34, 40, 250, DateTimeKind.Local).AddTicks(4462) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 21, 34, 40, 250, DateTimeKind.Local).AddTicks(4569), new DateTime(2025, 7, 30, 21, 34, 40, 250, DateTimeKind.Local).AddTicks(4571) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 21, 34, 40, 250, DateTimeKind.Local).AddTicks(4580), new DateTime(2025, 7, 30, 21, 34, 40, 250, DateTimeKind.Local).AddTicks(4582) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 21, 34, 40, 250, DateTimeKind.Local).AddTicks(4590), new DateTime(2025, 7, 30, 21, 34, 40, 250, DateTimeKind.Local).AddTicks(4603) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 21, 34, 40, 250, DateTimeKind.Local).AddTicks(4620), new DateTime(2025, 7, 30, 21, 34, 40, 250, DateTimeKind.Local).AddTicks(4623) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 21, 34, 40, 250, DateTimeKind.Local).AddTicks(4630), new DateTime(2025, 7, 30, 21, 34, 40, 250, DateTimeKind.Local).AddTicks(4632) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 21, 34, 39, 865, DateTimeKind.Local).AddTicks(322), new DateTime(2025, 7, 30, 21, 34, 39, 865, DateTimeKind.Local).AddTicks(326) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 21, 34, 39, 865, DateTimeKind.Local).AddTicks(340), new DateTime(2025, 7, 30, 21, 34, 39, 865, DateTimeKind.Local).AddTicks(343) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 21, 34, 39, 865, DateTimeKind.Local).AddTicks(350), new DateTime(2025, 7, 30, 21, 34, 39, 865, DateTimeKind.Local).AddTicks(352) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 21, 34, 39, 865, DateTimeKind.Local).AddTicks(358), new DateTime(2025, 7, 30, 21, 34, 39, 865, DateTimeKind.Local).AddTicks(360) });

            migrationBuilder.UpdateData(
                table: "UserRoleMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 21, 34, 40, 241, DateTimeKind.Local).AddTicks(779), new DateTime(2025, 7, 30, 21, 34, 40, 241, DateTimeKind.Local).AddTicks(783) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 7, 30, 21, 34, 40, 240, DateTimeKind.Local).AddTicks(9495), new DateTime(2025, 7, 30, 21, 34, 40, 240, DateTimeKind.Local).AddTicks(9505), "$2a$11$LCFt99Uiil..tq4LypKFNeML3Q.kjAmKl7JIdpwrnj9EpJi2x.YDC" });
        }
    }
}
