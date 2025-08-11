using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobPortal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedDataForRolePermissionMapping : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RolePermissionMapping_Permission_PermissionId",
                table: "RolePermissionMapping");

            migrationBuilder.DropForeignKey(
                name: "FK_RolePermissionMapping_Roles_RoleId",
                table: "RolePermissionMapping");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RolePermissionMapping",
                table: "RolePermissionMapping");

            migrationBuilder.DropIndex(
                name: "IX_RolePermissionMapping_RoleId",
                table: "RolePermissionMapping");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Permission",
                table: "Permission");

            migrationBuilder.RenameTable(
                name: "RolePermissionMapping",
                newName: "RolePermissionMappings");

            migrationBuilder.RenameTable(
                name: "Permission",
                newName: "Permissions");

            migrationBuilder.RenameIndex(
                name: "IX_RolePermissionMapping_PermissionId",
                table: "RolePermissionMappings",
                newName: "IX_RolePermissionMappings_PermissionId");

            migrationBuilder.AlterColumn<string>(
                name: "DisplayName",
                table: "Roles",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RolePermissionMappings",
                table: "RolePermissionMappings",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Permissions",
                table: "Permissions",
                column: "Id");

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 11, 21, 44, 17, 540, DateTimeKind.Local).AddTicks(8584), new DateTime(2025, 8, 11, 21, 44, 17, 540, DateTimeKind.Local).AddTicks(8585) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 11, 21, 44, 17, 540, DateTimeKind.Local).AddTicks(8592), new DateTime(2025, 8, 11, 21, 44, 17, 540, DateTimeKind.Local).AddTicks(8594) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 11, 21, 44, 17, 540, DateTimeKind.Local).AddTicks(8599), new DateTime(2025, 8, 11, 21, 44, 17, 540, DateTimeKind.Local).AddTicks(8601) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 11, 21, 44, 17, 540, DateTimeKind.Local).AddTicks(8703), new DateTime(2025, 8, 11, 21, 44, 17, 540, DateTimeKind.Local).AddTicks(8705) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 11, 21, 44, 17, 540, DateTimeKind.Local).AddTicks(8711), new DateTime(2025, 8, 11, 21, 44, 17, 540, DateTimeKind.Local).AddTicks(8712) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 11, 21, 44, 17, 540, DateTimeKind.Local).AddTicks(8717), new DateTime(2025, 8, 11, 21, 44, 17, 540, DateTimeKind.Local).AddTicks(8718) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 11, 21, 44, 17, 540, DateTimeKind.Local).AddTicks(8724), new DateTime(2025, 8, 11, 21, 44, 17, 540, DateTimeKind.Local).AddTicks(8726) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 11, 21, 44, 17, 540, DateTimeKind.Local).AddTicks(8731), new DateTime(2025, 8, 11, 21, 44, 17, 540, DateTimeKind.Local).AddTicks(8732) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 11, 21, 44, 17, 540, DateTimeKind.Local).AddTicks(8795), new DateTime(2025, 8, 11, 21, 44, 17, 540, DateTimeKind.Local).AddTicks(8797) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 11, 21, 44, 17, 540, DateTimeKind.Local).AddTicks(8802), new DateTime(2025, 8, 11, 21, 44, 17, 540, DateTimeKind.Local).AddTicks(8803) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 11, 21, 44, 17, 540, DateTimeKind.Local).AddTicks(8808), new DateTime(2025, 8, 11, 21, 44, 17, 540, DateTimeKind.Local).AddTicks(8809) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 11, 21, 44, 17, 540, DateTimeKind.Local).AddTicks(8865), new DateTime(2025, 8, 11, 21, 44, 17, 540, DateTimeKind.Local).AddTicks(8867) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 11, 21, 44, 17, 540, DateTimeKind.Local).AddTicks(8872), new DateTime(2025, 8, 11, 21, 44, 17, 540, DateTimeKind.Local).AddTicks(8873) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 11, 21, 44, 17, 540, DateTimeKind.Local).AddTicks(8878), new DateTime(2025, 8, 11, 21, 44, 17, 540, DateTimeKind.Local).AddTicks(8879) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 11, 21, 44, 17, 540, DateTimeKind.Local).AddTicks(8884), new DateTime(2025, 8, 11, 21, 44, 17, 540, DateTimeKind.Local).AddTicks(8885) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 11, 21, 44, 17, 540, DateTimeKind.Local).AddTicks(8890), new DateTime(2025, 8, 11, 21, 44, 17, 540, DateTimeKind.Local).AddTicks(8891) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 11, 21, 44, 17, 540, DateTimeKind.Local).AddTicks(8895), new DateTime(2025, 8, 11, 21, 44, 17, 540, DateTimeKind.Local).AddTicks(8897) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 11, 21, 44, 17, 179, DateTimeKind.Local).AddTicks(2506), new DateTime(2025, 8, 11, 21, 44, 17, 179, DateTimeKind.Local).AddTicks(2509) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 11, 21, 44, 17, 179, DateTimeKind.Local).AddTicks(2520), new DateTime(2025, 8, 11, 21, 44, 17, 179, DateTimeKind.Local).AddTicks(2523) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 11, 21, 44, 17, 179, DateTimeKind.Local).AddTicks(2530), new DateTime(2025, 8, 11, 21, 44, 17, 179, DateTimeKind.Local).AddTicks(2533) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 11, 21, 44, 17, 179, DateTimeKind.Local).AddTicks(2540), new DateTime(2025, 8, 11, 21, 44, 17, 179, DateTimeKind.Local).AddTicks(2542) });

            migrationBuilder.UpdateData(
                table: "UserRoleMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 11, 21, 44, 17, 524, DateTimeKind.Local).AddTicks(6791), new DateTime(2025, 8, 11, 21, 44, 17, 524, DateTimeKind.Local).AddTicks(6795) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 8, 11, 21, 44, 17, 524, DateTimeKind.Local).AddTicks(4644), new DateTime(2025, 8, 11, 21, 44, 17, 524, DateTimeKind.Local).AddTicks(4678), "$2a$11$awVUEc/BAiv6M0Mbg6ECGuK3lQoz47d6sxx6EX72BAT9yxbV9yTFa" });

            migrationBuilder.CreateIndex(
                name: "IX_RolePermissionMappings_RoleId_PermissionId",
                table: "RolePermissionMappings",
                columns: new[] { "RoleId", "PermissionId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_RolePermissionMappings_Permissions_PermissionId",
                table: "RolePermissionMappings",
                column: "PermissionId",
                principalTable: "Permissions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RolePermissionMappings_Roles_RoleId",
                table: "RolePermissionMappings",
                column: "RoleId",
                principalTable: "Roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RolePermissionMappings_Permissions_PermissionId",
                table: "RolePermissionMappings");

            migrationBuilder.DropForeignKey(
                name: "FK_RolePermissionMappings_Roles_RoleId",
                table: "RolePermissionMappings");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RolePermissionMappings",
                table: "RolePermissionMappings");

            migrationBuilder.DropIndex(
                name: "IX_RolePermissionMappings_RoleId_PermissionId",
                table: "RolePermissionMappings");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Permissions",
                table: "Permissions");

            migrationBuilder.RenameTable(
                name: "RolePermissionMappings",
                newName: "RolePermissionMapping");

            migrationBuilder.RenameTable(
                name: "Permissions",
                newName: "Permission");

            migrationBuilder.RenameIndex(
                name: "IX_RolePermissionMappings_PermissionId",
                table: "RolePermissionMapping",
                newName: "IX_RolePermissionMapping_PermissionId");

            migrationBuilder.AlterColumn<string>(
                name: "DisplayName",
                table: "Roles",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AddPrimaryKey(
                name: "PK_RolePermissionMapping",
                table: "RolePermissionMapping",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Permission",
                table: "Permission",
                column: "Id");

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 11, 16, 0, 47, 689, DateTimeKind.Local).AddTicks(839), new DateTime(2025, 8, 11, 16, 0, 47, 689, DateTimeKind.Local).AddTicks(840) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 11, 16, 0, 47, 689, DateTimeKind.Local).AddTicks(846), new DateTime(2025, 8, 11, 16, 0, 47, 689, DateTimeKind.Local).AddTicks(847) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 11, 16, 0, 47, 689, DateTimeKind.Local).AddTicks(851), new DateTime(2025, 8, 11, 16, 0, 47, 689, DateTimeKind.Local).AddTicks(852) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 11, 16, 0, 47, 689, DateTimeKind.Local).AddTicks(926), new DateTime(2025, 8, 11, 16, 0, 47, 689, DateTimeKind.Local).AddTicks(927) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 11, 16, 0, 47, 689, DateTimeKind.Local).AddTicks(932), new DateTime(2025, 8, 11, 16, 0, 47, 689, DateTimeKind.Local).AddTicks(933) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 11, 16, 0, 47, 689, DateTimeKind.Local).AddTicks(937), new DateTime(2025, 8, 11, 16, 0, 47, 689, DateTimeKind.Local).AddTicks(938) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 11, 16, 0, 47, 689, DateTimeKind.Local).AddTicks(942), new DateTime(2025, 8, 11, 16, 0, 47, 689, DateTimeKind.Local).AddTicks(943) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 11, 16, 0, 47, 689, DateTimeKind.Local).AddTicks(947), new DateTime(2025, 8, 11, 16, 0, 47, 689, DateTimeKind.Local).AddTicks(948) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 11, 16, 0, 47, 689, DateTimeKind.Local).AddTicks(1040), new DateTime(2025, 8, 11, 16, 0, 47, 689, DateTimeKind.Local).AddTicks(1041) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 11, 16, 0, 47, 689, DateTimeKind.Local).AddTicks(1046), new DateTime(2025, 8, 11, 16, 0, 47, 689, DateTimeKind.Local).AddTicks(1047) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 11, 16, 0, 47, 689, DateTimeKind.Local).AddTicks(1050), new DateTime(2025, 8, 11, 16, 0, 47, 689, DateTimeKind.Local).AddTicks(1051) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 11, 16, 0, 47, 689, DateTimeKind.Local).AddTicks(1097), new DateTime(2025, 8, 11, 16, 0, 47, 689, DateTimeKind.Local).AddTicks(1099) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 11, 16, 0, 47, 689, DateTimeKind.Local).AddTicks(1103), new DateTime(2025, 8, 11, 16, 0, 47, 689, DateTimeKind.Local).AddTicks(1104) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 11, 16, 0, 47, 689, DateTimeKind.Local).AddTicks(1108), new DateTime(2025, 8, 11, 16, 0, 47, 689, DateTimeKind.Local).AddTicks(1109) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 11, 16, 0, 47, 689, DateTimeKind.Local).AddTicks(1113), new DateTime(2025, 8, 11, 16, 0, 47, 689, DateTimeKind.Local).AddTicks(1114) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 11, 16, 0, 47, 689, DateTimeKind.Local).AddTicks(1118), new DateTime(2025, 8, 11, 16, 0, 47, 689, DateTimeKind.Local).AddTicks(1119) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 11, 16, 0, 47, 689, DateTimeKind.Local).AddTicks(1122), new DateTime(2025, 8, 11, 16, 0, 47, 689, DateTimeKind.Local).AddTicks(1123) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 11, 16, 0, 47, 391, DateTimeKind.Local).AddTicks(7060), new DateTime(2025, 8, 11, 16, 0, 47, 391, DateTimeKind.Local).AddTicks(7062) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 11, 16, 0, 47, 391, DateTimeKind.Local).AddTicks(7067), new DateTime(2025, 8, 11, 16, 0, 47, 391, DateTimeKind.Local).AddTicks(7069) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 11, 16, 0, 47, 391, DateTimeKind.Local).AddTicks(7073), new DateTime(2025, 8, 11, 16, 0, 47, 391, DateTimeKind.Local).AddTicks(7074) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 11, 16, 0, 47, 391, DateTimeKind.Local).AddTicks(7078), new DateTime(2025, 8, 11, 16, 0, 47, 391, DateTimeKind.Local).AddTicks(7079) });

            migrationBuilder.UpdateData(
                table: "UserRoleMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 11, 16, 0, 47, 679, DateTimeKind.Local).AddTicks(9267), new DateTime(2025, 8, 11, 16, 0, 47, 679, DateTimeKind.Local).AddTicks(9269) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 8, 11, 16, 0, 47, 679, DateTimeKind.Local).AddTicks(8143), new DateTime(2025, 8, 11, 16, 0, 47, 679, DateTimeKind.Local).AddTicks(8170), "$2a$11$pQL6CQrrt2HiYDc234UO3ON4btHWzhfNu.BxrsMexg4MYkdHewTTC" });

            migrationBuilder.CreateIndex(
                name: "IX_RolePermissionMapping_RoleId",
                table: "RolePermissionMapping",
                column: "RoleId");

            migrationBuilder.AddForeignKey(
                name: "FK_RolePermissionMapping_Permission_PermissionId",
                table: "RolePermissionMapping",
                column: "PermissionId",
                principalTable: "Permission",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RolePermissionMapping_Roles_RoleId",
                table: "RolePermissionMapping",
                column: "RoleId",
                principalTable: "Roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
