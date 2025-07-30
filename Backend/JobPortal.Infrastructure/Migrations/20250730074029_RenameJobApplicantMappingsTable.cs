using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobPortal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RenameJobApplicantMappingsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_JobApplicantMappings_Applicants_ApplicantId",
                table: "JobApplicantMappings");

            migrationBuilder.DropForeignKey(
                name: "FK_JobApplicantMappings_Jobs_JobId",
                table: "JobApplicantMappings");

            migrationBuilder.DropForeignKey(
                name: "FK_JobApplicantMappings_MasterCodes_StatusCodeId",
                table: "JobApplicantMappings");

            migrationBuilder.DropPrimaryKey(
                name: "PK_JobApplicantMappings",
                table: "JobApplicantMappings");

            migrationBuilder.RenameTable(
                name: "JobApplicantMappings",
                newName: "ApplicantJobMappings");

            migrationBuilder.RenameIndex(
                name: "IX_JobApplicantMappings_StatusCodeId",
                table: "ApplicantJobMappings",
                newName: "IX_ApplicantJobMappings_StatusCodeId");

            migrationBuilder.RenameIndex(
                name: "IX_JobApplicantMappings_JobId",
                table: "ApplicantJobMappings",
                newName: "IX_ApplicantJobMappings_JobId");

            migrationBuilder.RenameIndex(
                name: "IX_JobApplicantMappings_ApplicantId_JobId",
                table: "ApplicantJobMappings",
                newName: "IX_ApplicantJobMappings_ApplicantId_JobId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ApplicantJobMappings",
                table: "ApplicantJobMappings",
                column: "Id");

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 13, 10, 28, 847, DateTimeKind.Local).AddTicks(4451), new DateTime(2025, 7, 30, 13, 10, 28, 847, DateTimeKind.Local).AddTicks(4451) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 13, 10, 28, 847, DateTimeKind.Local).AddTicks(4455), new DateTime(2025, 7, 30, 13, 10, 28, 847, DateTimeKind.Local).AddTicks(4455) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 13, 10, 28, 847, DateTimeKind.Local).AddTicks(4458), new DateTime(2025, 7, 30, 13, 10, 28, 847, DateTimeKind.Local).AddTicks(4458) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 13, 10, 28, 847, DateTimeKind.Local).AddTicks(4500), new DateTime(2025, 7, 30, 13, 10, 28, 847, DateTimeKind.Local).AddTicks(4501) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 13, 10, 28, 847, DateTimeKind.Local).AddTicks(4504), new DateTime(2025, 7, 30, 13, 10, 28, 847, DateTimeKind.Local).AddTicks(4504) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 13, 10, 28, 847, DateTimeKind.Local).AddTicks(4507), new DateTime(2025, 7, 30, 13, 10, 28, 847, DateTimeKind.Local).AddTicks(4516) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 13, 10, 28, 847, DateTimeKind.Local).AddTicks(4529), new DateTime(2025, 7, 30, 13, 10, 28, 847, DateTimeKind.Local).AddTicks(4529) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 13, 10, 28, 847, DateTimeKind.Local).AddTicks(4532), new DateTime(2025, 7, 30, 13, 10, 28, 847, DateTimeKind.Local).AddTicks(4532) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 13, 10, 28, 596, DateTimeKind.Local).AddTicks(1177), new DateTime(2025, 7, 30, 13, 10, 28, 596, DateTimeKind.Local).AddTicks(1178) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 13, 10, 28, 596, DateTimeKind.Local).AddTicks(1182), new DateTime(2025, 7, 30, 13, 10, 28, 596, DateTimeKind.Local).AddTicks(1183) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 13, 10, 28, 596, DateTimeKind.Local).AddTicks(1189), new DateTime(2025, 7, 30, 13, 10, 28, 596, DateTimeKind.Local).AddTicks(1189) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 13, 10, 28, 596, DateTimeKind.Local).AddTicks(1192), new DateTime(2025, 7, 30, 13, 10, 28, 596, DateTimeKind.Local).AddTicks(1192) });

            migrationBuilder.UpdateData(
                table: "UserRoleMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 7, 30, 13, 10, 28, 844, DateTimeKind.Local).AddTicks(2565), new DateTime(2025, 7, 30, 13, 10, 28, 844, DateTimeKind.Local).AddTicks(2567) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 7, 30, 13, 10, 28, 844, DateTimeKind.Local).AddTicks(1471), new DateTime(2025, 7, 30, 13, 10, 28, 844, DateTimeKind.Local).AddTicks(1494), "$2a$11$bZJhzxw4ZBCKZyyCpCY6TejaA/oQbh5hgH4ZFHB1F/702ITxooT/O" });

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicantJobMappings_Applicants_ApplicantId",
                table: "ApplicantJobMappings",
                column: "ApplicantId",
                principalTable: "Applicants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicantJobMappings_Jobs_JobId",
                table: "ApplicantJobMappings",
                column: "JobId",
                principalTable: "Jobs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicantJobMappings_MasterCodes_StatusCodeId",
                table: "ApplicantJobMappings",
                column: "StatusCodeId",
                principalTable: "MasterCodes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApplicantJobMappings_Applicants_ApplicantId",
                table: "ApplicantJobMappings");

            migrationBuilder.DropForeignKey(
                name: "FK_ApplicantJobMappings_Jobs_JobId",
                table: "ApplicantJobMappings");

            migrationBuilder.DropForeignKey(
                name: "FK_ApplicantJobMappings_MasterCodes_StatusCodeId",
                table: "ApplicantJobMappings");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ApplicantJobMappings",
                table: "ApplicantJobMappings");

            migrationBuilder.RenameTable(
                name: "ApplicantJobMappings",
                newName: "JobApplicantMappings");

            migrationBuilder.RenameIndex(
                name: "IX_ApplicantJobMappings_StatusCodeId",
                table: "JobApplicantMappings",
                newName: "IX_JobApplicantMappings_StatusCodeId");

            migrationBuilder.RenameIndex(
                name: "IX_ApplicantJobMappings_JobId",
                table: "JobApplicantMappings",
                newName: "IX_JobApplicantMappings_JobId");

            migrationBuilder.RenameIndex(
                name: "IX_ApplicantJobMappings_ApplicantId_JobId",
                table: "JobApplicantMappings",
                newName: "IX_JobApplicantMappings_ApplicantId_JobId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_JobApplicantMappings",
                table: "JobApplicantMappings",
                column: "Id");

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

            migrationBuilder.AddForeignKey(
                name: "FK_JobApplicantMappings_Applicants_ApplicantId",
                table: "JobApplicantMappings",
                column: "ApplicantId",
                principalTable: "Applicants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_JobApplicantMappings_Jobs_JobId",
                table: "JobApplicantMappings",
                column: "JobId",
                principalTable: "Jobs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_JobApplicantMappings_MasterCodes_StatusCodeId",
                table: "JobApplicantMappings",
                column: "StatusCodeId",
                principalTable: "MasterCodes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
