using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace JobPortal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Applicants",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    MiddleName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TechnologyStack = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TotalExperience = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Applicants", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MasterCodes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CodeType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CodeName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MasterCodes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Resumes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FilePath = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Resumes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ApplicantResumeMappings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ApplicantId = table.Column<int>(type: "int", nullable: false),
                    ResumeId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicantResumeMappings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ApplicantResumeMappings_Applicants_ApplicantId",
                        column: x => x.ApplicantId,
                        principalTable: "Applicants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ApplicantResumeMappings_Resumes_ResumeId",
                        column: x => x.ResumeId,
                        principalTable: "Resumes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Jobs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Department = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Location = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    JobDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Salary = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Jobs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Jobs_Users_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UserRoleMappings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRoleMappings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserRoleMappings_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserRoleMappings_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "JobStatusMapping",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    JobId = table.Column<int>(type: "int", nullable: false),
                    MasterCodeId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobStatusMapping", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JobStatusMapping_Jobs_JobId",
                        column: x => x.JobId,
                        principalTable: "Jobs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_JobStatusMapping_MasterCodes_MasterCodeId",
                        column: x => x.MasterCodeId,
                        principalTable: "MasterCodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "MasterCodes",
                columns: new[] { "Id", "CodeName", "CodeType", "CreatedBy", "CreatedOn", "DisplayName", "IsActive", "ModifiedBy", "ModifiedOn", "SortOrder" },
                values: new object[,]
                {
                    { 101, "Open", "JobStatus", 1, new DateTime(2025, 7, 29, 17, 48, 0, 587, DateTimeKind.Local).AddTicks(6514), "Open", true, 1, new DateTime(2025, 7, 29, 17, 48, 0, 587, DateTimeKind.Local).AddTicks(6517), 10 },
                    { 102, "Closed", "JobStatus", 1, new DateTime(2025, 7, 29, 17, 48, 0, 587, DateTimeKind.Local).AddTicks(6526), "Closed", true, 1, new DateTime(2025, 7, 29, 17, 48, 0, 587, DateTimeKind.Local).AddTicks(6529), 20 },
                    { 103, "OnHold", "JobStatus", 1, new DateTime(2025, 7, 29, 17, 48, 0, 587, DateTimeKind.Local).AddTicks(6537), "OnHold", true, 1, new DateTime(2025, 7, 29, 17, 48, 0, 587, DateTimeKind.Local).AddTicks(6539), 30 },
                    { 104, "Applied", "ApplicationStatus", 1, new DateTime(2025, 7, 29, 17, 48, 0, 587, DateTimeKind.Local).AddTicks(6636), "Applied", true, 1, new DateTime(2025, 7, 29, 17, 48, 0, 587, DateTimeKind.Local).AddTicks(6639), 10 },
                    { 105, "Interviewing", "ApplicationStatus", 1, new DateTime(2025, 7, 29, 17, 48, 0, 587, DateTimeKind.Local).AddTicks(6647), "Interviewing", true, 1, new DateTime(2025, 7, 29, 17, 48, 0, 587, DateTimeKind.Local).AddTicks(6649), 20 },
                    { 106, "Selected", "ApplicationStatus", 1, new DateTime(2025, 7, 29, 17, 48, 0, 587, DateTimeKind.Local).AddTicks(6656), "Selected", true, 1, new DateTime(2025, 7, 29, 17, 48, 0, 587, DateTimeKind.Local).AddTicks(6669), 30 },
                    { 107, "Rejected", "ApplicationStatus", 1, new DateTime(2025, 7, 29, 17, 48, 0, 587, DateTimeKind.Local).AddTicks(6685), "Rejected", true, 1, new DateTime(2025, 7, 29, 17, 48, 0, 587, DateTimeKind.Local).AddTicks(6687), 40 },
                    { 108, "OfferSent", "ApplicationStatus", 1, new DateTime(2025, 7, 29, 17, 48, 0, 587, DateTimeKind.Local).AddTicks(6695), "Offer Sent", true, 1, new DateTime(2025, 7, 29, 17, 48, 0, 587, DateTimeKind.Local).AddTicks(6697), 50 }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "IsActive", "ModifiedBy", "ModifiedOn", "Name" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2025, 7, 29, 17, 48, 0, 228, DateTimeKind.Local).AddTicks(4901), true, 1, new DateTime(2025, 7, 29, 17, 48, 0, 228, DateTimeKind.Local).AddTicks(4903), "Admin" },
                    { 2, 1, new DateTime(2025, 7, 29, 17, 48, 0, 228, DateTimeKind.Local).AddTicks(4908), true, 1, new DateTime(2025, 7, 29, 17, 48, 0, 228, DateTimeKind.Local).AddTicks(4910), "HRManager" },
                    { 3, 1, new DateTime(2025, 7, 29, 17, 48, 0, 228, DateTimeKind.Local).AddTicks(4914), true, 1, new DateTime(2025, 7, 29, 17, 48, 0, 228, DateTimeKind.Local).AddTicks(4915), "HiringManager" },
                    { 4, 1, new DateTime(2025, 7, 29, 17, 48, 0, 228, DateTimeKind.Local).AddTicks(4918), true, 1, new DateTime(2025, 7, 29, 17, 48, 0, 228, DateTimeKind.Local).AddTicks(4919), "Interviewer" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "Email", "FirstName", "IsActive", "LastName", "ModifiedBy", "ModifiedOn", "Password", "Username" },
                values: new object[] { 1, 1, new DateTime(2025, 7, 29, 17, 48, 0, 581, DateTimeKind.Local).AddTicks(1471), "admin@jobportal.com", "FNadmin", true, "LNadmin", 1, new DateTime(2025, 7, 29, 17, 48, 0, 581, DateTimeKind.Local).AddTicks(1480), "$2a$11$5KDboCmr/qywLG0rf4hYkeFZq1HHWrAHULfVe.zTRXCpR7vaYkwsy", "admin" });

            migrationBuilder.InsertData(
                table: "UserRoleMappings",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "ModifiedBy", "ModifiedOn", "RoleId", "UserId" },
                values: new object[] { 1, 1, new DateTime(2025, 7, 29, 17, 48, 0, 581, DateTimeKind.Local).AddTicks(3118), 1, new DateTime(2025, 7, 29, 17, 48, 0, 581, DateTimeKind.Local).AddTicks(3123), 1, 1 });

            migrationBuilder.CreateIndex(
                name: "IX_ApplicantResumeMappings_ApplicantId",
                table: "ApplicantResumeMappings",
                column: "ApplicantId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicantResumeMappings_ResumeId",
                table: "ApplicantResumeMappings",
                column: "ResumeId");

            migrationBuilder.CreateIndex(
                name: "IX_Jobs_CreatedBy",
                table: "Jobs",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_JobStatusMapping_JobId",
                table: "JobStatusMapping",
                column: "JobId");

            migrationBuilder.CreateIndex(
                name: "IX_JobStatusMapping_MasterCodeId",
                table: "JobStatusMapping",
                column: "MasterCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_Roles_Name",
                table: "Roles",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserRoleMappings_RoleId",
                table: "UserRoleMappings",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRoleMappings_UserId_RoleId",
                table: "UserRoleMappings",
                columns: new[] { "UserId", "RoleId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ApplicantResumeMappings");

            migrationBuilder.DropTable(
                name: "JobStatusMapping");

            migrationBuilder.DropTable(
                name: "UserRoleMappings");

            migrationBuilder.DropTable(
                name: "Applicants");

            migrationBuilder.DropTable(
                name: "Resumes");

            migrationBuilder.DropTable(
                name: "Jobs");

            migrationBuilder.DropTable(
                name: "MasterCodes");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
