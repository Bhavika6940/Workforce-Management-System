using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobPortal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RenamedJobCodeIdToJobIdForApplicantEvaluation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "JobCodeId",
                table: "ApplicantEvaluations");

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 1, 15, 39, 23, 586, DateTimeKind.Local).AddTicks(4601), new DateTime(2025, 8, 1, 15, 39, 23, 586, DateTimeKind.Local).AddTicks(4602) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 1, 15, 39, 23, 586, DateTimeKind.Local).AddTicks(4605), new DateTime(2025, 8, 1, 15, 39, 23, 586, DateTimeKind.Local).AddTicks(4606) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 1, 15, 39, 23, 586, DateTimeKind.Local).AddTicks(4609), new DateTime(2025, 8, 1, 15, 39, 23, 586, DateTimeKind.Local).AddTicks(4609) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 1, 15, 39, 23, 586, DateTimeKind.Local).AddTicks(4684), new DateTime(2025, 8, 1, 15, 39, 23, 586, DateTimeKind.Local).AddTicks(4685) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 1, 15, 39, 23, 586, DateTimeKind.Local).AddTicks(4688), new DateTime(2025, 8, 1, 15, 39, 23, 586, DateTimeKind.Local).AddTicks(4688) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 1, 15, 39, 23, 586, DateTimeKind.Local).AddTicks(4691), new DateTime(2025, 8, 1, 15, 39, 23, 586, DateTimeKind.Local).AddTicks(4704) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 1, 15, 39, 23, 586, DateTimeKind.Local).AddTicks(4726), new DateTime(2025, 8, 1, 15, 39, 23, 586, DateTimeKind.Local).AddTicks(4726) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 1, 15, 39, 23, 586, DateTimeKind.Local).AddTicks(4729), new DateTime(2025, 8, 1, 15, 39, 23, 586, DateTimeKind.Local).AddTicks(4730) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 1, 15, 39, 23, 586, DateTimeKind.Local).AddTicks(4769), new DateTime(2025, 8, 1, 15, 39, 23, 586, DateTimeKind.Local).AddTicks(4769) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 1, 15, 39, 23, 586, DateTimeKind.Local).AddTicks(4773), new DateTime(2025, 8, 1, 15, 39, 23, 586, DateTimeKind.Local).AddTicks(4773) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 1, 15, 39, 23, 586, DateTimeKind.Local).AddTicks(4776), new DateTime(2025, 8, 1, 15, 39, 23, 586, DateTimeKind.Local).AddTicks(4777) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 1, 15, 39, 23, 323, DateTimeKind.Local).AddTicks(7373), new DateTime(2025, 8, 1, 15, 39, 23, 323, DateTimeKind.Local).AddTicks(7374) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 1, 15, 39, 23, 323, DateTimeKind.Local).AddTicks(7376), new DateTime(2025, 8, 1, 15, 39, 23, 323, DateTimeKind.Local).AddTicks(7377) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 1, 15, 39, 23, 323, DateTimeKind.Local).AddTicks(7379), new DateTime(2025, 8, 1, 15, 39, 23, 323, DateTimeKind.Local).AddTicks(7380) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 1, 15, 39, 23, 323, DateTimeKind.Local).AddTicks(7382), new DateTime(2025, 8, 1, 15, 39, 23, 323, DateTimeKind.Local).AddTicks(7383) });

            migrationBuilder.UpdateData(
                table: "UserRoleMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 1, 15, 39, 23, 581, DateTimeKind.Local).AddTicks(6876), new DateTime(2025, 8, 1, 15, 39, 23, 581, DateTimeKind.Local).AddTicks(6878) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 8, 1, 15, 39, 23, 581, DateTimeKind.Local).AddTicks(6052), new DateTime(2025, 8, 1, 15, 39, 23, 581, DateTimeKind.Local).AddTicks(6077), "$2a$11$0RiZm0doz8uMkm.WLUhwuud2ghLqvijCw72HHoOYnOUOGDqCJ68Aq" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "JobCodeId",
                table: "ApplicantEvaluations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 1, 15, 7, 1, 447, DateTimeKind.Local).AddTicks(8918), new DateTime(2025, 8, 1, 15, 7, 1, 447, DateTimeKind.Local).AddTicks(8919) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 1, 15, 7, 1, 447, DateTimeKind.Local).AddTicks(8922), new DateTime(2025, 8, 1, 15, 7, 1, 447, DateTimeKind.Local).AddTicks(8923) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 1, 15, 7, 1, 447, DateTimeKind.Local).AddTicks(8925), new DateTime(2025, 8, 1, 15, 7, 1, 447, DateTimeKind.Local).AddTicks(8926) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 1, 15, 7, 1, 447, DateTimeKind.Local).AddTicks(8973), new DateTime(2025, 8, 1, 15, 7, 1, 447, DateTimeKind.Local).AddTicks(8973) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 1, 15, 7, 1, 447, DateTimeKind.Local).AddTicks(8976), new DateTime(2025, 8, 1, 15, 7, 1, 447, DateTimeKind.Local).AddTicks(8976) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 1, 15, 7, 1, 447, DateTimeKind.Local).AddTicks(8978), new DateTime(2025, 8, 1, 15, 7, 1, 447, DateTimeKind.Local).AddTicks(8979) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 1, 15, 7, 1, 447, DateTimeKind.Local).AddTicks(8981), new DateTime(2025, 8, 1, 15, 7, 1, 447, DateTimeKind.Local).AddTicks(8982) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 1, 15, 7, 1, 447, DateTimeKind.Local).AddTicks(8984), new DateTime(2025, 8, 1, 15, 7, 1, 447, DateTimeKind.Local).AddTicks(8985) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 1, 15, 7, 1, 447, DateTimeKind.Local).AddTicks(9016), new DateTime(2025, 8, 1, 15, 7, 1, 447, DateTimeKind.Local).AddTicks(9017) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 1, 15, 7, 1, 447, DateTimeKind.Local).AddTicks(9019), new DateTime(2025, 8, 1, 15, 7, 1, 447, DateTimeKind.Local).AddTicks(9020) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 1, 15, 7, 1, 447, DateTimeKind.Local).AddTicks(9022), new DateTime(2025, 8, 1, 15, 7, 1, 447, DateTimeKind.Local).AddTicks(9022) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 1, 15, 7, 1, 301, DateTimeKind.Local).AddTicks(2432), new DateTime(2025, 8, 1, 15, 7, 1, 301, DateTimeKind.Local).AddTicks(2433) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 1, 15, 7, 1, 301, DateTimeKind.Local).AddTicks(2435), new DateTime(2025, 8, 1, 15, 7, 1, 301, DateTimeKind.Local).AddTicks(2436) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 1, 15, 7, 1, 301, DateTimeKind.Local).AddTicks(2438), new DateTime(2025, 8, 1, 15, 7, 1, 301, DateTimeKind.Local).AddTicks(2439) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 1, 15, 7, 1, 301, DateTimeKind.Local).AddTicks(2441), new DateTime(2025, 8, 1, 15, 7, 1, 301, DateTimeKind.Local).AddTicks(2441) });

            migrationBuilder.UpdateData(
                table: "UserRoleMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 1, 15, 7, 1, 443, DateTimeKind.Local).AddTicks(6075), new DateTime(2025, 8, 1, 15, 7, 1, 443, DateTimeKind.Local).AddTicks(6078) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 8, 1, 15, 7, 1, 443, DateTimeKind.Local).AddTicks(5094), new DateTime(2025, 8, 1, 15, 7, 1, 443, DateTimeKind.Local).AddTicks(5115), "$2a$11$0vBx9LqEVopCZ29kZBOaVOlE7mMFV8SHAR4ZTKd4Pu3a0Llnh24IC" });
        }
    }
}
