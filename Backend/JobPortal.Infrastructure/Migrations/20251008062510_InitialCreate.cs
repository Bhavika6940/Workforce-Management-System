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
                    AlternatePhone = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    { 101, "Open", "JobStatus", 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(908), "Open", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(909), 10 },
                    { 102, "Closed", "JobStatus", 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(911), "Closed", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(912), 20 },
                    { 103, "OnHold", "JobStatus", 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(914), "OnHold", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(914), 30 },
                    { 104, "Applied", "ApplicationStatus", 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(936), "Applied", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(936), 10 },
                    { 105, "Interviewing", "ApplicationStatus", 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(938), "Interviewing", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(938), 20 },
                    { 106, "Selected", "ApplicationStatus", 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(940), "Selected", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(940), 30 },
                    { 107, "Rejected", "ApplicationStatus", 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(942), "Rejected", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(943), 40 },
                    { 108, "OfferSent", "ApplicationStatus", 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(944), "Offer Sent", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(945), 50 },
                    { 109, "Pending", "ApplicantEvaluation", 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(969), "Pending", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(970), 10 },
                    { 110, "Selected", "ApplicantEvaluation", 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(971), "Selected", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(972), 20 },
                    { 111, "Rejected", "ApplicantEvaluation", 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(974), "Rejected", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(974), 30 },
                    { 112, "Pending", "InterviewRound", 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1012), "Pending", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1013), 10 },
                    { 113, "Completed", "InterviewRound", 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1015), "Completed", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1015), 20 },
                    { 114, "FeedbackSubmitted", "InterviewRound", 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1017), "Feedback Submitted", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1017), 30 },
                    { 115, "Cancelled", "InterviewRound", 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1019), "Cancelled", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1019), 40 },
                    { 116, "Rescheduled", "InterviewRound", 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1021), "Rescheduled", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1022), 50 },
                    { 117, "NoShow", "InterviewRound", 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1023), "No Show", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1024), 60 }
                });

            migrationBuilder.InsertData(
                table: "Menus",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "Icon", "IsActive", "IsDeleted", "IsUniversal", "ModifiedBy", "ModifiedOn", "ParentMenuId", "Route", "SortOrder", "Title" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1081), "Home", true, false, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1082), null, "/dashboard", 10, "Dashboard" },
                    { 2, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1085), "Groups", true, false, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1086), null, "/mastercodes", 20, "Master Codes" },
                    { 3, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1088), "ManageAccounts", true, false, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1088), null, "/roles", 30, "Roles" },
                    { 4, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1090), "Groups", true, false, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1090), null, "/users", 40, "Users" },
                    { 5, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1092), "Work", true, false, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1093), null, "/jobs", 50, "Jobs" },
                    { 6, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1095), "Person", true, false, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1095), null, "/applicants", 60, "Applicants" },
                    { 7, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1097), "TransferWithinAStation", true, false, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1098), null, "/applicantevaluations", 70, "Applicants Evaluations" },
                    { 8, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1100), "ScheduleSend", true, false, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1100), null, "/interviews", 80, "Interviews" },
                    { 9, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1102), "Logout", true, false, true, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1102), null, "/logout", 9999, "Logout" }
                });

            migrationBuilder.InsertData(
                table: "Permissions",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "DisplayName", "IsActive", "IsDeleted", "ModifiedBy", "ModifiedOn", "Name" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(685), "USER - VIEWALL", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(686), "USER_VIEWALL" },
                    { 2, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(689), "USER - VIEW", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(690), "USER_VIEW" },
                    { 3, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(692), "USER - CREATE", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(692), "USER_CREATE" },
                    { 4, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(694), "USER - EDIT", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(694), "USER_EDIT" },
                    { 5, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(696), "USER - DELETE", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(696), "USER_DELETE" },
                    { 6, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(705), "JOB - VIEWALL", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(705), "JOB_VIEWALL" },
                    { 7, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(707), "JOB - VIEW", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(707), "JOB_VIEW" },
                    { 8, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(709), "JOB - CREATE", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(710), "JOB_CREATE" },
                    { 9, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(711), "JOB - EDIT", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(712), "JOB_EDIT" },
                    { 10, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(714), "JOB - DELETE", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(715), "JOB_DELETE" },
                    { 11, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(716), "JOB - SETSTATUS", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(717), "JOB_SETSTATUS" },
                    { 12, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(718), "APPLICANT - VIEWALL", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(719), "APPLICANT_VIEWALL" },
                    { 13, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(721), "APPLICANT - VIEW", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(721), "APPLICANT_VIEW" },
                    { 14, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(723), "APPLICANT - TRACK", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(723), "APPLICANT_TRACK" },
                    { 15, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(729), "APPLICANT - LINK", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(729), "APPLICANT_LINK" },
                    { 16, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(731), "APPLICANT - CREATE", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(732), "APPLICANT_CREATE" },
                    { 17, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(733), "APPLICANT - EDIT", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(734), "APPLICANT_EDIT" },
                    { 18, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(736), "APPLICANT - DELETE", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(736), "APPLICANT_DELETE" },
                    { 19, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(738), "RESUME - UPLOAD", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(738), "RESUME_UPLOAD" },
                    { 20, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(740), "RESUME - VIEW", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(740), "RESUME_VIEW" },
                    { 21, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(742), "RESUME - DOWNLOAD", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(743), "RESUME_DOWNLOAD" },
                    { 22, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(744), "COVERLETTER - UPLOAD", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(745), "COVERLETTER_UPLOAD" },
                    { 23, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(746), "COVERLETTER - VIEW", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(747), "COVERLETTER_VIEW" },
                    { 24, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(749), "COVERLETTER - DOWNLOAD", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(749), "COVERLETTER_DOWNLOAD" },
                    { 25, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(751), "INTERVIEWSCHEDULE - VIEWALL", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(751), "INTERVIEWSCHEDULE_VIEWALL" },
                    { 26, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(753), "INTERVIEWSCHEDULE - VIEW", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(753), "INTERVIEWSCHEDULE_VIEW" },
                    { 27, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(755), "INTERVIEWSCHEDULE  - FEEDBACK", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(755), "INTERVIEWSCHEDULE_FEEDBACK" },
                    { 28, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(757), "INTERVIEWSCHEDULE - CREATE", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(758), "INTERVIEWSCHEDULE_CREATE" },
                    { 29, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(759), "INTERVIEWSCHEDULE - UPDATE", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(760), "INTERVIEWSCHEDULE_UPDATE" },
                    { 30, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(762), "INTERVIEWSCHEDULE - DELETE", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(762), "INTERVIEWSCHEDULE_DELETE" },
                    { 31, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(764), "REPORT - VIEWOPENPOSITION", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(764), "REPORT_VIEWOPENPOSITION" },
                    { 32, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(766), "MASTERCODE - VIEWALL", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(766), "MASTERCODE_VIEWALL" },
                    { 33, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(768), "MASTERCODE - CREATE", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(768), "MASTERCODE_CREATE" },
                    { 34, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(770), "MASTERCODE - UPDATE", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(771), "MASTERCODE_UPDATE" },
                    { 35, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(773), "MASTERCODE - DELETE", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(773), "MASTERCODE_DELETE" },
                    { 36, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(775), "ROLE - VIEWALL", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(775), "ROLE_VIEWALL" },
                    { 37, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(777), "ROLE - VIEW", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(777), "ROLE_VIEW" },
                    { 38, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(779), "ROLE - CREATE", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(780), "ROLE_CREATE" },
                    { 39, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(781), "ROLE - UPDATE", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(782), "ROLE_UPDATE" },
                    { 40, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(783), "ROLE - DELETE", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(784), "ROLE_DELETE" },
                    { 41, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(786), "APPLICANTEVALUATION - VIEWALL", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(786), "APPLICANTEVALUATION_VIEWALL" },
                    { 42, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(788), "APPLICANTEVALUATION - VIEW", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(788), "APPLICANTEVALUATION_VIEW" },
                    { 43, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(790), "APPLICANTEVALUATION - ASSIGN", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(790), "APPLICANTEVALUATION_ASSIGN" },
                    { 44, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(792), "APPLICANTEVALUATION - UPDATE", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(792), "APPLICANTEVALUATION_UPDATE" },
                    { 45, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(794), "APPLICANTEVALUATION - DELETE", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(795), "APPLICANTEVALUATION_DELETE" },
                    { 46, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(796), "MASTERCODE - VIEW", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(797), "MASTERCODE_VIEW" }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "DisplayName", "IsActive", "IsDeleted", "ModifiedBy", "ModifiedOn", "Name" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(210), "Admin", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(211), "Admin" },
                    { 2, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(214), "HR Manager", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(215), "HRManager" },
                    { 3, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(216), "Hiring Manager", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(217), "HiringManager" },
                    { 4, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(219), "Interviewer", true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(219), "Interviewer" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "Email", "FirstName", "IsActive", "IsDeleted", "LastName", "ModifiedBy", "ModifiedOn", "Password", "Username" },
                values: new object[] { 1, 1, new DateTime(2025, 10, 8, 11, 55, 9, 602, DateTimeKind.Local).AddTicks(9279), "admin@jobportal.com", "First admin user", true, false, "Last admin user", 1, new DateTime(2025, 10, 8, 11, 55, 9, 602, DateTimeKind.Local).AddTicks(9284), "$2a$11$IdqWkDJBEcaUY5yKcj3Z0.WEZOtpw.ItwpAq6GLpw4cxaVrJE8RLa", "JP@Admin" });

            migrationBuilder.InsertData(
                table: "RoleMenuMappings",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "IsDeleted", "MenuId", "ModifiedBy", "ModifiedOn", "RoleId" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1219), false, 1, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1220), 1 },
                    { 2, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1222), false, 2, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1223), 1 },
                    { 3, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1224), false, 3, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1225), 1 },
                    { 4, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1226), false, 4, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1227), 1 },
                    { 5, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1229), false, 5, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1229), 1 },
                    { 6, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1231), false, 6, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1231), 1 },
                    { 7, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1233), false, 7, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1233), 1 },
                    { 8, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1235), false, 8, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1235), 1 },
                    { 9, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1237), false, 9, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1237), 1 },
                    { 10, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1239), false, 1, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1240), 2 },
                    { 11, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1241), false, 5, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1242), 2 },
                    { 12, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1243), false, 6, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1244), 2 },
                    { 13, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1245), false, 7, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1246), 2 },
                    { 14, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1247), false, 8, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1248), 2 },
                    { 15, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1249), false, 9, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1250), 2 },
                    { 16, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1251), false, 1, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1252), 3 },
                    { 17, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1253), false, 5, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1254), 3 },
                    { 18, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1256), false, 6, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1256), 3 },
                    { 19, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1257), false, 7, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1258), 3 },
                    { 20, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1259), false, 9, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1260), 3 },
                    { 21, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1261), false, 1, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1262), 4 },
                    { 22, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1263), false, 5, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1264), 4 },
                    { 23, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1265), false, 7, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1266), 4 },
                    { 24, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1267), false, 8, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1268), 4 },
                    { 25, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1269), false, 9, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1270), 4 }
                });

            migrationBuilder.InsertData(
                table: "RolePermissionMappings",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "IsActive", "IsDeleted", "ModifiedBy", "ModifiedOn", "PermissionId", "RoleId" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(323), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(324), 1, 1 },
                    { 2, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(328), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(336), 2, 1 },
                    { 3, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(348), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(349), 3, 1 },
                    { 4, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(350), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(351), 4, 1 },
                    { 5, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(352), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(353), 5, 1 },
                    { 6, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(362), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(362), 6, 1 },
                    { 7, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(364), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(364), 7, 1 },
                    { 8, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(366), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(366), 8, 1 },
                    { 9, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(368), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(368), 9, 1 },
                    { 10, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(371), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(371), 10, 1 },
                    { 11, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(373), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(373), 11, 1 },
                    { 12, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(375), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(375), 12, 1 },
                    { 13, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(377), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(377), 13, 1 },
                    { 14, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(379), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(379), 14, 1 },
                    { 15, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(381), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(381), 15, 1 },
                    { 16, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(383), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(383), 16, 1 },
                    { 17, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(385), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(385), 17, 1 },
                    { 18, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(387), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(388), 18, 1 },
                    { 19, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(389), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(390), 19, 1 },
                    { 20, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(391), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(392), 20, 1 },
                    { 21, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(393), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(394), 21, 1 },
                    { 22, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(395), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(396), 22, 1 },
                    { 23, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(397), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(398), 23, 1 },
                    { 24, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(399), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(400), 24, 1 },
                    { 25, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(401), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(402), 25, 1 },
                    { 26, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(403), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(404), 26, 1 },
                    { 27, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(405), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(406), 27, 1 },
                    { 28, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(407), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(408), 28, 1 },
                    { 29, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(409), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(410), 29, 1 },
                    { 30, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(411), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(412), 30, 1 },
                    { 31, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(413), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(414), 31, 1 },
                    { 32, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(415), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(416), 32, 1 },
                    { 33, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(417), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(418), 33, 1 },
                    { 34, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(420), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(420), 34, 1 },
                    { 35, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(422), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(422), 35, 1 },
                    { 36, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(424), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(424), 36, 1 },
                    { 37, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(426), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(426), 37, 1 },
                    { 38, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(455), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(455), 38, 1 },
                    { 39, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(457), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(457), 39, 1 },
                    { 40, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(459), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(459), 40, 1 },
                    { 41, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(461), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(461), 41, 1 },
                    { 42, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(463), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(463), 42, 1 },
                    { 43, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(465), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(465), 43, 1 },
                    { 44, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(467), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(467), 44, 1 },
                    { 45, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(468), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(469), 45, 1 },
                    { 46, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(470), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(471), 46, 1 },
                    { 47, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(472), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(473), 6, 2 },
                    { 48, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(474), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(475), 7, 2 },
                    { 49, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(477), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(477), 8, 2 },
                    { 50, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(478), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(479), 9, 2 },
                    { 51, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(480), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(481), 11, 2 },
                    { 52, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(482), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(483), 12, 2 },
                    { 53, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(484), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(485), 13, 2 },
                    { 54, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(486), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(487), 14, 2 },
                    { 55, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(488), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(489), 15, 2 },
                    { 56, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(490), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(491), 16, 2 },
                    { 57, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(492), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(493), 17, 2 },
                    { 58, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(494), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(495), 19, 2 },
                    { 59, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(496), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(497), 20, 2 },
                    { 60, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(498), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(498), 21, 2 },
                    { 61, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(500), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(500), 22, 2 },
                    { 62, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(502), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(502), 23, 2 },
                    { 63, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(504), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(504), 24, 2 },
                    { 64, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(506), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(506), 25, 2 },
                    { 65, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(508), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(508), 26, 2 },
                    { 66, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(510), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(511), 28, 2 },
                    { 67, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(512), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(513), 29, 2 },
                    { 68, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(514), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(515), 31, 2 },
                    { 69, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(516), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(517), 41, 2 },
                    { 70, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(518), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(519), 42, 2 },
                    { 71, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(520), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(521), 43, 2 },
                    { 72, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(522), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(523), 6, 3 },
                    { 73, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(524), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(525), 7, 3 },
                    { 74, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(526), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(527), 12, 3 },
                    { 75, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(528), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(529), 13, 3 },
                    { 76, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(530), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(531), 41, 3 },
                    { 77, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(532), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(533), 42, 3 },
                    { 78, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(534), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(535), 44, 3 },
                    { 79, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(536), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(536), 6, 4 },
                    { 80, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(538), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(538), 7, 4 },
                    { 81, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(540), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(540), 25, 4 },
                    { 82, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(542), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(542), 26, 4 },
                    { 83, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(544), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(544), 27, 4 },
                    { 84, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(546), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(546), 41, 4 },
                    { 85, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(548), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(548), 42, 4 },
                    { 86, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(550), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(550), 20, 3 },
                    { 87, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(552), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(552), 21, 3 },
                    { 88, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(554), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(554), 20, 4 },
                    { 89, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(556), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(556), 21, 4 },
                    { 90, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(558), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(558), 23, 3 },
                    { 91, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(560), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(560), 24, 3 },
                    { 92, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(561), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(562), 23, 4 },
                    { 93, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(563), true, false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(564), 24, 4 }
                });

            migrationBuilder.InsertData(
                table: "UserRoleMappings",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "IsDeleted", "ModifiedBy", "ModifiedOn", "RoleId", "UserId" },
                values: new object[] { 1, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(120), false, 1, new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(121), 1, 1 });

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
