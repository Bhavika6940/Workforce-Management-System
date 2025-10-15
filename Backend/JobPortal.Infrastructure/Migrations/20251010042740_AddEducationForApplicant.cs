using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobPortal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddEducationForApplicant : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateSequence<int>(
                name: "EducationSeq",
                schema: "dbo");

            migrationBuilder.CreateTable(
                name: "Educations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, defaultValueSql: "NEXT VALUE FOR dbo.EducationSeq"),
                    ApplicantId = table.Column<int>(type: "int", nullable: false),
                    StatusCodeId = table.Column<int>(type: "int", nullable: false),
                    EducationTypeId = table.Column<int>(type: "int", nullable: false),
                    SchoolOrInstituteName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    BoardOrUniversity = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Percentage = table.Column<double>(type: "float", nullable: false),
                    CGPA = table.Column<double>(type: "float", nullable: false),
                    Grade = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Educations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Educations_MasterCodes_EducationTypeId",
                        column: x => x.EducationTypeId,
                        principalTable: "MasterCodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ApplicantEducationMappings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ApplicantId = table.Column<int>(type: "int", nullable: false),
                    EducationId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicantEducationMappings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ApplicantEducationMappings_Applicants_ApplicantId",
                        column: x => x.ApplicantId,
                        principalTable: "Applicants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ApplicantEducationMappings_Educations_EducationId",
                        column: x => x.EducationId,
                        principalTable: "Educations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3192), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3192) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3195), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3195) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3197), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3197) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3219), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3219) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3221), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3221) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3223), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3223) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3225), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3225) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3227), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3227) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3245), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3246) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3247), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3248) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3249), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3250) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3277), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3278) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3279), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3280) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3282), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3282) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3284), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3284) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3286), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3286) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3288), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3288) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3333), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3334) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3338), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3338) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3340), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3340) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3342), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3342) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3344), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3344) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3346), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3347) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3349), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3349) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3351), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3351) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3353), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3353) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3002), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3002) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3006), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3006) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3008), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3008) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3010), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3010) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3012), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3012) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3014), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3015) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3016), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3017) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3019), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3019) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3020), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3021) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3023), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3023) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3025), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3025) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3027), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3027) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3029), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3029) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3031), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3031) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3036), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3037) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3038), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3039) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3040), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3041) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3043), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3043) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3045), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3045) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3047), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3047) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3049), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3049) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3051), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3051) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3053), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3053) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3055), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3055) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3057), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3057) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3059), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3060) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3061), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3062) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3063), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3064) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3065), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3066) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3072), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3073) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3074), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3075) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3076), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3077) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3078), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3079) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3081), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3081) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3083), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3083) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3085), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3085) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3087), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3087) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3089), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3089) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3091), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3091) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3093), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3093) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3095), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3095) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3097), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3097) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3099), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3099) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3101), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3101) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3103), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3103) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3105), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3105) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3456), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3456) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3459), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3460) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3461), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3461) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3463), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3463) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3465), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3465) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3467), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3467) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3469), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3469) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3470), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3471) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3472), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3473) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3474), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3475) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3476), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3477) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3478), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3479) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3480), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3480) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3482), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3482) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3484), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3484) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3485), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3486) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3487), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3488) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3490), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3490) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3491), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3492) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3493), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3494) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3495), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3495) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3497), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3497) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3499), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3499) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3501), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3501) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3502), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(3503) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2690), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2691) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2695), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2700) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2706), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2706) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2708), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2708) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2710), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2710) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2717), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2718) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2719), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2719) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2721), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2721) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2723), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2723) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2725), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2726) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2727), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2727) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2729), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2729) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2731), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2731) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2733), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2733) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2734), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2735) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2736), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2737) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2738), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2739) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2740), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2741) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2742), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2743) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2744), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2744) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2746), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2746) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2748), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2748) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2750), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2750) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2751), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2752) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2753), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2754) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2755), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2755) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2757), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2757) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2759), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2759) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2761), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2761) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2762), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2763) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2764), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2765) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2766), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2767) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2768), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2768) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2770), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2771) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2772), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2773) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2774), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2774) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2776), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2776) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2778), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2778) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2780), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2780) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2781), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2782) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2783), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2784) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2785), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2786) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2787), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2787) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2789), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2789) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2791), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2791) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2793), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2793) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2794), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2795) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2796), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2797) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2798), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2799) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2800), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2800) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2802), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2802) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2804), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2804) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2806), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2806) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2807), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2808) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2809), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2810) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2811), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2811) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2813), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2813) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2815), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2815) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2817), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2817) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2818), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2819) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2820), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2821) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2822), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2823) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2824), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2824) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2826), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2826) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2828), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2828) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2838), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2838) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2840), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2840) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2842), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2842) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 69,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2844), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2844) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 70,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2845), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2846) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 71,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2847), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2848) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 72,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2849), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2850) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 73,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2851), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2851) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 74,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2853), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2853) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 75,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2855), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2855) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 76,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2857), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2857) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 77,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2858), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2859) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 78,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2860), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2861) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 79,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2862), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2863) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 80,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2864), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2864) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 81,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2866), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2866) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 82,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2868), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2868) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 83,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2869), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2870) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 84,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2871), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2872) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 85,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2873), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2874) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 86,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2875), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2875) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 87,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2877), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2877) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 88,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2879), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2879) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 89,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2880), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2881) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 90,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2882), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2883) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 91,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2884), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2885) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 92,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2886), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2886) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 93,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2888), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2888) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2565), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2566) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2569), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2569) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2571), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2572) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2573), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2574) });

            migrationBuilder.UpdateData(
                table: "UserRoleMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2485), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(2487) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(1790), new DateTime(2025, 10, 10, 9, 57, 40, 164, DateTimeKind.Local).AddTicks(1796), "$2a$11$3iXBloIwsGjphTyXhLDq2.T04IvbDeP4onY7u5GXh/P8/lJE2F2Qi" });

            migrationBuilder.CreateIndex(
                name: "IX_ApplicantEducationMappings_ApplicantId",
                table: "ApplicantEducationMappings",
                column: "ApplicantId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicantEducationMappings_EducationId",
                table: "ApplicantEducationMappings",
                column: "EducationId");

            migrationBuilder.CreateIndex(
                name: "IX_Educations_EducationTypeId",
                table: "Educations",
                column: "EducationTypeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ApplicantEducationMappings");

            migrationBuilder.DropTable(
                name: "Educations");

            migrationBuilder.DropSequence(
                name: "EducationSeq",
                schema: "dbo");

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(908), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(909) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(911), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(912) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(914), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(914) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(936), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(936) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(938), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(938) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(940), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(940) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(942), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(943) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(944), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(945) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(969), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(970) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(971), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(972) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(974), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(974) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1012), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1013) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1015), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1015) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1017), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1017) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1019), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1019) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1021), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1022) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1023), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1024) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1081), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1082) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1085), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1086) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1088), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1088) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1090), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1090) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1092), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1093) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1095), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1095) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1097), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1098) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1100), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1100) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1102), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1102) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(685), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(686) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(689), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(690) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(692), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(692) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(694), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(694) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(696), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(696) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(705), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(705) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(707), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(707) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(709), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(710) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(711), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(712) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(714), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(715) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(716), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(717) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(718), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(719) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(721), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(721) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(723), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(723) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(729), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(729) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(731), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(732) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(733), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(734) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(736), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(736) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(738), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(738) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(740), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(740) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(742), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(743) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(744), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(745) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(746), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(747) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(749), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(749) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(751), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(751) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(753), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(753) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(755), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(755) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(757), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(758) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(759), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(760) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(762), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(762) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(764), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(764) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(766), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(766) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(768), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(768) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(770), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(771) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(773), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(773) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(775), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(775) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(777), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(777) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(779), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(780) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(781), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(782) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(783), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(784) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(786), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(786) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(788), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(788) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(790), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(790) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(792), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(792) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(794), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(795) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(796), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(797) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1219), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1220) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1222), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1223) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1224), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1225) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1226), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1227) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1229), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1229) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1231), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1231) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1233), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1233) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1235), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1235) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1237), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1237) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1239), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1240) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1241), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1242) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1243), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1244) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1245), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1246) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1247), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1248) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1249), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1250) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1251), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1252) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1253), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1254) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1256), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1256) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1257), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1258) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1259), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1260) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1261), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1262) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1263), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1264) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1265), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1266) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1267), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1268) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1269), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(1270) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(323), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(324) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(328), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(336) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(348), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(349) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(350), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(351) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(352), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(353) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(362), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(362) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(364), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(364) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(366), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(366) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(368), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(368) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(371), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(371) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(373), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(373) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(375), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(375) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(377), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(377) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(379), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(379) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(381), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(381) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(383), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(383) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(385), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(385) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(387), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(388) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(389), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(390) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(391), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(392) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(393), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(394) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(395), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(396) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(397), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(398) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(399), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(400) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(401), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(402) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(403), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(404) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(405), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(406) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(407), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(408) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(409), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(410) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(411), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(412) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(413), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(414) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(415), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(416) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(417), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(418) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(420), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(420) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(422), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(422) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(424), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(424) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(426), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(426) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(455), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(455) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(457), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(457) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(459), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(459) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(461), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(461) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(463), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(463) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(465), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(465) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(467), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(467) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(468), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(469) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(470), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(471) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(472), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(473) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(474), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(475) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(477), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(477) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(478), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(479) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(480), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(481) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(482), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(483) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(484), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(485) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(486), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(487) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(488), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(489) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(490), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(491) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(492), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(493) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(494), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(495) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(496), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(497) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(498), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(498) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(500), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(500) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(502), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(502) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(504), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(504) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(506), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(506) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(508), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(508) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(510), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(511) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(512), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(513) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(514), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(515) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 69,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(516), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(517) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 70,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(518), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(519) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 71,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(520), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(521) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 72,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(522), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(523) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 73,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(524), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(525) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 74,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(526), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(527) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 75,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(528), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(529) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 76,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(530), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(531) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 77,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(532), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(533) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 78,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(534), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(535) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 79,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(536), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(536) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 80,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(538), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(538) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 81,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(540), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(540) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 82,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(542), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(542) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 83,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(544), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(544) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 84,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(546), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(546) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 85,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(548), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(548) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 86,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(550), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(550) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 87,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(552), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(552) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 88,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(554), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(554) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 89,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(556), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(556) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 90,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(558), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(558) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 91,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(560), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(560) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 92,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(561), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(562) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 93,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(563), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(564) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(210), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(211) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(214), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(215) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(216), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(217) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(219), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(219) });

            migrationBuilder.UpdateData(
                table: "UserRoleMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(120), new DateTime(2025, 10, 8, 11, 55, 9, 603, DateTimeKind.Local).AddTicks(121) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 10, 8, 11, 55, 9, 602, DateTimeKind.Local).AddTicks(9279), new DateTime(2025, 10, 8, 11, 55, 9, 602, DateTimeKind.Local).AddTicks(9284), "$2a$11$IdqWkDJBEcaUY5yKcj3Z0.WEZOtpw.ItwpAq6GLpw4cxaVrJE8RLa" });
        }
    }
}
