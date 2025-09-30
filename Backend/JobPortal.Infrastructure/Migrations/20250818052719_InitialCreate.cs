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
            migrationBuilder.EnsureSchema(
                name: "dbo");

            migrationBuilder.CreateSequence<int>(
                name: "ApplicantCoverLetterMappingSeq",
                schema: "dbo");

            migrationBuilder.CreateSequence<int>(
                name: "ApplicantEvaluationSeq",
                schema: "dbo");

            migrationBuilder.CreateSequence<int>(
                name: "ApplicantJobMappingSeq",
                schema: "dbo");

            migrationBuilder.CreateSequence<int>(
                name: "ApplicantResumeMappingSeq",
                schema: "dbo");

            migrationBuilder.CreateSequence<int>(
                name: "ApplicantSeq",
                schema: "dbo");

            migrationBuilder.CreateSequence<int>(
                name: "CoverLetterSeq",
                schema: "dbo");

            migrationBuilder.CreateSequence<int>(
                name: "InterviewRoundSeq",
                schema: "dbo");

            migrationBuilder.CreateSequence<int>(
                name: "InterviewScheduleSeq",
                schema: "dbo");

            migrationBuilder.CreateSequence<int>(
                name: "JobSeq",
                schema: "dbo");

            migrationBuilder.CreateSequence<int>(
                name: "JobStatusMappingSeq",
                schema: "dbo");

            migrationBuilder.CreateSequence<int>(
                name: "MasterCodeSeq",
                schema: "dbo",
                startValue: 118L);

            migrationBuilder.CreateSequence<int>(
                name: "PermissionSeq",
                schema: "dbo",
                startValue: 46L);

            migrationBuilder.CreateSequence<int>(
                name: "RefreshTokenSeq",
                schema: "dbo");

            migrationBuilder.CreateSequence<int>(
                name: "ResumeSeq",
                schema: "dbo");

            migrationBuilder.CreateSequence<int>(
                name: "RolePermissionMappingSeq",
                schema: "dbo",
                startValue: 49L);

            migrationBuilder.CreateSequence<int>(
                name: "RoleSeq",
                schema: "dbo",
                startValue: 5L);

            migrationBuilder.CreateSequence<int>(
                name: "UserRoleMappingSeq",
                schema: "dbo",
                startValue: 2L);

            migrationBuilder.CreateSequence<int>(
                name: "UserSeq",
                schema: "dbo",
                startValue: 2L);

            migrationBuilder.CreateTable(
                name: "Applicants",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, defaultValueSql: "NEXT VALUE FOR dbo.ApplicantSeq"),
                    FirstName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    MiddleName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TechnologyStack = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TotalExperience = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Applicants", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CoverLetters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, defaultValueSql: "NEXT VALUE FOR dbo.CoverLetterSeq"),
                    FilePath = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CoverLetters", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MasterCodes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, defaultValueSql: "NEXT VALUE FOR dbo.MasterCodeSeq"),
                    CodeType = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CodeName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MasterCodes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Permissions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, defaultValueSql: "NEXT VALUE FOR dbo.PermissionSeq"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permissions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Resumes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, defaultValueSql: "NEXT VALUE FOR dbo.ResumeSeq"),
                    FilePath = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Resumes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, defaultValueSql: "NEXT VALUE FOR dbo.RoleSeq"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, defaultValueSql: "NEXT VALUE FOR dbo.UserSeq"),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ApplicantCoverLetterMappings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, defaultValueSql: "NEXT VALUE FOR dbo.ApplicantCoverLetterMappingSeq"),
                    ApplicantId = table.Column<int>(type: "int", nullable: false),
                    CoverLetterId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicantCoverLetterMappings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ApplicantCoverLetterMappings_Applicants_ApplicantId",
                        column: x => x.ApplicantId,
                        principalTable: "Applicants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ApplicantCoverLetterMappings_CoverLetters_CoverLetterId",
                        column: x => x.CoverLetterId,
                        principalTable: "CoverLetters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ApplicantResumeMappings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, defaultValueSql: "NEXT VALUE FOR dbo.ApplicantResumeMappingSeq"),
                    ApplicantId = table.Column<int>(type: "int", nullable: false),
                    ResumeId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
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
                name: "RolePermissionMappings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, defaultValueSql: "NEXT VALUE FOR dbo.RolePermissionMappingSeq"),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    PermissionId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RolePermissionMappings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RolePermissionMappings_Permissions_PermissionId",
                        column: x => x.PermissionId,
                        principalTable: "Permissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RolePermissionMappings_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Jobs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, defaultValueSql: "NEXT VALUE FOR dbo.JobSeq"),
                    JobCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Department = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Location = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    JobDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Salary = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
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
                name: "RefreshTokens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, defaultValueSql: "NEXT VALUE FOR dbo.RefreshTokenSeq"),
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

            migrationBuilder.CreateTable(
                name: "UserRoleMappings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, defaultValueSql: "NEXT VALUE FOR dbo.UserRoleMappingSeq"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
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
                name: "ApplicantEvaluations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, defaultValueSql: "NEXT VALUE FOR dbo.ApplicantEvaluationSeq"),
                    HiringManagerId = table.Column<int>(type: "int", nullable: false),
                    ApplicantId = table.Column<int>(type: "int", nullable: false),
                    JobId = table.Column<int>(type: "int", nullable: false),
                    StatusCodeId = table.Column<int>(type: "int", nullable: false),
                    RejectionReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicantEvaluations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ApplicantEvaluations_Applicants_ApplicantId",
                        column: x => x.ApplicantId,
                        principalTable: "Applicants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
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

            migrationBuilder.CreateTable(
                name: "ApplicantJobMappings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, defaultValueSql: "NEXT VALUE FOR dbo.ApplicantJobMappingSeq"),
                    ApplicantId = table.Column<int>(type: "int", nullable: false),
                    JobId = table.Column<int>(type: "int", nullable: false),
                    StatusCodeId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicantJobMappings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ApplicantJobMappings_Applicants_ApplicantId",
                        column: x => x.ApplicantId,
                        principalTable: "Applicants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ApplicantJobMappings_Jobs_JobId",
                        column: x => x.JobId,
                        principalTable: "Jobs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ApplicantJobMappings_MasterCodes_StatusCodeId",
                        column: x => x.StatusCodeId,
                        principalTable: "MasterCodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "JobStatusMapping",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, defaultValueSql: "NEXT VALUE FOR dbo.JobStatusMappingSeq"),
                    JobId = table.Column<int>(type: "int", nullable: false),
                    MasterCodeId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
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

            migrationBuilder.CreateTable(
                name: "InterviewSchedules",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, defaultValueSql: "NEXT VALUE FOR dbo.InterviewScheduleSeq"),
                    ApplicantId = table.Column<int>(type: "int", nullable: false),
                    JobId = table.Column<int>(type: "int", nullable: false),
                    ApplicantEvaluationId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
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
                });

            migrationBuilder.CreateTable(
                name: "InterviewRounds",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, defaultValueSql: "NEXT VALUE FOR dbo.InterviewRoundSeq"),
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
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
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
                        name: "FK_InterviewRounds_MasterCodes_StatusCodeId",
                        column: x => x.StatusCodeId,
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

            migrationBuilder.InsertData(
                table: "MasterCodes",
                columns: new[] { "Id", "CodeName", "CodeType", "CreatedBy", "CreatedOn", "DisplayName", "IsActive", "IsDeleted", "ModifiedBy", "ModifiedOn", "SortOrder" },
                values: new object[,]
                {
                    { 101, "Open", "JobStatus", 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2486), "Open", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2487), 10 },
                    { 102, "Closed", "JobStatus", 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2490), "Closed", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2490), 20 },
                    { 103, "OnHold", "JobStatus", 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2493), "OnHold", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2493), 30 },
                    { 104, "Applied", "ApplicationStatus", 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2524), "Applied", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2525), 10 },
                    { 105, "Interviewing", "ApplicationStatus", 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2527), "Interviewing", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2528), 20 },
                    { 106, "Selected", "ApplicationStatus", 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2530), "Selected", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2530), 30 },
                    { 107, "Rejected", "ApplicationStatus", 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2532), "Rejected", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2533), 40 },
                    { 108, "OfferSent", "ApplicationStatus", 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2535), "Offer Sent", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2536), 50 },
                    { 109, "Pending", "ApplicantEvaluation", 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2560), "Pending", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2561), 10 },
                    { 110, "Selected", "ApplicantEvaluation", 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2563), "Selected", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2564), 20 },
                    { 111, "Rejected", "ApplicantEvaluation", 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2566), "Rejected", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2567), 30 },
                    { 112, "Pending", "InterviewRound", 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2590), "Pending", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2591), 10 },
                    { 113, "Completed", "InterviewRound", 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2593), "Completed", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2594), 20 },
                    { 114, "FeedbackSumbitted", "InterviewRound", 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2596), "Feedback Submitted", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2596), 30 },
                    { 115, "Cancelled", "InterviewRound", 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2599), "Cancelled", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2599), 40 },
                    { 116, "Rescheduled", "InterviewRound", 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2601), "Rescheduled", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2602), 50 },
                    { 117, "NoShow", "InterviewRound", 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2604), "No Show", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2604), 60 }
                });

            migrationBuilder.InsertData(
                table: "Permissions",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "DisplayName", "IsActive", "IsDeleted", "ModifiedBy", "ModifiedOn", "Name" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2020), "ViewAll", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2021), "User.GetAllUsers" },
                    { 2, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2023), "View", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2024), "User.GetByUserId" },
                    { 3, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2026), "Create", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2027), "User.AddUser" },
                    { 4, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2029), "Edit", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2029), "User.UpdateUser" },
                    { 5, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2031), "Delete", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2032), "User.DeleteUser" },
                    { 6, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2080), "ViewAll", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2081), "Job.GetAllFilterJobOpening" },
                    { 7, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2083), "View", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2083), "Job.GetJobById" },
                    { 8, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2085), "Create", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2086), "Job.AddJobs" },
                    { 9, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2088), "Edit", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2088), "Job.UpdateJobs" },
                    { 10, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2090), "Delete", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2091), "Job.DeleteJobs" },
                    { 11, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2093), "SetStatus", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2093), "Job.SetJobStatus" },
                    { 12, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2204), "ViewAll", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2205), "Applicant.GetAllApplicants" },
                    { 13, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2209), "View", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2210), "Applicant.GetApplicantById" },
                    { 14, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2212), "Track", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2212), "Applicant.TrackApplicantProgress" },
                    { 15, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2214), "Link", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2215), "Applicant.LinkApplicant" },
                    { 16, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2217), "Create", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2217), "Applicant.AddApplicant" },
                    { 17, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2227), "Edit", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2228), "Applicant.UpdateApplicant" },
                    { 18, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2231), "Delete", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2232), "Applicant.DeleteApplicant" },
                    { 19, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2269), "Upload", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2269), "Resume.UploadResume" },
                    { 20, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2271), "View", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2272), "Resume.ViewResume" },
                    { 21, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2274), "Download", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2275), "Resume.DownloadResume" },
                    { 22, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2277), "Upload", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2277), "CoverLetter.UploadCoverLetter" },
                    { 23, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2279), "View", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2280), "CoverLetter.ViewCoverLetter" },
                    { 24, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2282), "Download", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2282), "CoverLetter.DownloadCoverLetter" },
                    { 25, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2306), "ViewAll", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2307), "InterviewSchedule.GetAllInterviewSchedule" },
                    { 26, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2309), "View", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2310), "InterviewSchedule.GetInterviewSchedules" },
                    { 27, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2312), "Feedback", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2312), "InterviewSchedule.AddRoundFeedbackAndRating" },
                    { 28, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2314), "Create", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2315), "InterviewSchedule.ScheduleInterview" },
                    { 29, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2317), "Update", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2317), "InterviewSchedule.UpdateInterviewRound" },
                    { 30, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2319), "Delete", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2320), "InterviewSchedule.DeleteInterviewRound" },
                    { 31, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2345), "ViewOpenPosition", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2346), "Report.GetOpenPositionsReport" },
                    { 32, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2367), "View", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2368), "MasterCode.GetMasterCodes" },
                    { 33, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2370), "Create", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2371), "MasterCode.AddMasterCode" },
                    { 34, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2373), "Update", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2373), "MasterCode.UpdateMasterCode" },
                    { 35, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2375), "Delete", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2376), "MasterCode.DeleteMasterCode" },
                    { 36, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2399), "ViewAll", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2400), "Role.GetAllRolesWithPermissions" },
                    { 37, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2402), "View", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2403), "Role.GetByRoleIdWithPermissions" },
                    { 38, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2405), "Create", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2405), "Role.AddRoleWithPermission" },
                    { 39, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2407), "Update", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2408), "Role.UpdateRoleAndPermission" },
                    { 40, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2410), "Delete", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2410), "Role.DeleteRoleAndPermission" },
                    { 41, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2433), "ViewAll", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2434), "ApplicantEvaluation.GetAllApplicantEvaluation" },
                    { 42, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2436), "View", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2437), "ApplicantEvaluation.GetApplicantEvaluation" },
                    { 43, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2439), "Assign", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2439), "ApplicantEvaluation.AssignHiringManager" },
                    { 44, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2441), "Update", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2442), "ApplicantEvaluation.UpdateApplicantEvaluation" },
                    { 45, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2444), "Delete", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2444), "ApplicantEvaluation.DeleteApplicantEvaluation" }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "DisplayName", "IsActive", "IsDeleted", "ModifiedBy", "ModifiedOn", "Name" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1370), "Admin", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1371), "Admin" },
                    { 2, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1374), "HR Manager", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1374), "HRManager" },
                    { 3, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1377), "Hiring Manager", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1377), "HiringManager" },
                    { 4, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1379), "Interviewer", true, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1380), "Interviewer" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "Email", "FirstName", "IsActive", "IsDeleted", "LastName", "ModifiedBy", "ModifiedOn", "Password", "Username" },
                values: new object[] { 1, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(218), "admin@jobportal.com", "FNadmin", true, false, "LNadmin", 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(242), "$2a$11$uC4HNk2ilBZrkgHDMulo2ew5DtuGfwgwrbrkA9Jia7HFA2JjYmdUe", "admin" });

            migrationBuilder.InsertData(
                table: "RolePermissionMappings",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "IsActive", "IsDeleted", "ModifiedBy", "ModifiedOn", "PermissionId", "RoleId" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1456), false, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1457), 1, 1 },
                    { 2, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1459), false, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1474), 2, 1 },
                    { 3, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1490), false, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1490), 3, 1 },
                    { 4, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1492), false, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1493), 4, 1 },
                    { 5, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1494), false, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1495), 5, 1 },
                    { 6, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1563), false, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1563), 6, 2 },
                    { 7, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1565), false, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1566), 7, 2 },
                    { 8, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1568), false, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1568), 8, 2 },
                    { 9, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1570), false, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1571), 9, 2 },
                    { 10, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1572), false, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1573), 10, 2 },
                    { 11, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1575), false, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1575), 11, 3 },
                    { 12, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1608), false, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1608), 12, 3 },
                    { 13, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1610), false, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1611), 13, 3 },
                    { 14, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1612), false, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1613), 14, 3 },
                    { 15, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1615), false, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1615), 15, 3 },
                    { 16, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1617), false, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1617), 16, 3 },
                    { 17, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1619), false, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1620), 17, 3 },
                    { 18, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1645), false, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1645), 18, 3 },
                    { 19, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1708), false, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1708), 19, 3 },
                    { 20, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1710), false, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1711), 20, 3 },
                    { 21, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1712), false, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1713), 21, 3 },
                    { 22, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1715), false, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1715), 22, 3 },
                    { 23, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1717), false, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1717), 23, 3 },
                    { 24, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1719), false, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1720), 24, 3 },
                    { 25, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1752), false, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1754), 25, 3 },
                    { 26, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1756), false, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1756), 26, 3 },
                    { 27, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1758), false, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1758), 27, 3 },
                    { 28, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1760), false, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1761), 28, 3 },
                    { 29, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1764), false, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1764), 29, 3 },
                    { 30, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1766), false, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1767), 30, 3 },
                    { 31, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1805), false, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1806), 31, 3 },
                    { 32, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1827), false, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1828), 32, 1 },
                    { 33, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1830), false, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1830), 33, 1 },
                    { 34, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1832), false, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1833), 34, 1 },
                    { 35, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1834), false, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1835), 35, 1 },
                    { 36, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1908), false, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1909), 36, 1 },
                    { 37, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1911), false, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1911), 37, 1 },
                    { 38, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1913), false, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1914), 38, 1 },
                    { 39, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1915), false, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1916), 39, 1 },
                    { 40, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1917), false, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1918), 40, 1 },
                    { 41, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1945), false, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1945), 41, 1 },
                    { 42, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1947), false, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1948), 42, 1 },
                    { 43, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1949), false, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1950), 43, 1 },
                    { 44, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1952), false, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1952), 44, 1 },
                    { 45, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1954), false, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1954), 45, 1 },
                    { 46, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1978), false, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1978), 8, 1 },
                    { 47, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1981), false, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1981), 27, 4 },
                    { 48, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1983), false, false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1983), 31, 1 }
                });

            migrationBuilder.InsertData(
                table: "UserRoleMappings",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "IsDeleted", "ModifiedBy", "ModifiedOn", "RoleId", "UserId" },
                values: new object[] { 1, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1279), false, 1, new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1279), 1, 1 });

            migrationBuilder.CreateIndex(
                name: "IX_ApplicantCoverLetterMappings_ApplicantId",
                table: "ApplicantCoverLetterMappings",
                column: "ApplicantId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicantCoverLetterMappings_CoverLetterId",
                table: "ApplicantCoverLetterMappings",
                column: "CoverLetterId");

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

            migrationBuilder.CreateIndex(
                name: "IX_ApplicantJobMappings_ApplicantId_JobId_StatusCodeId",
                table: "ApplicantJobMappings",
                columns: new[] { "ApplicantId", "JobId", "StatusCodeId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ApplicantJobMappings_JobId",
                table: "ApplicantJobMappings",
                column: "JobId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicantJobMappings_StatusCodeId",
                table: "ApplicantJobMappings",
                column: "StatusCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicantResumeMappings_ApplicantId",
                table: "ApplicantResumeMappings",
                column: "ApplicantId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicantResumeMappings_ResumeId",
                table: "ApplicantResumeMappings",
                column: "ResumeId");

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

            migrationBuilder.CreateIndex(
                name: "IX_InterviewRounds_InterviewerId",
                table: "InterviewRounds",
                column: "InterviewerId");

            migrationBuilder.CreateIndex(
                name: "IX_InterviewRounds_InterviewScheduleId",
                table: "InterviewRounds",
                column: "InterviewScheduleId");

            migrationBuilder.CreateIndex(
                name: "IX_InterviewRounds_StatusCodeId",
                table: "InterviewRounds",
                column: "StatusCodeId");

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
                name: "IX_Jobs_CreatedBy",
                table: "Jobs",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Jobs_JobCode",
                table: "Jobs",
                column: "JobCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_JobStatusMapping_JobId",
                table: "JobStatusMapping",
                column: "JobId");

            migrationBuilder.CreateIndex(
                name: "IX_JobStatusMapping_MasterCodeId",
                table: "JobStatusMapping",
                column: "MasterCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_Permissions_Name",
                table: "Permissions",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_UserId",
                table: "RefreshTokens",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_RolePermissionMappings_PermissionId",
                table: "RolePermissionMappings",
                column: "PermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_RolePermissionMappings_RoleId_PermissionId",
                table: "RolePermissionMappings",
                columns: new[] { "RoleId", "PermissionId" },
                unique: true);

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
                name: "ApplicantCoverLetterMappings");

            migrationBuilder.DropTable(
                name: "ApplicantJobMappings");

            migrationBuilder.DropTable(
                name: "ApplicantResumeMappings");

            migrationBuilder.DropTable(
                name: "InterviewRounds");

            migrationBuilder.DropTable(
                name: "JobStatusMapping");

            migrationBuilder.DropTable(
                name: "RefreshTokens");

            migrationBuilder.DropTable(
                name: "RolePermissionMappings");

            migrationBuilder.DropTable(
                name: "UserRoleMappings");

            migrationBuilder.DropTable(
                name: "CoverLetters");

            migrationBuilder.DropTable(
                name: "Resumes");

            migrationBuilder.DropTable(
                name: "InterviewSchedules");

            migrationBuilder.DropTable(
                name: "Permissions");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "ApplicantEvaluations");

            migrationBuilder.DropTable(
                name: "Applicants");

            migrationBuilder.DropTable(
                name: "Jobs");

            migrationBuilder.DropTable(
                name: "MasterCodes");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropSequence(
                name: "ApplicantCoverLetterMappingSeq",
                schema: "dbo");

            migrationBuilder.DropSequence(
                name: "ApplicantEvaluationSeq",
                schema: "dbo");

            migrationBuilder.DropSequence(
                name: "ApplicantJobMappingSeq",
                schema: "dbo");

            migrationBuilder.DropSequence(
                name: "ApplicantResumeMappingSeq",
                schema: "dbo");

            migrationBuilder.DropSequence(
                name: "ApplicantSeq",
                schema: "dbo");

            migrationBuilder.DropSequence(
                name: "CoverLetterSeq",
                schema: "dbo");

            migrationBuilder.DropSequence(
                name: "InterviewRoundSeq",
                schema: "dbo");

            migrationBuilder.DropSequence(
                name: "InterviewScheduleSeq",
                schema: "dbo");

            migrationBuilder.DropSequence(
                name: "JobSeq",
                schema: "dbo");

            migrationBuilder.DropSequence(
                name: "JobStatusMappingSeq",
                schema: "dbo");

            migrationBuilder.DropSequence(
                name: "MasterCodeSeq",
                schema: "dbo");

            migrationBuilder.DropSequence(
                name: "PermissionSeq",
                schema: "dbo");

            migrationBuilder.DropSequence(
                name: "RefreshTokenSeq",
                schema: "dbo");

            migrationBuilder.DropSequence(
                name: "ResumeSeq",
                schema: "dbo");

            migrationBuilder.DropSequence(
                name: "RolePermissionMappingSeq",
                schema: "dbo");

            migrationBuilder.DropSequence(
                name: "RoleSeq",
                schema: "dbo");

            migrationBuilder.DropSequence(
                name: "UserRoleMappingSeq",
                schema: "dbo");

            migrationBuilder.DropSequence(
                name: "UserSeq",
                schema: "dbo");
        }
    }
}
