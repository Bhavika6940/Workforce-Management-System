using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace JobPortal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AssignHiringManagerForApplicantEvaluation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ApplicantEvaluations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HiringManagerId = table.Column<int>(type: "int", nullable: false),
                    ApplicantId = table.Column<int>(type: "int", nullable: false),
                    JobCodeId = table.Column<int>(type: "int", nullable: false),
                    JobId = table.Column<int>(type: "int", nullable: false),
                    StatusCodeId = table.Column<int>(type: "int", nullable: false),
                    RejectionReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicantEvaluations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ApplicantEvaluations_Applicants_ApplicantId",
                        column: x => x.ApplicantId,
                        principalTable: "Applicants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ApplicantEvaluations_Jobs_JobId",
                        column: x => x.JobId,
                        principalTable: "Jobs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ApplicantEvaluations_MasterCodes_StatusCodeId",
                        column: x => x.StatusCodeId,
                        principalTable: "MasterCodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ApplicantEvaluations_Users_HiringManagerId",
                        column: x => x.HiringManagerId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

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

            migrationBuilder.InsertData(
                table: "MasterCodes",
                columns: new[] { "Id", "CodeName", "CodeType", "CreatedBy", "CreatedOn", "DisplayName", "IsActive", "ModifiedBy", "ModifiedOn", "SortOrder" },
                values: new object[,]
                {
                    { 109, "Pending", "InterviewDecision", 1, new DateTime(2025, 8, 1, 15, 7, 1, 447, DateTimeKind.Local).AddTicks(9016), "Pending", true, 1, new DateTime(2025, 8, 1, 15, 7, 1, 447, DateTimeKind.Local).AddTicks(9017), 10 },
                    { 110, "Selected", "InterviewDecision", 1, new DateTime(2025, 8, 1, 15, 7, 1, 447, DateTimeKind.Local).AddTicks(9019), "Selected", true, 1, new DateTime(2025, 8, 1, 15, 7, 1, 447, DateTimeKind.Local).AddTicks(9020), 20 },
                    { 111, "Rejected", "InterviewDecision", 1, new DateTime(2025, 8, 1, 15, 7, 1, 447, DateTimeKind.Local).AddTicks(9022), "Rejected", true, 1, new DateTime(2025, 8, 1, 15, 7, 1, 447, DateTimeKind.Local).AddTicks(9022), 30 }
                });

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

            migrationBuilder.CreateIndex(
                name: "IX_ApplicantEvaluations_ApplicantId",
                table: "ApplicantEvaluations",
                column: "ApplicantId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicantEvaluations_HiringManagerId",
                table: "ApplicantEvaluations",
                column: "HiringManagerId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicantEvaluations_JobId",
                table: "ApplicantEvaluations",
                column: "JobId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicantEvaluations_StatusCodeId",
                table: "ApplicantEvaluations",
                column: "StatusCodeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ApplicantEvaluations");

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 111);

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 23, 34, 32, 627, DateTimeKind.Local).AddTicks(1684), new DateTime(2025, 7, 31, 23, 34, 32, 627, DateTimeKind.Local).AddTicks(1686) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 23, 34, 32, 627, DateTimeKind.Local).AddTicks(1694), new DateTime(2025, 7, 31, 23, 34, 32, 627, DateTimeKind.Local).AddTicks(1696) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 23, 34, 32, 627, DateTimeKind.Local).AddTicks(1702), new DateTime(2025, 7, 31, 23, 34, 32, 627, DateTimeKind.Local).AddTicks(1704) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 23, 34, 32, 627, DateTimeKind.Local).AddTicks(1842), new DateTime(2025, 7, 31, 23, 34, 32, 627, DateTimeKind.Local).AddTicks(1844) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 23, 34, 32, 627, DateTimeKind.Local).AddTicks(1851), new DateTime(2025, 7, 31, 23, 34, 32, 627, DateTimeKind.Local).AddTicks(1852) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 23, 34, 32, 627, DateTimeKind.Local).AddTicks(1858), new DateTime(2025, 7, 31, 23, 34, 32, 627, DateTimeKind.Local).AddTicks(1874) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 23, 34, 32, 627, DateTimeKind.Local).AddTicks(1891), new DateTime(2025, 7, 31, 23, 34, 32, 627, DateTimeKind.Local).AddTicks(1893) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 23, 34, 32, 627, DateTimeKind.Local).AddTicks(1898), new DateTime(2025, 7, 31, 23, 34, 32, 627, DateTimeKind.Local).AddTicks(1899) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 23, 34, 32, 232, DateTimeKind.Local).AddTicks(7339), new DateTime(2025, 7, 31, 23, 34, 32, 232, DateTimeKind.Local).AddTicks(7341) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 23, 34, 32, 232, DateTimeKind.Local).AddTicks(7348), new DateTime(2025, 7, 31, 23, 34, 32, 232, DateTimeKind.Local).AddTicks(7349) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 23, 34, 32, 232, DateTimeKind.Local).AddTicks(7354), new DateTime(2025, 7, 31, 23, 34, 32, 232, DateTimeKind.Local).AddTicks(7356) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 23, 34, 32, 232, DateTimeKind.Local).AddTicks(7360), new DateTime(2025, 7, 31, 23, 34, 32, 232, DateTimeKind.Local).AddTicks(7362) });

            migrationBuilder.UpdateData(
                table: "UserRoleMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 23, 34, 32, 615, DateTimeKind.Local).AddTicks(4182), new DateTime(2025, 7, 31, 23, 34, 32, 615, DateTimeKind.Local).AddTicks(4185) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 7, 31, 23, 34, 32, 615, DateTimeKind.Local).AddTicks(2896), new DateTime(2025, 7, 31, 23, 34, 32, 615, DateTimeKind.Local).AddTicks(2909), "$2a$11$f0f5I1fRZ6sTn2vsudrlFOizypztuEmKARjdtPH.rg1L.gAoFMkLm" });
        }
    }
}
