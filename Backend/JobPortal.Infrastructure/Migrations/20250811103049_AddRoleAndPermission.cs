using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobPortal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddRoleAndPermission : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DisplayName",
                table: "Roles",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "Permission",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permission", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RolePermissionMapping",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    PermissionId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RolePermissionMapping", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RolePermissionMapping_Permission_PermissionId",
                        column: x => x.PermissionId,
                        principalTable: "Permission",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RolePermissionMapping_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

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
                columns: new[] { "CreatedOn", "DisplayName", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 11, 16, 0, 47, 391, DateTimeKind.Local).AddTicks(7060), "Admin", new DateTime(2025, 8, 11, 16, 0, 47, 391, DateTimeKind.Local).AddTicks(7062) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "DisplayName", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 11, 16, 0, 47, 391, DateTimeKind.Local).AddTicks(7067), "HR Manager", new DateTime(2025, 8, 11, 16, 0, 47, 391, DateTimeKind.Local).AddTicks(7069) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "DisplayName", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 11, 16, 0, 47, 391, DateTimeKind.Local).AddTicks(7073), "Hiring Manager", new DateTime(2025, 8, 11, 16, 0, 47, 391, DateTimeKind.Local).AddTicks(7074) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "DisplayName", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 11, 16, 0, 47, 391, DateTimeKind.Local).AddTicks(7078), "Interviewer", new DateTime(2025, 8, 11, 16, 0, 47, 391, DateTimeKind.Local).AddTicks(7079) });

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
                name: "IX_RolePermissionMapping_PermissionId",
                table: "RolePermissionMapping",
                column: "PermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_RolePermissionMapping_RoleId",
                table: "RolePermissionMapping",
                column: "RoleId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RolePermissionMapping");

            migrationBuilder.DropTable(
                name: "Permission");

            migrationBuilder.DropColumn(
                name: "DisplayName",
                table: "Roles");

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 7, 23, 24, 30, 278, DateTimeKind.Local).AddTicks(2939), new DateTime(2025, 8, 7, 23, 24, 30, 278, DateTimeKind.Local).AddTicks(2940) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 7, 23, 24, 30, 278, DateTimeKind.Local).AddTicks(2947), new DateTime(2025, 8, 7, 23, 24, 30, 278, DateTimeKind.Local).AddTicks(2948) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 7, 23, 24, 30, 278, DateTimeKind.Local).AddTicks(2952), new DateTime(2025, 8, 7, 23, 24, 30, 278, DateTimeKind.Local).AddTicks(2953) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 7, 23, 24, 30, 278, DateTimeKind.Local).AddTicks(3043), new DateTime(2025, 8, 7, 23, 24, 30, 278, DateTimeKind.Local).AddTicks(3044) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 7, 23, 24, 30, 278, DateTimeKind.Local).AddTicks(3048), new DateTime(2025, 8, 7, 23, 24, 30, 278, DateTimeKind.Local).AddTicks(3049) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 7, 23, 24, 30, 278, DateTimeKind.Local).AddTicks(3053), new DateTime(2025, 8, 7, 23, 24, 30, 278, DateTimeKind.Local).AddTicks(3058) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 7, 23, 24, 30, 278, DateTimeKind.Local).AddTicks(3072), new DateTime(2025, 8, 7, 23, 24, 30, 278, DateTimeKind.Local).AddTicks(3073) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 7, 23, 24, 30, 278, DateTimeKind.Local).AddTicks(3077), new DateTime(2025, 8, 7, 23, 24, 30, 278, DateTimeKind.Local).AddTicks(3078) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 7, 23, 24, 30, 278, DateTimeKind.Local).AddTicks(3116), new DateTime(2025, 8, 7, 23, 24, 30, 278, DateTimeKind.Local).AddTicks(3117) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 7, 23, 24, 30, 278, DateTimeKind.Local).AddTicks(3121), new DateTime(2025, 8, 7, 23, 24, 30, 278, DateTimeKind.Local).AddTicks(3122) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 7, 23, 24, 30, 278, DateTimeKind.Local).AddTicks(3126), new DateTime(2025, 8, 7, 23, 24, 30, 278, DateTimeKind.Local).AddTicks(3127) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 7, 23, 24, 30, 278, DateTimeKind.Local).AddTicks(3160), new DateTime(2025, 8, 7, 23, 24, 30, 278, DateTimeKind.Local).AddTicks(3161) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 7, 23, 24, 30, 278, DateTimeKind.Local).AddTicks(3165), new DateTime(2025, 8, 7, 23, 24, 30, 278, DateTimeKind.Local).AddTicks(3166) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 7, 23, 24, 30, 278, DateTimeKind.Local).AddTicks(3170), new DateTime(2025, 8, 7, 23, 24, 30, 278, DateTimeKind.Local).AddTicks(3171) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 7, 23, 24, 30, 278, DateTimeKind.Local).AddTicks(3175), new DateTime(2025, 8, 7, 23, 24, 30, 278, DateTimeKind.Local).AddTicks(3176) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 7, 23, 24, 30, 278, DateTimeKind.Local).AddTicks(3179), new DateTime(2025, 8, 7, 23, 24, 30, 278, DateTimeKind.Local).AddTicks(3180) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 7, 23, 24, 30, 278, DateTimeKind.Local).AddTicks(3184), new DateTime(2025, 8, 7, 23, 24, 30, 278, DateTimeKind.Local).AddTicks(3185) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 7, 23, 24, 29, 800, DateTimeKind.Local).AddTicks(3771), new DateTime(2025, 8, 7, 23, 24, 29, 800, DateTimeKind.Local).AddTicks(3773) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 7, 23, 24, 29, 800, DateTimeKind.Local).AddTicks(3777), new DateTime(2025, 8, 7, 23, 24, 29, 800, DateTimeKind.Local).AddTicks(3778) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 7, 23, 24, 29, 800, DateTimeKind.Local).AddTicks(3782), new DateTime(2025, 8, 7, 23, 24, 29, 800, DateTimeKind.Local).AddTicks(3783) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 7, 23, 24, 29, 800, DateTimeKind.Local).AddTicks(3786), new DateTime(2025, 8, 7, 23, 24, 29, 800, DateTimeKind.Local).AddTicks(3786) });

            migrationBuilder.UpdateData(
                table: "UserRoleMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 7, 23, 24, 30, 269, DateTimeKind.Local).AddTicks(9401), new DateTime(2025, 8, 7, 23, 24, 30, 269, DateTimeKind.Local).AddTicks(9404) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 8, 7, 23, 24, 30, 269, DateTimeKind.Local).AddTicks(8265), new DateTime(2025, 8, 7, 23, 24, 30, 269, DateTimeKind.Local).AddTicks(8273), "$2a$11$tIREgpbg0YI/LrmiCV1zDuDIV2RP2rOcqCh7fPWujbusEJLGhyKRS" });
        }
    }
}
