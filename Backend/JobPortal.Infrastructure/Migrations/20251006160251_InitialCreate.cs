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
                name: "MenuSeq",
                schema: "dbo",
                startValue: 9L);

            migrationBuilder.CreateSequence<int>(
                name: "PasswordResetTokenSeq",
                schema: "dbo");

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
                name: "RoleMenuMappingSeq",
                schema: "dbo",
                startValue: 16L);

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
                name: "Menus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, defaultValueSql: "NEXT VALUE FOR dbo.MenuSeq"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Route = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Icon = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ParentMenuId = table.Column<int>(type: "int", nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsUniversal = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Menus", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Menus_Menus_ParentMenuId",
                        column: x => x.ParentMenuId,
                        principalTable: "Menus",
                        principalColumn: "Id");
                });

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
                name: "RoleMenuMappings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, defaultValueSql: "NEXT VALUE FOR dbo.RoleMenuMappingSeq"),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    MenuId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoleMenuMappings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RoleMenuMappings_Menus_MenuId",
                        column: x => x.MenuId,
                        principalTable: "Menus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RoleMenuMappings_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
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
                    InterviewStart = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InterviewEnd = table.Column<DateTime>(type: "datetime2", nullable: true),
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
                    { 101, "Open", "JobStatus", 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6024), "Open", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6025), 10 },
                    { 102, "Closed", "JobStatus", 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6028), "Closed", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6029), 20 },
                    { 103, "OnHold", "JobStatus", 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6031), "OnHold", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6031), 30 },
                    { 104, "Applied", "ApplicationStatus", 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6061), "Applied", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6062), 10 },
                    { 105, "Interviewing", "ApplicationStatus", 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6064), "Interviewing", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6064), 20 },
                    { 106, "Selected", "ApplicationStatus", 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6066), "Selected", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6067), 30 },
                    { 107, "Rejected", "ApplicationStatus", 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6069), "Rejected", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6070), 40 },
                    { 108, "OfferSent", "ApplicationStatus", 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6073), "Offer Sent", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6073), 50 },
                    { 109, "Pending", "ApplicantEvaluation", 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6110), "Pending", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6111), 10 },
                    { 110, "Selected", "ApplicantEvaluation", 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6113), "Selected", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6114), 20 },
                    { 111, "Rejected", "ApplicantEvaluation", 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6116), "Rejected", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6116), 30 },
                    { 112, "Pending", "InterviewRound", 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6154), "Pending", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6155), 10 },
                    { 113, "Completed", "InterviewRound", 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6158), "Completed", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6159), 20 },
                    { 114, "FeedbackSubmitted", "InterviewRound", 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6173), "Feedback Submitted", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6174), 30 },
                    { 115, "Cancelled", "InterviewRound", 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6176), "Cancelled", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6178), 40 },
                    { 116, "Rescheduled", "InterviewRound", 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6180), "Rescheduled", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6181), 50 },
                    { 117, "NoShow", "InterviewRound", 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6183), "No Show", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6184), 60 }
                });

            migrationBuilder.InsertData(
                table: "Menus",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "Icon", "IsActive", "IsDeleted", "IsUniversal", "ModifiedBy", "ModifiedOn", "ParentMenuId", "Route", "SortOrder", "Title" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6255), "Home", true, false, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6256), null, "/dashboard", 10, "Dashboard" },
                    { 2, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6260), "Groups", true, false, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6261), null, "/mastercodes", 20, "Master Codes" },
                    { 3, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6263), "ManageAccounts", true, false, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6263), null, "/roles", 30, "Roles" },
                    { 4, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6265), "Groups", true, false, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6265), null, "/users", 40, "Users" },
                    { 5, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6267), "Work", true, false, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6268), null, "/jobs", 50, "Jobs" },
                    { 6, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6270), "Person", true, false, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6270), null, "/applicants", 60, "Applicants" },
                    { 7, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6272), "TransferWithinAStation", true, false, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6273), null, "/applicantevaluations", 70, "Applicants Evaluations" },
                    { 8, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6275), "ScheduleSend", true, false, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6275), null, "/interviews", 80, "Interviews" },
                    { 9, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6277), "Logout", true, false, true, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6278), null, "/logout", 9999, "Logout" }
                });

            migrationBuilder.InsertData(
                table: "Permissions",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "DisplayName", "IsActive", "IsDeleted", "ModifiedBy", "ModifiedOn", "Name" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5816), "USER - VIEWALL", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5817), "USER_VIEWALL" },
                    { 2, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5822), "USER - VIEW", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5822), "USER_VIEW" },
                    { 3, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5824), "USER - CREATE", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5824), "USER_CREATE" },
                    { 4, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5826), "USER - EDIT", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5826), "USER_EDIT" },
                    { 5, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5828), "USER - DELETE", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5828), "USER_DELETE" },
                    { 6, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5831), "JOB - VIEWALL", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5831), "JOB_VIEWALL" },
                    { 7, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5833), "JOB - VIEW", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5833), "JOB_VIEW" },
                    { 8, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5835), "JOB - CREATE", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5835), "JOB_CREATE" },
                    { 9, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5837), "JOB - EDIT", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5837), "JOB_EDIT" },
                    { 10, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5846), "JOB - DELETE", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5846), "JOB_DELETE" },
                    { 11, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5848), "JOB - SETSTATUS", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5848), "JOB_SETSTATUS" },
                    { 12, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5850), "APPLICANT - VIEWALL", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5850), "APPLICANT_VIEWALL" },
                    { 13, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5852), "APPLICANT - VIEW", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5853), "APPLICANT_VIEW" },
                    { 14, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5854), "APPLICANT - TRACK", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5855), "APPLICANT_TRACK" },
                    { 15, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5863), "APPLICANT - LINK", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5863), "APPLICANT_LINK" },
                    { 16, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5865), "APPLICANT - CREATE", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5866), "APPLICANT_CREATE" },
                    { 17, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5867), "APPLICANT - EDIT", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5868), "APPLICANT_EDIT" },
                    { 18, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5870), "APPLICANT - DELETE", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5870), "APPLICANT_DELETE" },
                    { 19, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5872), "RESUME - UPLOAD", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5873), "RESUME_UPLOAD" },
                    { 20, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5874), "RESUME - VIEW", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5875), "RESUME_VIEW" },
                    { 21, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5876), "RESUME - DOWNLOAD", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5877), "RESUME_DOWNLOAD" },
                    { 22, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5879), "COVERLETTER - UPLOAD", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5879), "COVERLETTER_UPLOAD" },
                    { 23, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5881), "COVERLETTER - VIEW", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5881), "COVERLETTER_VIEW" },
                    { 24, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5883), "COVERLETTER - DOWNLOAD", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5883), "COVERLETTER_DOWNLOAD" },
                    { 25, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5885), "INTERVIEWSCHEDULE - VIEWALL", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5886), "INTERVIEWSCHEDULE_VIEWALL" },
                    { 26, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5887), "INTERVIEWSCHEDULE - VIEW", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5888), "INTERVIEWSCHEDULE_VIEW" },
                    { 27, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5889), "INTERVIEWSCHEDULE  - FEEDBACK", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5890), "INTERVIEWSCHEDULE_FEEDBACK" },
                    { 28, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5892), "INTERVIEWSCHEDULE - CREATE", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5892), "INTERVIEWSCHEDULE_CREATE" },
                    { 29, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5894), "INTERVIEWSCHEDULE - UPDATE", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5894), "INTERVIEWSCHEDULE_UPDATE" },
                    { 30, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5896), "INTERVIEWSCHEDULE - DELETE", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5896), "INTERVIEWSCHEDULE_DELETE" },
                    { 31, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5898), "REPORT - VIEWOPENPOSITION", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5899), "REPORT_VIEWOPENPOSITION" },
                    { 32, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5900), "MASTERCODE - VIEWALL", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5901), "MASTERCODE_VIEWALL" },
                    { 33, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5903), "MASTERCODE - CREATE", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5903), "MASTERCODE_CREATE" },
                    { 34, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5905), "MASTERCODE - UPDATE", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5906), "MASTERCODE_UPDATE" },
                    { 35, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5907), "MASTERCODE - DELETE", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5908), "MASTERCODE_DELETE" },
                    { 36, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5909), "ROLE - VIEWALL", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5910), "ROLE_VIEWALL" },
                    { 37, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5912), "ROLE - VIEW", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5912), "ROLE_VIEW" },
                    { 38, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5914), "ROLE - CREATE", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5914), "ROLE_CREATE" },
                    { 39, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5916), "ROLE - UPDATE", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5916), "ROLE_UPDATE" },
                    { 40, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5918), "ROLE - DELETE", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5919), "ROLE_DELETE" },
                    { 41, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5920), "APPLICANTEVALUATION - VIEWALL", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5921), "APPLICANTEVALUATION_VIEWALL" },
                    { 42, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5922), "APPLICANTEVALUATION - VIEW", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5923), "APPLICANTEVALUATION_VIEW" },
                    { 43, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5925), "APPLICANTEVALUATION - ASSIGN", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5925), "APPLICANTEVALUATION_ASSIGN" },
                    { 44, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5927), "APPLICANTEVALUATION - UPDATE", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5927), "APPLICANTEVALUATION_UPDATE" },
                    { 45, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5929), "APPLICANTEVALUATION - DELETE", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5929), "APPLICANTEVALUATION_DELETE" },
                    { 46, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5931), "MASTERCODE - VIEW", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5931), "MASTERCODE_VIEW" }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "DisplayName", "IsActive", "IsDeleted", "ModifiedBy", "ModifiedOn", "Name" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5370), "Admin", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5371), "Admin" },
                    { 2, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5376), "HR Manager", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5376), "HRManager" },
                    { 3, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5378), "Hiring Manager", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5378), "HiringManager" },
                    { 4, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5380), "Interviewer", true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5381), "Interviewer" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "Email", "FirstName", "IsActive", "IsDeleted", "LastName", "ModifiedBy", "ModifiedOn", "Password", "Username" },
                values: new object[] { 1, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(4506), "admin@jobportal.com", "First admin user", true, false, "Last admin user", 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(4511), "$2a$11$U.zpgSBJBzInNHyMHWTIeuVpPiUptqeaWRflcD6XipnEbIGnJnseC", "JP@Admin" });

            migrationBuilder.InsertData(
                table: "RoleMenuMappings",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "IsDeleted", "MenuId", "ModifiedBy", "ModifiedOn", "RoleId" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6394), false, 1, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6395), 1 },
                    { 2, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6399), false, 2, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6399), 1 },
                    { 3, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6401), false, 3, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6402), 1 },
                    { 4, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6404), false, 4, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6404), 1 },
                    { 5, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6406), false, 5, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6407), 1 },
                    { 6, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6409), false, 6, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6409), 1 },
                    { 7, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6411), false, 7, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6412), 1 },
                    { 8, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6414), false, 8, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6414), 1 },
                    { 9, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6416), false, 9, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6417), 1 },
                    { 10, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6419), false, 1, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6420), 2 },
                    { 11, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6422), false, 5, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6423), 2 },
                    { 12, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6425), false, 6, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6425), 2 },
                    { 13, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6427), false, 7, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6428), 2 },
                    { 14, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6431), false, 8, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6432), 2 },
                    { 15, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6434), false, 9, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6435), 2 },
                    { 16, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6437), false, 1, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6438), 3 },
                    { 17, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6440), false, 5, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6440), 3 },
                    { 18, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6443), false, 6, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6443), 3 },
                    { 19, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6445), false, 7, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6446), 3 },
                    { 20, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6448), false, 9, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6448), 3 },
                    { 21, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6450), false, 1, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6451), 4 },
                    { 22, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6453), false, 5, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6453), 4 },
                    { 23, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6455), false, 7, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6456), 4 },
                    { 24, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6458), false, 8, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6458), 4 },
                    { 25, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6460), false, 9, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(6461), 4 }
                });

            migrationBuilder.InsertData(
                table: "RolePermissionMappings",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "IsActive", "IsDeleted", "ModifiedBy", "ModifiedOn", "PermissionId", "RoleId" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5477), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5478), 1, 1 },
                    { 2, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5481), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5491), 2, 1 },
                    { 3, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5498), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5499), 3, 1 },
                    { 4, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5500), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5501), 4, 1 },
                    { 5, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5502), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5503), 5, 1 },
                    { 6, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5513), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5514), 6, 1 },
                    { 7, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5515), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5516), 7, 1 },
                    { 8, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5517), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5518), 8, 1 },
                    { 9, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5519), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5520), 9, 1 },
                    { 10, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5522), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5522), 10, 1 },
                    { 11, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5524), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5524), 11, 1 },
                    { 12, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5526), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5526), 12, 1 },
                    { 13, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5528), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5528), 13, 1 },
                    { 14, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5530), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5530), 14, 1 },
                    { 15, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5532), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5532), 15, 1 },
                    { 16, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5534), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5534), 16, 1 },
                    { 17, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5536), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5536), 17, 1 },
                    { 18, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5538), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5539), 18, 1 },
                    { 19, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5540), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5541), 19, 1 },
                    { 20, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5542), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5542), 20, 1 },
                    { 21, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5544), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5544), 21, 1 },
                    { 22, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5546), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5546), 22, 1 },
                    { 23, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5548), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5548), 23, 1 },
                    { 24, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5550), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5550), 24, 1 },
                    { 25, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5552), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5552), 25, 1 },
                    { 26, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5554), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5554), 26, 1 },
                    { 27, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5556), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5556), 27, 1 },
                    { 28, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5558), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5558), 28, 1 },
                    { 29, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5560), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5560), 29, 1 },
                    { 30, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5562), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5562), 30, 1 },
                    { 31, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5564), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5564), 31, 1 },
                    { 32, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5566), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5566), 32, 1 },
                    { 33, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5568), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5568), 33, 1 },
                    { 34, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5570), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5571), 34, 1 },
                    { 35, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5572), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5573), 35, 1 },
                    { 36, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5574), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5575), 36, 1 },
                    { 37, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5602), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5603), 37, 1 },
                    { 38, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5604), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5605), 38, 1 },
                    { 39, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5606), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5607), 39, 1 },
                    { 40, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5608), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5609), 40, 1 },
                    { 41, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5610), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5611), 41, 1 },
                    { 42, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5612), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5613), 42, 1 },
                    { 43, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5614), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5615), 43, 1 },
                    { 44, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5616), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5617), 44, 1 },
                    { 45, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5618), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5619), 45, 1 },
                    { 46, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5620), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5620), 46, 1 },
                    { 47, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5622), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5622), 6, 2 },
                    { 48, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5624), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5624), 7, 2 },
                    { 49, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5626), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5626), 8, 2 },
                    { 50, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5628), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5628), 9, 2 },
                    { 51, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5630), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5630), 11, 2 },
                    { 52, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5632), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5632), 12, 2 },
                    { 53, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5634), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5634), 13, 2 },
                    { 54, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5636), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5636), 14, 2 },
                    { 55, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5638), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5638), 15, 2 },
                    { 56, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5640), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5640), 16, 2 },
                    { 57, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5642), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5642), 17, 2 },
                    { 58, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5644), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5644), 19, 2 },
                    { 59, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5646), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5646), 20, 2 },
                    { 60, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5648), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5648), 21, 2 },
                    { 61, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5650), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5650), 22, 2 },
                    { 62, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5652), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5652), 23, 2 },
                    { 63, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5654), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5654), 24, 2 },
                    { 64, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5656), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5656), 25, 2 },
                    { 65, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5658), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5658), 26, 2 },
                    { 66, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5660), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5661), 28, 2 },
                    { 67, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5662), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5663), 29, 2 },
                    { 68, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5664), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5665), 31, 2 },
                    { 69, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5666), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5666), 41, 2 },
                    { 70, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5668), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5668), 42, 2 },
                    { 71, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5670), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5670), 43, 2 },
                    { 72, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5672), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5672), 6, 3 },
                    { 73, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5674), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5674), 7, 3 },
                    { 74, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5676), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5676), 12, 3 },
                    { 75, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5678), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5678), 13, 3 },
                    { 76, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5680), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5680), 41, 3 },
                    { 77, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5682), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5682), 42, 3 },
                    { 78, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5684), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5684), 44, 3 },
                    { 79, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5686), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5686), 6, 4 },
                    { 80, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5688), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5688), 7, 4 },
                    { 81, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5690), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5690), 25, 4 },
                    { 82, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5692), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5692), 26, 4 },
                    { 83, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5694), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5694), 27, 4 },
                    { 84, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5696), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5696), 41, 4 },
                    { 85, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5698), true, false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5698), 42, 4 }
                });

            migrationBuilder.InsertData(
                table: "UserRoleMappings",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "IsDeleted", "ModifiedBy", "ModifiedOn", "RoleId", "UserId" },
                values: new object[] { 1, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5279), false, 1, new DateTime(2025, 10, 6, 21, 32, 50, 901, DateTimeKind.Local).AddTicks(5280), 1, 1 });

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
                name: "IX_Menus_ParentMenuId",
                table: "Menus",
                column: "ParentMenuId");

            migrationBuilder.CreateIndex(
                name: "IX_Menus_Title",
                table: "Menus",
                column: "Title",
                unique: true);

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
                name: "IX_RoleMenuMappings_MenuId",
                table: "RoleMenuMappings",
                column: "MenuId");

            migrationBuilder.CreateIndex(
                name: "IX_RoleMenuMappings_RoleId_MenuId",
                table: "RoleMenuMappings",
                columns: new[] { "RoleId", "MenuId" },
                unique: true);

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
                name: "PasswordResetToken");

            migrationBuilder.DropTable(
                name: "RefreshTokens");

            migrationBuilder.DropTable(
                name: "RoleMenuMappings");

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
                name: "Menus");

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
                name: "MenuSeq",
                schema: "dbo");

            migrationBuilder.DropSequence(
                name: "PasswordResetTokenSeq",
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
                name: "RoleMenuMappingSeq",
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
