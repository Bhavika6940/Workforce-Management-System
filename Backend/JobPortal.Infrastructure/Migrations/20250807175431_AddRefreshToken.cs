using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobPortal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddRefreshToken : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RefreshTokens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Token = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RevokedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    DeviceInfo = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshTokens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RefreshTokens_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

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

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_UserId",
                table: "RefreshTokens",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RefreshTokens");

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
    }
}
