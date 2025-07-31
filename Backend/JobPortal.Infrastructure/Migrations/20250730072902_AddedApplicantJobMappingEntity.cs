using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobPortal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddedApplicantJobMappingEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "JobApplicantMappings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ApplicantId = table.Column<int>(type: "int", nullable: false),
                    JobId = table.Column<int>(type: "int", nullable: false),
                    StatusCodeId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobApplicantMappings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JobApplicantMappings_Applicants_ApplicantId",
                        column: x => x.ApplicantId,
                        principalTable: "Applicants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_JobApplicantMappings_Jobs_JobId",
                        column: x => x.JobId,
                        principalTable: "Jobs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_JobApplicantMappings_MasterCodes_StatusCodeId",
                        column: x => x.StatusCodeId,
                        principalTable: "MasterCodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 12, 59, 1, 551, DateTimeKind.Local).AddTicks(9554), new DateTime(2025, 7, 30, 12, 59, 1, 551, DateTimeKind.Local).AddTicks(9556) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 12, 59, 1, 551, DateTimeKind.Local).AddTicks(9559), new DateTime(2025, 7, 30, 12, 59, 1, 551, DateTimeKind.Local).AddTicks(9560) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 12, 59, 1, 551, DateTimeKind.Local).AddTicks(9562), new DateTime(2025, 7, 30, 12, 59, 1, 551, DateTimeKind.Local).AddTicks(9563) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 12, 59, 1, 551, DateTimeKind.Local).AddTicks(9596), new DateTime(2025, 7, 30, 12, 59, 1, 551, DateTimeKind.Local).AddTicks(9596) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 12, 59, 1, 551, DateTimeKind.Local).AddTicks(9599), new DateTime(2025, 7, 30, 12, 59, 1, 551, DateTimeKind.Local).AddTicks(9599) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 12, 59, 1, 551, DateTimeKind.Local).AddTicks(9602), new DateTime(2025, 7, 30, 12, 59, 1, 551, DateTimeKind.Local).AddTicks(9602) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 12, 59, 1, 551, DateTimeKind.Local).AddTicks(9604), new DateTime(2025, 7, 30, 12, 59, 1, 551, DateTimeKind.Local).AddTicks(9605) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 12, 59, 1, 551, DateTimeKind.Local).AddTicks(9607), new DateTime(2025, 7, 30, 12, 59, 1, 551, DateTimeKind.Local).AddTicks(9608) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 12, 59, 1, 321, DateTimeKind.Local).AddTicks(8618), new DateTime(2025, 7, 30, 12, 59, 1, 321, DateTimeKind.Local).AddTicks(8625) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 12, 59, 1, 321, DateTimeKind.Local).AddTicks(8631), new DateTime(2025, 7, 30, 12, 59, 1, 321, DateTimeKind.Local).AddTicks(8632) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 12, 59, 1, 321, DateTimeKind.Local).AddTicks(8634), new DateTime(2025, 7, 30, 12, 59, 1, 321, DateTimeKind.Local).AddTicks(8635) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 12, 59, 1, 321, DateTimeKind.Local).AddTicks(8637), new DateTime(2025, 7, 30, 12, 59, 1, 321, DateTimeKind.Local).AddTicks(8638) });

            migrationBuilder.UpdateData(
                table: "UserRoleMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 12, 59, 1, 548, DateTimeKind.Local).AddTicks(308), new DateTime(2025, 7, 30, 12, 59, 1, 548, DateTimeKind.Local).AddTicks(309) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 7, 30, 12, 59, 1, 547, DateTimeKind.Local).AddTicks(9758), new DateTime(2025, 7, 30, 12, 59, 1, 547, DateTimeKind.Local).AddTicks(9773), "$2a$11$2vpDuqquOcCMHdS0GxVd2uXkoTk9WO279yeWSagxsltQYCSU5zSb6" });

            migrationBuilder.CreateIndex(
                name: "IX_JobApplicantMappings_ApplicantId_JobId",
                table: "JobApplicantMappings",
                columns: new[] { "ApplicantId", "JobId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_JobApplicantMappings_JobId",
                table: "JobApplicantMappings",
                column: "JobId");

            migrationBuilder.CreateIndex(
                name: "IX_JobApplicantMappings_StatusCodeId",
                table: "JobApplicantMappings",
                column: "StatusCodeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "JobApplicantMappings");

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 29, 22, 17, 3, 465, DateTimeKind.Local).AddTicks(9767), new DateTime(2025, 7, 29, 22, 17, 3, 465, DateTimeKind.Local).AddTicks(9769) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 29, 22, 17, 3, 465, DateTimeKind.Local).AddTicks(9775), new DateTime(2025, 7, 29, 22, 17, 3, 465, DateTimeKind.Local).AddTicks(9777) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 29, 22, 17, 3, 465, DateTimeKind.Local).AddTicks(9782), new DateTime(2025, 7, 29, 22, 17, 3, 465, DateTimeKind.Local).AddTicks(9783) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 29, 22, 17, 3, 465, DateTimeKind.Local).AddTicks(9841), new DateTime(2025, 7, 29, 22, 17, 3, 465, DateTimeKind.Local).AddTicks(9843) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 29, 22, 17, 3, 465, DateTimeKind.Local).AddTicks(9847), new DateTime(2025, 7, 29, 22, 17, 3, 465, DateTimeKind.Local).AddTicks(9848) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 29, 22, 17, 3, 465, DateTimeKind.Local).AddTicks(9852), new DateTime(2025, 7, 29, 22, 17, 3, 465, DateTimeKind.Local).AddTicks(9863) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 29, 22, 17, 3, 465, DateTimeKind.Local).AddTicks(9871), new DateTime(2025, 7, 29, 22, 17, 3, 465, DateTimeKind.Local).AddTicks(9873) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 29, 22, 17, 3, 465, DateTimeKind.Local).AddTicks(9877), new DateTime(2025, 7, 29, 22, 17, 3, 465, DateTimeKind.Local).AddTicks(9878) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 29, 22, 17, 3, 143, DateTimeKind.Local).AddTicks(8546), new DateTime(2025, 7, 29, 22, 17, 3, 143, DateTimeKind.Local).AddTicks(8548) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 29, 22, 17, 3, 143, DateTimeKind.Local).AddTicks(8555), new DateTime(2025, 7, 29, 22, 17, 3, 143, DateTimeKind.Local).AddTicks(8557) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 29, 22, 17, 3, 143, DateTimeKind.Local).AddTicks(8563), new DateTime(2025, 7, 29, 22, 17, 3, 143, DateTimeKind.Local).AddTicks(8564) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 29, 22, 17, 3, 143, DateTimeKind.Local).AddTicks(8569), new DateTime(2025, 7, 29, 22, 17, 3, 143, DateTimeKind.Local).AddTicks(8571) });

            migrationBuilder.UpdateData(
                table: "UserRoleMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 29, 22, 17, 3, 462, DateTimeKind.Local).AddTicks(976), new DateTime(2025, 7, 29, 22, 17, 3, 462, DateTimeKind.Local).AddTicks(978) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 7, 29, 22, 17, 3, 462, DateTimeKind.Local).AddTicks(7), new DateTime(2025, 7, 29, 22, 17, 3, 462, DateTimeKind.Local).AddTicks(18), "$2a$11$QPXjz/ZpIGiDKP.YPO/ONu19hcEZEUFQQaNIr9Jsxtp2Spi2HcYJC" });
        }
    }
}
