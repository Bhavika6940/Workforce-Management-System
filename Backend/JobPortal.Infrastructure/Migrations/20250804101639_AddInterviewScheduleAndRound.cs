using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace JobPortal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddInterviewScheduleAndRound : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ApplicantEvaluations_ApplicantId",
                table: "ApplicantEvaluations");

            migrationBuilder.CreateTable(
                name: "InterviewSchedules",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ApplicantId = table.Column<int>(type: "int", nullable: false),
                    JobId = table.Column<int>(type: "int", nullable: false),
                    ApplicantEvaluationId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InterviewSchedules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InterviewSchedules_ApplicantEvaluations_ApplicantEvaluationId",
                        column: x => x.ApplicantEvaluationId,
                        principalTable: "ApplicantEvaluations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InterviewSchedules_Applicants_ApplicantId",
                        column: x => x.ApplicantId,
                        principalTable: "Applicants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InterviewSchedules_Jobs_JobId",
                        column: x => x.JobId,
                        principalTable: "Jobs",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_InterviewSchedules_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "InterviewRounds",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InterviewScheduleId = table.Column<int>(type: "int", nullable: false),
                    InterviewerId = table.Column<int>(type: "int", nullable: false),
                    InterviewRoundNumber = table.Column<int>(type: "int", nullable: false),
                    InterviewDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InterviewDetails = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Feedback = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Rating = table.Column<int>(type: "int", nullable: true),
                    StatusCodeId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InterviewRounds", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InterviewRounds_InterviewSchedules_InterviewScheduleId",
                        column: x => x.InterviewScheduleId,
                        principalTable: "InterviewSchedules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InterviewRounds_MasterCodes_StatusId",
                        column: x => x.StatusId,
                        principalTable: "MasterCodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InterviewRounds_Users_InterviewerId",
                        column: x => x.InterviewerId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9678), new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9680) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9683), new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9684) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9686), new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9687) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9731), new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9731) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9734), new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9735) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9737), new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9738) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9740), new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9741) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9743), new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9743) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "CodeType", "CreatedOn", "ModifiedOn" },
                values: new object[] { "ApplicantEvaluation", new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9770), new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9770) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "CodeType", "CreatedOn", "ModifiedOn" },
                values: new object[] { "ApplicantEvaluation", new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9773), new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9773) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "CodeType", "CreatedOn", "ModifiedOn" },
                values: new object[] { "ApplicantEvaluation", new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9776), new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9777) });

            migrationBuilder.InsertData(
                table: "MasterCodes",
                columns: new[] { "Id", "CodeName", "CodeType", "CreatedBy", "CreatedOn", "DisplayName", "IsActive", "ModifiedBy", "ModifiedOn", "SortOrder" },
                values: new object[,]
                {
                    { 112, "Pending", "InterviewRound", 1, new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9806), "Pending", true, 1, new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9807), 10 },
                    { 113, "Completed", "InterviewRound", 1, new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9809), "Completed", true, 1, new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9810), 20 },
                    { 114, "FeedbackSumbitted", "InterviewRound", 1, new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9812), "Feedback Submitted", true, 1, new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9812), 30 },
                    { 115, "Cancelled", "InterviewRound", 1, new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9815), "Cancelled", true, 1, new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9815), 40 },
                    { 116, "Rescheduled", "InterviewRound", 1, new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9817), "Rescheduled", true, 1, new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9818), 50 },
                    { 117, "NoShow", "InterviewRound", 1, new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9820), "No Show", true, 1, new DateTime(2025, 8, 4, 15, 46, 39, 389, DateTimeKind.Local).AddTicks(9821), 60 }
                });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 15, 46, 39, 154, DateTimeKind.Local).AddTicks(4901), new DateTime(2025, 8, 4, 15, 46, 39, 154, DateTimeKind.Local).AddTicks(4902) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 15, 46, 39, 154, DateTimeKind.Local).AddTicks(4904), new DateTime(2025, 8, 4, 15, 46, 39, 154, DateTimeKind.Local).AddTicks(4905) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 15, 46, 39, 154, DateTimeKind.Local).AddTicks(4907), new DateTime(2025, 8, 4, 15, 46, 39, 154, DateTimeKind.Local).AddTicks(4908) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 15, 46, 39, 154, DateTimeKind.Local).AddTicks(4910), new DateTime(2025, 8, 4, 15, 46, 39, 154, DateTimeKind.Local).AddTicks(4910) });

            migrationBuilder.UpdateData(
                table: "UserRoleMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 4, 15, 46, 39, 385, DateTimeKind.Local).AddTicks(6878), new DateTime(2025, 8, 4, 15, 46, 39, 385, DateTimeKind.Local).AddTicks(6879) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 8, 4, 15, 46, 39, 385, DateTimeKind.Local).AddTicks(6288), new DateTime(2025, 8, 4, 15, 46, 39, 385, DateTimeKind.Local).AddTicks(6313), "$2a$11$X20AM3PcZH4EMTrQZZXxm.iZxO.vJhcQcCdD1ggNu8JrhDDkvpXlq" });

            migrationBuilder.CreateIndex(
                name: "IX_ApplicantEvaluations_ApplicantId_JobId",
                table: "ApplicantEvaluations",
                columns: new[] { "ApplicantId", "JobId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InterviewRounds_InterviewerId",
                table: "InterviewRounds",
                column: "InterviewerId");

            migrationBuilder.CreateIndex(
                name: "IX_InterviewRounds_InterviewScheduleId",
                table: "InterviewRounds",
                column: "InterviewScheduleId");

            migrationBuilder.CreateIndex(
                name: "IX_InterviewRounds_StatusId",
                table: "InterviewRounds",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_InterviewSchedules_ApplicantEvaluationId",
                table: "InterviewSchedules",
                column: "ApplicantEvaluationId");

            migrationBuilder.CreateIndex(
                name: "IX_InterviewSchedules_ApplicantId",
                table: "InterviewSchedules",
                column: "ApplicantId");

            migrationBuilder.CreateIndex(
                name: "IX_InterviewSchedules_JobId",
                table: "InterviewSchedules",
                column: "JobId");

            migrationBuilder.CreateIndex(
                name: "IX_InterviewSchedules_UserId",
                table: "InterviewSchedules",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InterviewRounds");

            migrationBuilder.DropTable(
                name: "InterviewSchedules");

            migrationBuilder.DropIndex(
                name: "IX_ApplicantEvaluations_ApplicantId_JobId",
                table: "ApplicantEvaluations");

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 114);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 115);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 116);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 117);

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
                columns: new[] { "CodeType", "CreatedOn", "ModifiedOn" },
                values: new object[] { "InterviewDecision", new DateTime(2025, 8, 1, 15, 39, 23, 586, DateTimeKind.Local).AddTicks(4769), new DateTime(2025, 8, 1, 15, 39, 23, 586, DateTimeKind.Local).AddTicks(4769) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "CodeType", "CreatedOn", "ModifiedOn" },
                values: new object[] { "InterviewDecision", new DateTime(2025, 8, 1, 15, 39, 23, 586, DateTimeKind.Local).AddTicks(4773), new DateTime(2025, 8, 1, 15, 39, 23, 586, DateTimeKind.Local).AddTicks(4773) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "CodeType", "CreatedOn", "ModifiedOn" },
                values: new object[] { "InterviewDecision", new DateTime(2025, 8, 1, 15, 39, 23, 586, DateTimeKind.Local).AddTicks(4776), new DateTime(2025, 8, 1, 15, 39, 23, 586, DateTimeKind.Local).AddTicks(4777) });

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

            migrationBuilder.CreateIndex(
                name: "IX_ApplicantEvaluations_ApplicantId",
                table: "ApplicantEvaluations",
                column: "ApplicantId");
        }
    }
}
