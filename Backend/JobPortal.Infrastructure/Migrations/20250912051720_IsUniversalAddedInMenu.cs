using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobPortal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class IsUniversalAddedInMenu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsUniversal",
                table: "Menus",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5447), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5449) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5452), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5452) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5454), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5455) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5489), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5490) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5492), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5493) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5495), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5496) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5498), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5499) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5501), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5502) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5528), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5529) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5532), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5532) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5535), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5535) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5560), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5560) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5563), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5563) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5565), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5566) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5568), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5568) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5571), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5572) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5574), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5574) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "IsUniversal", "ModifiedOn", "SortOrder" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5632), false, new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5633), 10 });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "IsUniversal", "ModifiedOn", "Route", "SortOrder" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5636), false, new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5637), "/mastercodes", 20 });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "IsUniversal", "ModifiedOn", "Route", "SortOrder" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5639), false, new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5640), "/roles", 30 });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "IsUniversal", "ModifiedOn", "Route", "SortOrder" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5642), false, new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5643), "/users", 40 });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "IsUniversal", "ModifiedOn", "Route", "SortOrder" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5645), false, new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5646), "/jobs", 50 });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "IsUniversal", "ModifiedOn", "SortOrder" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5648), false, new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5648), 60 });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "IsUniversal", "ModifiedOn", "SortOrder" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5651), false, new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5651), 70 });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "IsUniversal", "ModifiedOn", "SortOrder" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5653), false, new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5654), 80 });

            migrationBuilder.InsertData(
                table: "Menus",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "Icon", "IsActive", "IsDeleted", "IsUniversal", "ModifiedBy", "ModifiedOn", "ParentMenuId", "Route", "SortOrder", "Title" },
                values: new object[] { 9, 1, new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5656), "Logout", true, false, true, 1, new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5657), null, "/logout", 9999, "Logout" });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4879), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4880) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4883), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4884) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4886), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4887) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4889), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4890) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4892), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4892) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4926), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4927) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4929), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4930) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4932), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4933) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4935), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4936) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4938), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4939) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4941), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4941) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5137), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5138) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5140), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5141) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5143), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5144) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5146), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5146) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5149), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5149) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5151), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5152) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5154), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5155) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5188), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5188) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5191), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5192) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5194), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5195) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5196), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5197) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5200), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5200) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5203), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5203) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5237), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5238) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5240), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5241) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5243), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5243) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5246), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5246) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5248), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5249) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5251), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5252) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5277), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5277) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5298), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5299) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5301), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5302) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5304), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5304) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5306), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5307) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5330), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5331) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5333), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5333) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5335), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5336) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5338), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5339) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5341), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5342) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5364), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5365) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5367), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5368) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5381), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5381) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5383), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5384) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5386), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5387) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5713), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5714) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5716), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5717) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5719), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5719) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5721), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5722) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5723), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5724) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5726), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5726) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5728), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5729) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5731), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5731) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5733), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5734) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5736), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5736) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5738), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5738) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5740), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5741) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5743), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5743) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5745), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5746) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5747), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(5748) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4206), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4207) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4209), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4221) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4236), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4237) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4239), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4239) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4241), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4242) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4341), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4342) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4344), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4344) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4347), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4347) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4349), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4350) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4352), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4352) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4354), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4355) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4406), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4406) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4408), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4409) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4410), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4411) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4413), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4413) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4415), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4416) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4417), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4418) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4420), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4420) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4463), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4464) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4466), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4467) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4469), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4469) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4471), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4472) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4473), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4474) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4476), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4477) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4509), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4510) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4512), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4512) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4514), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4515) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4517), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4517) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4519), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4519) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4521), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4522) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4574), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4575) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4602), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4603) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4605), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4606) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4608), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4608) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4610), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4611) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4723), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4724) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4725), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4726) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4728), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4728) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4730), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4730) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4732), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4733) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4758), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4758) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4760), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4761) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4763), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4763) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4765), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4766) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4768), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4768) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4810), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4811) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4813), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4813) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4815), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4816) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4071), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4072) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4077), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4078) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4080), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4081) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4083), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(4084) });

            migrationBuilder.UpdateData(
                table: "UserRoleMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(3982), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(3984) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(2481), new DateTime(2025, 9, 12, 10, 47, 19, 387, DateTimeKind.Local).AddTicks(2491), "$2a$11$/RCgsOp96VnVvKOSvulXbu13Ms5PCY360x/kt9JDxgMSMC7fIIzCy" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DropColumn(
                name: "IsUniversal",
                table: "Menus");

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

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "SortOrder" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4863), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4864), 0 });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn", "Route", "SortOrder" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4867), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4868), "/MasterCodes", 0 });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn", "Route", "SortOrder" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4870), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4871), "/Roles", 0 });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn", "Route", "SortOrder" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4873), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4874), "/Users", 0 });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn", "Route", "SortOrder" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4877), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4877), "/Jobs", 0 });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn", "SortOrder" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4880), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4881), 0 });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn", "SortOrder" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4883), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4884), 0 });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn", "SortOrder" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4886), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4887), 0 });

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
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4938), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4940) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4943), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4943) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4945), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4946) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4949), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4949) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4951), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4952) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4954), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4955) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4957), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4958) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4960), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4961) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4963), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4964) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4966), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4967) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4969), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4969) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4972), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4972) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4975), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4976) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4978), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4979) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4981), new DateTime(2025, 8, 21, 23, 48, 0, 665, DateTimeKind.Local).AddTicks(4982) });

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
        }
    }
}
