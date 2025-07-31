using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobPortal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueForEmailInApplicant : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Phone",
                table: "Applicants",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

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

            migrationBuilder.CreateIndex(
                name: "IX_Applicants_Email",
                table: "Applicants",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Applicants_Phone",
                table: "Applicants",
                column: "Phone",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Applicants_Email",
                table: "Applicants");

            migrationBuilder.DropIndex(
                name: "IX_Applicants_Phone",
                table: "Applicants");

            migrationBuilder.AlterColumn<string>(
                name: "Phone",
                table: "Applicants",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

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
        }
    }
}
