using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobPortal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueForStatusCodeIdInJobApplicantMappings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ApplicantJobMappings_ApplicantId_JobId",
                table: "ApplicantJobMappings");

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 16, 46, 57, 132, DateTimeKind.Local).AddTicks(2309), new DateTime(2025, 7, 30, 16, 46, 57, 132, DateTimeKind.Local).AddTicks(2310) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 16, 46, 57, 132, DateTimeKind.Local).AddTicks(2315), new DateTime(2025, 7, 30, 16, 46, 57, 132, DateTimeKind.Local).AddTicks(2316) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 16, 46, 57, 132, DateTimeKind.Local).AddTicks(2319), new DateTime(2025, 7, 30, 16, 46, 57, 132, DateTimeKind.Local).AddTicks(2320) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 16, 46, 57, 132, DateTimeKind.Local).AddTicks(2378), new DateTime(2025, 7, 30, 16, 46, 57, 132, DateTimeKind.Local).AddTicks(2379) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 16, 46, 57, 132, DateTimeKind.Local).AddTicks(2383), new DateTime(2025, 7, 30, 16, 46, 57, 132, DateTimeKind.Local).AddTicks(2383) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 16, 46, 57, 132, DateTimeKind.Local).AddTicks(2387), new DateTime(2025, 7, 30, 16, 46, 57, 132, DateTimeKind.Local).AddTicks(2388) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 16, 46, 57, 132, DateTimeKind.Local).AddTicks(2391), new DateTime(2025, 7, 30, 16, 46, 57, 132, DateTimeKind.Local).AddTicks(2392) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 16, 46, 57, 132, DateTimeKind.Local).AddTicks(2395), new DateTime(2025, 7, 30, 16, 46, 57, 132, DateTimeKind.Local).AddTicks(2396) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 16, 46, 56, 867, DateTimeKind.Local).AddTicks(8349), new DateTime(2025, 7, 30, 16, 46, 56, 867, DateTimeKind.Local).AddTicks(8351) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 16, 46, 56, 867, DateTimeKind.Local).AddTicks(8356), new DateTime(2025, 7, 30, 16, 46, 56, 867, DateTimeKind.Local).AddTicks(8357) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 16, 46, 56, 867, DateTimeKind.Local).AddTicks(8361), new DateTime(2025, 7, 30, 16, 46, 56, 867, DateTimeKind.Local).AddTicks(8362) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 16, 46, 56, 867, DateTimeKind.Local).AddTicks(8365), new DateTime(2025, 7, 30, 16, 46, 56, 867, DateTimeKind.Local).AddTicks(8366) });

            migrationBuilder.UpdateData(
                table: "UserRoleMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 16, 46, 57, 126, DateTimeKind.Local).AddTicks(3105), new DateTime(2025, 7, 30, 16, 46, 57, 126, DateTimeKind.Local).AddTicks(3107) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 7, 30, 16, 46, 57, 126, DateTimeKind.Local).AddTicks(2182), new DateTime(2025, 7, 30, 16, 46, 57, 126, DateTimeKind.Local).AddTicks(2205), "$2a$11$pkgUi6F1tPoqRMiEL4ifze/vo9tPOMuaPMUg2JC.MT0hZnGbRLXgO" });

            migrationBuilder.CreateIndex(
                name: "IX_ApplicantJobMappings_ApplicantId_JobId_StatusCodeId",
                table: "ApplicantJobMappings",
                columns: new[] { "ApplicantId", "JobId", "StatusCodeId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ApplicantJobMappings_ApplicantId_JobId_StatusCodeId",
                table: "ApplicantJobMappings");

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 13, 10, 28, 847, DateTimeKind.Local).AddTicks(4451), new DateTime(2025, 7, 30, 13, 10, 28, 847, DateTimeKind.Local).AddTicks(4451) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 13, 10, 28, 847, DateTimeKind.Local).AddTicks(4455), new DateTime(2025, 7, 30, 13, 10, 28, 847, DateTimeKind.Local).AddTicks(4455) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 13, 10, 28, 847, DateTimeKind.Local).AddTicks(4458), new DateTime(2025, 7, 30, 13, 10, 28, 847, DateTimeKind.Local).AddTicks(4458) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 13, 10, 28, 847, DateTimeKind.Local).AddTicks(4500), new DateTime(2025, 7, 30, 13, 10, 28, 847, DateTimeKind.Local).AddTicks(4501) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 13, 10, 28, 847, DateTimeKind.Local).AddTicks(4504), new DateTime(2025, 7, 30, 13, 10, 28, 847, DateTimeKind.Local).AddTicks(4504) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 13, 10, 28, 847, DateTimeKind.Local).AddTicks(4507), new DateTime(2025, 7, 30, 13, 10, 28, 847, DateTimeKind.Local).AddTicks(4516) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 13, 10, 28, 847, DateTimeKind.Local).AddTicks(4529), new DateTime(2025, 7, 30, 13, 10, 28, 847, DateTimeKind.Local).AddTicks(4529) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 13, 10, 28, 847, DateTimeKind.Local).AddTicks(4532), new DateTime(2025, 7, 30, 13, 10, 28, 847, DateTimeKind.Local).AddTicks(4532) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 13, 10, 28, 596, DateTimeKind.Local).AddTicks(1177), new DateTime(2025, 7, 30, 13, 10, 28, 596, DateTimeKind.Local).AddTicks(1178) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 13, 10, 28, 596, DateTimeKind.Local).AddTicks(1182), new DateTime(2025, 7, 30, 13, 10, 28, 596, DateTimeKind.Local).AddTicks(1183) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 13, 10, 28, 596, DateTimeKind.Local).AddTicks(1189), new DateTime(2025, 7, 30, 13, 10, 28, 596, DateTimeKind.Local).AddTicks(1189) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 13, 10, 28, 596, DateTimeKind.Local).AddTicks(1192), new DateTime(2025, 7, 30, 13, 10, 28, 596, DateTimeKind.Local).AddTicks(1192) });

            migrationBuilder.UpdateData(
                table: "UserRoleMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 13, 10, 28, 844, DateTimeKind.Local).AddTicks(2565), new DateTime(2025, 7, 30, 13, 10, 28, 844, DateTimeKind.Local).AddTicks(2567) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 7, 30, 13, 10, 28, 844, DateTimeKind.Local).AddTicks(1471), new DateTime(2025, 7, 30, 13, 10, 28, 844, DateTimeKind.Local).AddTicks(1494), "$2a$11$bZJhzxw4ZBCKZyyCpCY6TejaA/oQbh5hgH4ZFHB1F/702ITxooT/O" });

            migrationBuilder.CreateIndex(
                name: "IX_ApplicantJobMappings_ApplicantId_JobId",
                table: "ApplicantJobMappings",
                columns: new[] { "ApplicantId", "JobId" },
                unique: true);
        }
    }
}
