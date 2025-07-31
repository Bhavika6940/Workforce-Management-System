using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobPortal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ApplicantMiddleNameNotNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "MiddleName",
                table: "Applicants",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 22, 47, 38, 143, DateTimeKind.Local).AddTicks(5955), new DateTime(2025, 7, 31, 22, 47, 38, 143, DateTimeKind.Local).AddTicks(5956) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 22, 47, 38, 143, DateTimeKind.Local).AddTicks(5962), new DateTime(2025, 7, 31, 22, 47, 38, 143, DateTimeKind.Local).AddTicks(5963) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 22, 47, 38, 143, DateTimeKind.Local).AddTicks(5967), new DateTime(2025, 7, 31, 22, 47, 38, 143, DateTimeKind.Local).AddTicks(5968) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 22, 47, 38, 143, DateTimeKind.Local).AddTicks(6029), new DateTime(2025, 7, 31, 22, 47, 38, 143, DateTimeKind.Local).AddTicks(6031) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 22, 47, 38, 143, DateTimeKind.Local).AddTicks(6035), new DateTime(2025, 7, 31, 22, 47, 38, 143, DateTimeKind.Local).AddTicks(6036) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 22, 47, 38, 143, DateTimeKind.Local).AddTicks(6039), new DateTime(2025, 7, 31, 22, 47, 38, 143, DateTimeKind.Local).AddTicks(6040) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 22, 47, 38, 143, DateTimeKind.Local).AddTicks(6044), new DateTime(2025, 7, 31, 22, 47, 38, 143, DateTimeKind.Local).AddTicks(6045) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 22, 47, 38, 143, DateTimeKind.Local).AddTicks(6048), new DateTime(2025, 7, 31, 22, 47, 38, 143, DateTimeKind.Local).AddTicks(6049) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 22, 47, 37, 813, DateTimeKind.Local).AddTicks(2137), new DateTime(2025, 7, 31, 22, 47, 37, 813, DateTimeKind.Local).AddTicks(2139) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 22, 47, 37, 813, DateTimeKind.Local).AddTicks(2145), new DateTime(2025, 7, 31, 22, 47, 37, 813, DateTimeKind.Local).AddTicks(2146) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 22, 47, 37, 813, DateTimeKind.Local).AddTicks(2150), new DateTime(2025, 7, 31, 22, 47, 37, 813, DateTimeKind.Local).AddTicks(2151) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 22, 47, 37, 813, DateTimeKind.Local).AddTicks(2155), new DateTime(2025, 7, 31, 22, 47, 37, 813, DateTimeKind.Local).AddTicks(2156) });

            migrationBuilder.UpdateData(
                table: "UserRoleMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 22, 47, 38, 137, DateTimeKind.Local).AddTicks(7906), new DateTime(2025, 7, 31, 22, 47, 38, 137, DateTimeKind.Local).AddTicks(7908) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 7, 31, 22, 47, 38, 137, DateTimeKind.Local).AddTicks(6836), new DateTime(2025, 7, 31, 22, 47, 38, 137, DateTimeKind.Local).AddTicks(6873), "$2a$11$Y.xyCOTimuy9IGi4P6s6O..f4oJq7WkRUvGHZ6UDb.7npqw4VR3yu" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "MiddleName",
                table: "Applicants",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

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
    }
}
