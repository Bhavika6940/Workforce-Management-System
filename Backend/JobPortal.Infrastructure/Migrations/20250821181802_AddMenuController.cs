using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace JobPortal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMenuController : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateSequence<int>(
                name: "MenuSeq",
                schema: "dbo",
                startValue: 9L);

            migrationBuilder.CreateSequence<int>(
                name: "RoleMenuMappingSeq",
                schema: "dbo",
                startValue: 16L);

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

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4660), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4662) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4665), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4666) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4668), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4669) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4703), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4704) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4707), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4708) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4710), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4711) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4714), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4714) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4717), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4718) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4748), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4749) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4752), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4752) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4755), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4756) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4785), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4786) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4789), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4789) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4792), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4793) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4795), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4796) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4799), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4799) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4802), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4803) });

            migrationBuilder.InsertData(
                table: "Menus",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "Icon", "IsActive", "IsDeleted", "ModifiedBy", "ModifiedOn", "ParentMenuId", "Route", "SortOrder", "Title" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4863), "Home", true, false, 1, new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4864), null, "/dashboard", 0, "Dashboard" },
                    { 2, 1, new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4867), "Groups", true, false, 1, new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4868), null, "/MasterCodes", 0, "MasterCodes" },
                    { 3, 1, new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4870), "ManageAccounts", true, false, 1, new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4871), null, "/Roles", 0, "Roles" },
                    { 4, 1, new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4873), "Groups", true, false, 1, new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4874), null, "/Users", 0, "Users" },
                    { 5, 1, new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4877), "Work", true, false, 1, new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4877), null, "/Jobs", 0, "Jobs" },
                    { 6, 1, new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4880), "Person", true, false, 1, new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4881), null, "/applicants", 0, "Applicants" },
                    { 7, 1, new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4883), "PersonAddDisabled", true, false, 1, new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4884), null, "/applicantevaluations", 0, "Applicants Evaluations" },
                    { 8, 1, new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4886), "ScheduleSend", true, false, 1, new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4887), null, "/interviews", 0, "Interviews" }
                });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4090), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4091) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4093), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4094) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4097), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4097) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4100), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4101) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4103), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4104) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4140), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4141) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4144), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4145) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4147), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4148) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4150), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4151) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4153), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4154) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4156), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4157) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4299), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4300) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4303), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4303) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4306), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4306) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4309), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4310) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4312), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4313) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4315), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4316) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4320), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4320) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4367), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4368) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4371), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4371) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4374), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4374) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4377), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4378) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4380), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4381) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4383), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4384) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4424), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4425) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4427), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4428) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4430), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4431) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4434), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4434) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4436), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4437) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4440), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4441) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4475), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4476) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4506), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4507) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4510), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4510) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4513), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4513) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4516), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4517) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4548), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4549) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4552), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4552) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4555), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4555) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4558), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4559) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4561), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4562) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4594), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4594) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4597), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4598) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4600), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4601) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4603), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4604) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4607), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4607) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3396), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3397) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3400), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3413) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3424), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3425) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3427), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3428) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3430), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3431) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3514), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3515) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3517), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3518) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3520), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3521) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3523), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3524) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3526), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3527) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3529), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3529) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3607), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3608) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3611), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3611) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3614), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3614) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3617), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3617) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3619), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3620) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3622), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3623) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3625), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3626) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3669), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3670) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3673), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3673) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3675), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3676) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3678), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3679) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3681), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3682) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3684), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3685) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3724), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3724) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3727), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3728) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3730), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3731) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3733), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3733) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3737), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3737) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3739), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3740) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3801), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3801) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3832), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3832) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3834), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3835) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3837), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3838) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3840), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3841) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3940), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3941) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3943), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3944) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3946), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3947) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3949), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3949) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3952), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3952) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3989), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3990) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3992), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3993) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3995), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3996) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3998), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3999) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4001), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4001) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4033), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4034) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4036), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4037) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4039), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4040) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3296), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3297) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3300), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3301) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3305), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3306) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3311), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3312) });

            migrationBuilder.UpdateData(
                table: "UserRoleMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3229), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(3231) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(2096), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(2102), "$2a$11$lyJudiwKZQwvLhNDAJUqMOI1wRYnRisagaZc/HPrM5cRN6tZ7oN1S" });

            migrationBuilder.InsertData(
                table: "RoleMenuMappings",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "IsDeleted", "MenuId", "ModifiedBy", "ModifiedOn", "RoleId" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4938), false, 1, 1, new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4940), 1 },
                    { 2, 1, new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4943), false, 2, 1, new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4943), 1 },
                    { 3, 1, new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4945), false, 3, 1, new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4946), 1 },
                    { 4, 1, new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4949), false, 4, 1, new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4949), 1 },
                    { 5, 1, new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4951), false, 5, 1, new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4952), 1 },
                    { 6, 1, new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4954), false, 1, 1, new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4955), 2 },
                    { 7, 1, new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4957), false, 5, 1, new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4958), 2 },
                    { 8, 1, new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4960), false, 6, 1, new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4961), 2 },
                    { 9, 1, new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4963), false, 7, 1, new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4964), 2 },
                    { 10, 1, new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4966), false, 1, 1, new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4967), 3 },
                    { 11, 1, new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4969), false, 6, 1, new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4969), 3 },
                    { 12, 1, new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4972), false, 7, 1, new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4972), 3 },
                    { 13, 1, new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4975), false, 8, 1, new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4976), 3 },
                    { 14, 1, new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4978), false, 1, 1, new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4979), 4 },
                    { 15, 1, new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4981), false, 8, 1, new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4982), 4 }
                });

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
                name: "IX_RoleMenuMappings_MenuId",
                table: "RoleMenuMappings",
                column: "MenuId");

            migrationBuilder.CreateIndex(
                name: "IX_RoleMenuMappings_RoleId_MenuId",
                table: "RoleMenuMappings",
                columns: new[] { "RoleId", "MenuId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RoleMenuMappings");

            migrationBuilder.DropTable(
                name: "Menus");

            migrationBuilder.DropSequence(
                name: "MenuSeq",
                schema: "dbo");

            migrationBuilder.DropSequence(
                name: "RoleMenuMappingSeq",
                schema: "dbo");

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2486), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2487) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2490), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2490) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2493), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2493) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2524), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2525) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2527), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2528) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2530), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2530) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2532), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2533) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2535), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2536) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2560), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2561) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2563), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2564) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2566), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2567) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2590), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2591) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2593), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2594) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2596), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2596) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2599), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2599) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2601), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2602) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2604), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2604) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2020), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2021) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2023), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2024) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2026), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2027) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2029), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2029) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2031), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2032) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2080), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2081) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2083), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2083) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2085), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2086) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2088), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2088) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2090), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2091) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2093), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2093) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2204), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2205) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2209), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2210) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2212), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2212) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2214), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2215) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2217), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2217) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2227), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2228) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2231), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2232) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2269), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2269) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2271), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2272) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2274), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2275) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2277), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2277) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2279), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2280) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2282), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2282) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2306), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2307) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2309), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2310) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2312), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2312) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2314), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2315) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2317), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2317) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2319), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2320) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2345), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2346) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2367), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2368) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2370), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2371) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2373), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2373) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2375), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2376) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2399), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2400) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2402), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2403) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2405), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2405) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2407), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2408) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2410), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2410) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2433), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2434) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2436), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2437) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2439), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2439) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2441), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2442) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2444), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(2444) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1456), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1457) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1459), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1474) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1490), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1490) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1492), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1493) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1494), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1495) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1563), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1563) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1565), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1566) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1568), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1568) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1570), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1571) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1572), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1573) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1575), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1575) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1608), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1608) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1610), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1611) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1612), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1613) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1615), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1615) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1617), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1617) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1619), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1620) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1645), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1645) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1708), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1708) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1710), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1711) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1712), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1713) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1715), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1715) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1717), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1717) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1719), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1720) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1752), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1754) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1756), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1756) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1758), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1758) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1760), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1761) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1764), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1764) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1766), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1767) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1805), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1806) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1827), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1828) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1830), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1830) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1832), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1833) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1834), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1835) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1908), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1909) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1911), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1911) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1913), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1914) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1915), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1916) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1917), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1918) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1945), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1945) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1947), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1948) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1949), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1950) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1952), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1952) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1954), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1954) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1978), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1978) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1981), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1981) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1983), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1983) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1370), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1371) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1374), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1374) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1377), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1377) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1379), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1380) });

            migrationBuilder.UpdateData(
                table: "UserRoleMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1279), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(1279) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(218), new DateTime(2025, 8, 18, 10, 57, 18, 379, DateTimeKind.Local).AddTicks(242), "$2a$11$uC4HNk2ilBZrkgHDMulo2ew5DtuGfwgwrbrkA9Jia7HFA2JjYmdUe" });
        }
    }
}
