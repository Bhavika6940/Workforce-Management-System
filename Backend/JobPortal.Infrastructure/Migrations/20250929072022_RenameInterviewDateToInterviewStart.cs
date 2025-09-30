using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobPortal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RenameInterviewDateToInterviewStart : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "InterviewDate",
                table: "InterviewRounds",
                newName: "InterviewStart");

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7185), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7186) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7188), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7189) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7191), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7191) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7220), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7221) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7223), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7223) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7225), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7226) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7228), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7228) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7230), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7230) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7251), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7251) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7253), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7254) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7255), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7256) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7275), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7276) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7278), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7278) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "CodeName", "CreatedOn", "ModifiedOn" },
                values: new object[] { "FeedbackSubmitted", new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7280), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7281) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7282), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7283) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7285), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7285) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7287), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7288) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7343), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7345) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7347), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7347) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7349), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7350) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7352), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7352) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7354), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7355) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7356), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7357) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7359), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7359) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7361), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7362) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7364), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7364) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6876), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6879) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6881), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6881) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6883), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6884) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6885), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6886) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6888), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6888) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6917), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6917) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6919), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6920) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6921), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6922) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6923), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6924) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6926), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6926) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6928), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6928) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6948), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6948) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6950), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6951) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6952), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6953) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6955), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6955) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6957), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6957) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6959), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6960) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6961), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6962) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6982), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6983) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6985), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6985) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6987), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6987) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6989), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6989) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6991), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6992) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6993), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6994) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7013), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7013) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7015), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7015) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7017), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7018) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7019), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7020) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7022), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7022) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7024), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7024) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7042), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7043) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7058), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7059) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7060), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7061) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7063), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7063) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7065), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7065) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7084), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7084) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7086), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7087) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7088), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7089) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7091), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7091) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7093), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7093) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7111), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7111) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7113), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7113) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7124), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7125) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7127), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7127) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7129), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7129) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7411), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7415) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7418), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7419) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7420), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7421) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7422), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7423) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7424), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7425) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7427), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7427) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7429), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7429) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7431), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7431) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7433), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7433) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7435), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7435) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7437), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7437) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7439), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7439) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7441), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7442) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7443), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7444) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7445), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(7446) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6548), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6548) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6550), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6551) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6552), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6553) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6554), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6555) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6556), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6557) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6601), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6601) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6603), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6604) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6605), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6606) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6607), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6608) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6609), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6610) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6611), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6612) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6632), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6633) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6634), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6635) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6637), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6637) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6639), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6639) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6641), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6641) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6643), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6643) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6645), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6645) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6670), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6670) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6672), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6672) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6674), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6674) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6676), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6676) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6678), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6678) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6680), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6680) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6700), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6700) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6702), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6702) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6704), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6705) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6706), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6707) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6708), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6709) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6710), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6711) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6729), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6730) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6748), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6749) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6750), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6751) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6752), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6753) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6754), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6755) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6774), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6774) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6776), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6776) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6778), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6779) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6780), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6781) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6782), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6783) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6801), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6801) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6803), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6803) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6805), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6805) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6807), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6807) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6809), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6809) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6836), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6837) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6838), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6839) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6841), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6841) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6477), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6478) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6481), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6482) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6484), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6484) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6486), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6486) });

            migrationBuilder.UpdateData(
                table: "UserRoleMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6395), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(6395) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(4989), new DateTime(2025, 9, 29, 12, 50, 21, 813, DateTimeKind.Local).AddTicks(5028), "$2a$11$HWsvv3.M.27PkXkKs.l.QeSryEr7r/uCQ/BfGHdlN5kkUd3ZvyMpa" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "InterviewStart",
                table: "InterviewRounds",
                newName: "InterviewDate");

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5355), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5356) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5360), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5360) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5362), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5362) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5392), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5393) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5395), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5396) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5398), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5398) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5400), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5401) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5403), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5403) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5429), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5430) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5432), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5433) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5435), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5436) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5462), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5462) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5464), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5465) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "CodeName", "CreatedOn", "ModifiedOn" },
                values: new object[] { "FeedbackSumbitted", new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5467), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5467) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5469), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5470) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5472), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5472) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5474), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5475) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5526), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5527) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5529), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5530) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5532), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5533) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5535), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5535) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5538), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5538) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5540), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5541) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5543), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5544) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5546), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5546) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5548), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5549) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4920), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4922) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4925), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4925) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4927), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4928) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4930), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4930) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4932), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4933) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4965), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4966) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4968), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4969) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4971), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4971) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4974), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4974) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4976), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4977) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4979), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4979) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5083), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5084) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5086), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5086) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5088), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5089) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5091), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5092) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5094), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5094) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5099), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5099) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5101), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5102) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5133), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5134) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5136), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5137) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5139), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5139) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5141), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5142) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5144), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5144) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5146), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5146) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5177), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5178) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5180), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5180) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5182), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5183) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5184), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5185) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5187), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5187) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5189), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5190) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5214), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5215) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5235), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5235) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5238), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5238) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5240), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5241) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5243), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5243) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5268), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5269) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5271), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5272) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5274), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5274) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5276), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5277) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5278), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5279) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5301), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5302) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5304), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5304) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5306), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5307) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5309), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5309) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5311), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5312) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5598), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5599) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5601), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5602) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5604), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5604) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5606), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5607) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5609), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5609) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5611), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5611) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5613), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5614) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5615), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5616) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5618), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5618) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5620), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5621) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5623), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5623) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5625), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5626) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5627), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5628) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5630), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5630) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5632), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(5633) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4360), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4361) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4363), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4374) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4385), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4386) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4388), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4388) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4390), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4391) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4458), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4459) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4461), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4461) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4463), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4463) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4466), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4467) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4468), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4469) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4471), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4471) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4500), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4500) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4502), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4503) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4505), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4505) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4507), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4507) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4509), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4510) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4511), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4512) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4514), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4514) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4577), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4577) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4579), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4580) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4581), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4582) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4584), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4584) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4586), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4587) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4610), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4611) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4648), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4649) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4651), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4651) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4653), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4654) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4655), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4656) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4658), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4658) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4660), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4660) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4705), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4706) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4727), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4728) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4729), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4730) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4732), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4732) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4734), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4735) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4812), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4812) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4814), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4814) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4816), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4817) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4818), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4819) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4821), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4821) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4847), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4848) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4850), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4850) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4852), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4853) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4855), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4855) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4857), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4858) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4881), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4882) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4884), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4884) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4886), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4887) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4279), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4280) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4283), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4283) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4285), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4286) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4288), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4289) });

            migrationBuilder.UpdateData(
                table: "UserRoleMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4189), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(4190) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(3040), new DateTime(2025, 9, 24, 19, 29, 36, 327, DateTimeKind.Local).AddTicks(3046), "$2a$11$oU9nhA4HyorHgnnWJfdGy.Gxpwkhcsij5tShqWJthSw9q90hkJ6Sa" });
        }
    }
}
