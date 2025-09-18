using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobPortal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class PasswordResetToken : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateSequence<int>(
                name: "PasswordResetTokenSeq",
                schema: "dbo");

            migrationBuilder.CreateTable(
                name: "PasswordResetToken",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, defaultValueSql: "NEXT VALUE FOR dbo.PasswordResetTokenSeq"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Token = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Expiry = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsUsed = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PasswordResetToken", x => x.Id);
                });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3705), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3706) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3708), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3709) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3711), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3711) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3739), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3740) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3742), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3743) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3745), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3746) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3748), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3748) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3750), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3751) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3777), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3778) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3780), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3781) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3783), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3783) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3809), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3810) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3813), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3813) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3815), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3816) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3818), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3819) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3821), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3821) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3824), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3824) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3876), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3877) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3880), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3881) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3883), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3883) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3885), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3886) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3888), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3889) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3891), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3891) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3894), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3894) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3897), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3898) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3900), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3901) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3227), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3228) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3231), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3231) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3233), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3234) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3236), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3236) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3238), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3239) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3269), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3269) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3271), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3272) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3274), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3274) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3276), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3277) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3279), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3280) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3282), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3282) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3427), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3427) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3430), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3430) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3432), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3433) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3435), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3435) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3437), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3438) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3440), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3441) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3443), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3443) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3473), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3474) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3476), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3476) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3479), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3479) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3481), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3482) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3484), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3484) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3486), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3487) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3513), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3513) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3516), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3516) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3518), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3519) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3528), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3529) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3531), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3532) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3534), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3535) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3559), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3560) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3578), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3579) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3581), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3582) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3584), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3584) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3586), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3587) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3610), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3610) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3613), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3613) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3615), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3616) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3618), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3619) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3621), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3621) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3645), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3646) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3648), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3649) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3651), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3652) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3654), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3654) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3656), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3657) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3963), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3964) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3966), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3967) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3969), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3969) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3971), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3971) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3973), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3974) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3975), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3976) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3978), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3978) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3980), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3981) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3983), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3983) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3985), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3986) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3987), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3988) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3990), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3990) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3992), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3993) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3995), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3995) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3997), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3997) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2677), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2678) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2680), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2686) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2699), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2700) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2702), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2702) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2705), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2706) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2780), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2781) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2783), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2783) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2785), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2786) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2787), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2788) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2790), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2790) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2792), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2792) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2821), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2821) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2823), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2824) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2826), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2826) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2828), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2829) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2830), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2831) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2833), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2833) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2835), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2836) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2881), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2882) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2884), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2885) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2886), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2887) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2889), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2889) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2891), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2892) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2894), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2895) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2958), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2959) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2961), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2961) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2963), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2964) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2965), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2966) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2968), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2968) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2970), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2971) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3023), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3023) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3046), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3047) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3049), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3049) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3051), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3052) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3053), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3054) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3114), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3115) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3117), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3117) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3119), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3119) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3121), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3122) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3123), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3124) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3152), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3153) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3154), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3155) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3157), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3157) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3159), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3160) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3161), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3162) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3185), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3186) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3188), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3188) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3190), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(3191) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2589), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2590) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2593), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2593) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2595), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2596) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2598), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2599) });

            migrationBuilder.UpdateData(
                table: "UserRoleMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2520), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(2521) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(1583), new DateTime(2025, 9, 18, 17, 53, 4, 410, DateTimeKind.Local).AddTicks(1588), "$2a$11$CFfw2R4eHAdvnVX2qcn8QeVOxPXV.qKV0drIdhgP0CANZ5aG9BkQC" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PasswordResetToken");

            migrationBuilder.DropSequence(
                name: "PasswordResetTokenSeq",
                schema: "dbo");

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3233), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3234) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3236), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3236) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3238), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3238) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3259), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3259) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3261), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3262) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3263), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3264) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3266), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3266) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3268), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3268) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3284), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3285) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3287), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3287) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3289), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3289) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3305), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3305) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3307), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3308) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3309), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3310) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3312), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3312) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3314), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3314) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3316), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3316) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3351), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3352) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3354), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3354) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3356), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3356) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3358), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3359) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3361), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3361) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3363), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3363) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3365), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3366) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3367), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3368) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3370), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3370) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2887), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2887) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2890), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2890) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2892), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2892) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2894), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2894) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2896), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2896) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2918), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2919) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2920), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2921) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2923), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2923) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2925), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2925) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2927), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2927) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2929), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2929) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3019), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3020) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3021), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3022) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3023), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3024) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3026), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3026) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3028), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3028) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3030), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3030) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3032), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3032) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3053), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3054) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3056), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3056) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3058), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3058) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3060), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3060) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3062), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3062) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3064), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3064) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3085), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3086) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3088), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3088) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3090), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3090) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3092), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3093) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3094), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3095) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3096), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3097) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3115), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3116) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3131), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3131) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3133), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3133) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3135), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3136) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3137), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3138) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3162), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3163) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3164), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3165) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3166), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3167) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3168), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3169) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3170), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3171) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3187), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3188) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3190), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3190) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3192), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3192) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3194), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3194) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3196), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3196) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3411), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3413) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3414), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3415) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3416), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3416) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3418), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3418) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3420), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3420) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3422), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3422) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3424), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3424) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3426), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3426) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3428), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3428) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3430), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3430) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3431), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3432) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3433), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3434) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3435), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3436) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3437), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3438) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3439), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(3440) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2449), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2449) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2451), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2457) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2467), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2468) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2469), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2470) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2471), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2472) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2535), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2536) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2537), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2538) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2539), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2542) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2543), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2544) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2545), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2546) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2547), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2548) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2578), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2578) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2580), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2580) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2582), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2582) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2584), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2584) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2586), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2586) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2588), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2588) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2590), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2590) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2622), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2622) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2624), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2624) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2626), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2627) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2630), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2630) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2632), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2633) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2634), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2635) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2656), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2657) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2658), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2659) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2660), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2661) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2662), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2663) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2664), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2665) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2667), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2667) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2698), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2698) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2715), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2715) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2717), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2717) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2719), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2719) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2721), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2721) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2795), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2795) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2797), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2797) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2799), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2800) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2801), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2802) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2803), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2804) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2822), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2822) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2824), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2824) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2826), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2826) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2828), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2828) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2830), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2830) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2847), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2848) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2850), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2850) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2852), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2852) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2377), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2378) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2381), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2381) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2383), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2383) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2385), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2385) });

            migrationBuilder.UpdateData(
                table: "UserRoleMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2328), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(2329) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(1640), new DateTime(2025, 9, 12, 14, 32, 40, 557, DateTimeKind.Local).AddTicks(1647), "$2a$11$zHj.0VrWarNTgQABSOB1c.F3hzYFXW1AI3OFC/FgFc0E.dpVx/pzW" });
        }
    }
}
