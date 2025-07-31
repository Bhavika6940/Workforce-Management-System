using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobPortal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCoverLetterForApplicant : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CoverLetters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FilePath = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CoverLetters", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ApplicantCoverLetterMappings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ApplicantId = table.Column<int>(type: "int", nullable: false),
                    CoverLetterId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false)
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

            migrationBuilder.CreateIndex(
                name: "IX_ApplicantCoverLetterMappings_ApplicantId",
                table: "ApplicantCoverLetterMappings",
                column: "ApplicantId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicantCoverLetterMappings_CoverLetterId",
                table: "ApplicantCoverLetterMappings",
                column: "CoverLetterId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ApplicantCoverLetterMappings");

            migrationBuilder.DropTable(
                name: "CoverLetters");

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 22, 47, 38, 143, DateTimeKind.Local).AddTicks(5955), new DateTime(2025, 7, 31, 22, 47, 38, 143, DateTimeKind.Local).AddTicks(5956) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 22, 47, 38, 143, DateTimeKind.Local).AddTicks(5962), new DateTime(2025, 7, 31, 22, 47, 38, 143, DateTimeKind.Local).AddTicks(5963) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 22, 47, 38, 143, DateTimeKind.Local).AddTicks(5967), new DateTime(2025, 7, 31, 22, 47, 38, 143, DateTimeKind.Local).AddTicks(5968) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 22, 47, 38, 143, DateTimeKind.Local).AddTicks(6029), new DateTime(2025, 7, 31, 22, 47, 38, 143, DateTimeKind.Local).AddTicks(6031) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 22, 47, 38, 143, DateTimeKind.Local).AddTicks(6035), new DateTime(2025, 7, 31, 22, 47, 38, 143, DateTimeKind.Local).AddTicks(6036) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 22, 47, 38, 143, DateTimeKind.Local).AddTicks(6039), new DateTime(2025, 7, 31, 22, 47, 38, 143, DateTimeKind.Local).AddTicks(6040) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 22, 47, 38, 143, DateTimeKind.Local).AddTicks(6044), new DateTime(2025, 7, 31, 22, 47, 38, 143, DateTimeKind.Local).AddTicks(6045) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 22, 47, 38, 143, DateTimeKind.Local).AddTicks(6048), new DateTime(2025, 7, 31, 22, 47, 38, 143, DateTimeKind.Local).AddTicks(6049) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 22, 47, 37, 813, DateTimeKind.Local).AddTicks(2137), new DateTime(2025, 7, 31, 22, 47, 37, 813, DateTimeKind.Local).AddTicks(2139) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 22, 47, 37, 813, DateTimeKind.Local).AddTicks(2145), new DateTime(2025, 7, 31, 22, 47, 37, 813, DateTimeKind.Local).AddTicks(2146) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 22, 47, 37, 813, DateTimeKind.Local).AddTicks(2150), new DateTime(2025, 7, 31, 22, 47, 37, 813, DateTimeKind.Local).AddTicks(2151) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 22, 47, 37, 813, DateTimeKind.Local).AddTicks(2155), new DateTime(2025, 7, 31, 22, 47, 37, 813, DateTimeKind.Local).AddTicks(2156) });

            migrationBuilder.UpdateData(
                table: "UserRoleMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 31, 22, 47, 38, 137, DateTimeKind.Local).AddTicks(7906), new DateTime(2025, 7, 31, 22, 47, 38, 137, DateTimeKind.Local).AddTicks(7908) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 7, 31, 22, 47, 38, 137, DateTimeKind.Local).AddTicks(6836), new DateTime(2025, 7, 31, 22, 47, 38, 137, DateTimeKind.Local).AddTicks(6873), "$2a$11$Y.xyCOTimuy9IGi4P6s6O..f4oJq7WkRUvGHZ6UDb.7npqw4VR3yu" });
        }
    }
}
