using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace JobPortal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class MasterCodeAddedForApplicationStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "IdentificationNumber",
                table: "Applicants",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "IdentificationId",
                table: "Applicants",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2682), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2683) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2687), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2688) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2690), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2690) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2692), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2693) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2695), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2695) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2698), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2698) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2700), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2701) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2703), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2703) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2705), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2705) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2708), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2708) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2710), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2711) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2713), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2714) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2716), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2716) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2718), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2719) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2721), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2721) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2723), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2724) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2726), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2726) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 118,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2729), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2729) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 119,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2731), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2732) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 120,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2734), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2734) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 121,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2736), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2737) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 122,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2739), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2739) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 123,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2742), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2742) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 124,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2744), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2744) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 125,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2746), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2747) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 126,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2749), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2749) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 127,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2751), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2752) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 128,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2754), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2754) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 129,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2756), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2757) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 130,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2759), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2759) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 131,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2762), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2762) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 132,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2764), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2764) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 133,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2766), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2767) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 134,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2769), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2770) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 135,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2772), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2772) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 136,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2774), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2775) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 137,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2777), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2777) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 138,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2779), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2780) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 139,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2782), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2782) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 140,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2784), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2785) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 141,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2787), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2787) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 142,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2789), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2790) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 143,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2792), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2793) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 144,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2795), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2796) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 145,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2797), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2798) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 146,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2800), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2800) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 147,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2802), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2803) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 148,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2805), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2805) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 149,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2807), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2808) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 150,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2810), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2810) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 151,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2813), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2813) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 152,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2816), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2816) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 153,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2818), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2819) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 154,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2821), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2821) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 155,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2823), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2824) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 156,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2825), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2826) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 157,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2828), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2829) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 158,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2831), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2831) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 159,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2839), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2840) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 160,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2842), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2842) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 161,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2844), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2845) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 162,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2847), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2848) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 167,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2850), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2850) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 173,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2852), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2853) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 175,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2933), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2933) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 176,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2936), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2936) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 177,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2938), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2939) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 178,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2941), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2941) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 179,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2943), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2944) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 180,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2946), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2947) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 181,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2949), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2949) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 182,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2951), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2952) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 183,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2954), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2954) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 184,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2956), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2957) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 185,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2959), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2960) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 186,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2961), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2962) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 187,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2964), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2965) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 188,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2966), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2967) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 189,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2969), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2969) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 190,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2971), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2972) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 191,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2974), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2974) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 192,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2977), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2977) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 193,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2979), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2980) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 194,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2982), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2982) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 195,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2984), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2984) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 196,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2986), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2987) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 197,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2989), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2989) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 198,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2991), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2992) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 199,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2994), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2994) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 200,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2996), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2997) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 201,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2999), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3000) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 202,
                columns: new[] { "CreatedOn", "DisplayName", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3002), "Other", new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3002) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 203,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3039), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3040) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 204,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3042), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3043) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 205,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3082), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3083) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 206,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3085), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3086) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 207,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3088), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3088) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 208,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3090), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3091) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 209,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3093), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3093) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 210,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3095), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3096) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 211,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3098), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3098) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 212,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3100), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3101) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 213,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3103), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3103) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 214,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3105), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3106) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 215,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3108), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3108) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 216,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3110), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3111) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 217,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3113), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3114) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 218,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3116), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3117) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 219,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3119), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3119) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 220,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3121), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3122) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 221,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3124), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3125) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 222,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3135), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3136) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 223,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3138), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3138) });

            migrationBuilder.InsertData(
                table: "MasterCodes",
                columns: new[] { "Id", "CodeName", "CodeType", "CreatedBy", "CreatedOn", "DisplayName", "IsActive", "IsDeleted", "ModifiedBy", "ModifiedOn", "SortOrder" },
                values: new object[,]
                {
                    { 224, "EvaluationPending", "ApplicationStatus", 1, new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3189), "Applicant Evaluation Pending", true, false, 1, new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3189), 60 },
                    { 225, "OfferAcceptancePending", "ApplicationStatus", 1, new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3191), "Offer Acceptance Pending", true, false, 1, new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3192), 70 },
                    { 226, "OfferAcceptedJoiningPending", "ApplicationStatus", 1, new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3194), "Offer Accepted But Pending For Joining", true, false, 1, new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3194), 80 },
                    { 227, "OfferAcceptedButNotJoin", "ApplicationStatus", 1, new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3196), "Offer Accepted But Did Not Join", true, false, 1, new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3197), 90 },
                    { 228, "ResentOffered", "ApplicationStatus", 1, new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3198), "Offer Resent", true, false, 1, new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3199), 100 },
                    { 229, "ApplicantDeclinedOffer", "ApplicationStatus", 1, new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3201), "Applicant Declined Offer", true, false, 1, new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3202), 110 },
                    { 230, "OfferRevoked", "ApplicationStatus", 1, new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3204), "Offer Revoked", true, false, 1, new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3204), 120 },
                    { 231, "OfferWithdrawn", "ApplicationStatus", 1, new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3207), "Offer Withdrawn", true, false, 1, new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3208), 130 },
                    { 232, "Joined", "ApplicationStatus", 1, new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3209), "Joined", true, false, 1, new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3210), 140 }
                });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3326), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3326) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3330), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3331) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3333), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3333) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3335), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3336) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3338), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3338) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3341), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3342) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3344), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3344) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3346), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3347) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3349), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3349) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2453), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2455) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2461), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2462) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2464), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2464) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2466), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2467) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2468), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2469) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2471), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2472) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2474), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2475) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2477), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2477) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2479), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2480) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2482), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2482) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2484), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2485) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2487), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2487) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2489), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2490) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2492), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2492) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2499), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2499) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2501), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2502) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2504), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2504) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2506), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2507) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2509), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2509) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2511), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2512) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2514), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2514) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2516), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2517) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2519), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2519) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2521), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2521) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2523), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2524) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2526), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2526) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2528), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2529) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2531), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2531) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2533), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2534) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2535), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2536) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2538), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2538) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2540), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2541) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2542), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2543) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2545), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2546) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2548), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2548) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2557), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2557) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2560), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2560) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2562), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2562) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2564), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2565) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2567), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2567) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2569), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2570) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2571), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2572) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2574), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2574) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2576), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2577) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2579), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2579) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2581), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2581) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3416), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3417) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3421), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3421) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3423), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3423) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3425), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3426) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3427), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3428) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3430), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3430) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3432), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3432) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3434), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3434) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3436), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3436) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3438), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3439) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3440), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3441) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3442), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3443) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3444), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3445) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3447), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3447) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3449), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3449) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3451), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3451) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3453), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3454) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3456), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3456) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3458), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3458) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3460), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3460) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3462), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3462) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3464), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3464) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3466), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3466) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3468), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3468) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3470), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(3471) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2034), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2035) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2040), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2046) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2054), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2055) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2056), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2057) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2059), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2059) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2068), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2068) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2070), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2070) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2072), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2072) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2074), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2075) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2077), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2077) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2079), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2080) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2081), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2082) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2083), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2084) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2086), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2086) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2088), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2088) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2090), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2090) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2092), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2092) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2095), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2095) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2097), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2097) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2099), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2099) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2101), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2102) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2103), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2104) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2105), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2106) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2108), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2108) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2110), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2110) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2112), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2113) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2114), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2115) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2116), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2117) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2118), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2119) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2121), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2121) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2123), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2123) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2125), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2125) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2127), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2128) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2130), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2131) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2132), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2133) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2134), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2135) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2137), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2137) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2139), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2139) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2141), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2141) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2143), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2143) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2145), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2146) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2148), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2148) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2150), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2150) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2152), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2153) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2154), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2155) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2156), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2157) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2159), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2159) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2161), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2161) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2163), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2164) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2165), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2166) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2167), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2168) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2169), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2170) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2172), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2172) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2174), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2176) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2177), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2178) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2179), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2180) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2181), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2182) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2184), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2184) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2186), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2186) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2188), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2188) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2190), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2191) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2192), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2193) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2195), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2195) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2197), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2197) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2199), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2199) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2202), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2203) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2205), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2205) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2207), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2207) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 69,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2209), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2209) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 70,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2211), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2212) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 71,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2213), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2214) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 72,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2216), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2217) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 73,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2219), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2219) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 74,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2221), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2221) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 75,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2223), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2223) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 76,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2225), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2226) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 77,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2227), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2228) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 78,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2230), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2230) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 79,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2232), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2232) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 80,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2234), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2234) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 81,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2245), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2245) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 82,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2247), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2247) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 83,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2249), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2250) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 84,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2251), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2252) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 85,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2253), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2254) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 86,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2256), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2256) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 87,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2258), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2258) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 88,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2260), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2260) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 89,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2262), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2262) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 90,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2264), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2265) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 91,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2266), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2267) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 92,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2268), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2269) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 93,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2271), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(2271) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(1845), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(1846) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(1850), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(1851) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(1853), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(1853) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(1855), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(1856) });

            migrationBuilder.UpdateData(
                table: "UserRoleMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(1736), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(1736) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(737), new DateTime(2025, 10, 15, 16, 29, 33, 634, DateTimeKind.Local).AddTicks(742), "$2a$11$Zh5seKNCeRScKBlA1vVem.FP5xv1SX1BUb7RBvpbdOX2W8olUjlHm" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 224);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 225);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 226);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 227);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 228);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 229);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 230);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 231);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 232);

            migrationBuilder.AlterColumn<string>(
                name: "IdentificationNumber",
                table: "Applicants",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "IdentificationId",
                table: "Applicants",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(403), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(404) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(408), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(409) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(411), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(412) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(414), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(415) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(417), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(418) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(421), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(421) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(424), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(424) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(427), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(427) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(430), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(430) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(433), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(434) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(436), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(436) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(439), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(439) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(442), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(442) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(445), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(445) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(448), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(448) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(450), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(451) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(453), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(454) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 118,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(456), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(457) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 119,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(459), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(460) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 120,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(462), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(463) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 121,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(465), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(466) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 122,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(468), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(469) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 123,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(471), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(472) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 124,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(474), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(475) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 125,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(484), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(484) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 126,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(487), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(488) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 127,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(490), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(490) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 128,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(493), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(493) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 129,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(496), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(496) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 130,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(499), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(499) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 131,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(502), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(502) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 132,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(505), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(505) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 133,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(508), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(508) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 134,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(511), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(512) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 135,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(514), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(515) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 136,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(517), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(518) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 137,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(520), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(521) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 138,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(523), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(524) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 139,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(526), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(527) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 140,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(529), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(529) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 141,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(532), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(532) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 142,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(535), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(535) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 143,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(538), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(538) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 144,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(540), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(541) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 145,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(543), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(544) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 146,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(546), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(547) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 147,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(549), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(550) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 148,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(552), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(553) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 149,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(555), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(556) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 150,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(558), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(558) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 151,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(561), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(561) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 152,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(563), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(564) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 153,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(566), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(567) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 154,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(569), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(570) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 155,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(572), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(573) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 156,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(575), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(576) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 157,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(578), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(578) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 158,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(581), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(581) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 159,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(584), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(584) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 160,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(586), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(587) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 161,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(589), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(590) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 162,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(592), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(593) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 167,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(595), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(596) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 173,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(598), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(598) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 175,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(686), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(687) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 176,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(690), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(690) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 177,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(692), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(693) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 178,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(695), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(696) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 179,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(698), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(699) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 180,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(701), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(702) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 181,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(704), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(705) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 182,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(707), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(708) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 183,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(710), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(711) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 184,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(714), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(714) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 185,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(717), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(717) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 186,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(720), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(720) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 187,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(722), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(723) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 188,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(725), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(725) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 189,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(727), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(728) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 190,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(731), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(732) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 191,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(734), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(735) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 192,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(737), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(738) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 193,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(740), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(741) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 194,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(743), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(744) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 195,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(746), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(747) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 196,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(749), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(750) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 197,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(752), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(753) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 198,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(755), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(756) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 199,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(758), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(758) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 200,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(761), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(761) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 201,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(763), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(764) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 202,
                columns: new[] { "CreatedOn", "DisplayName", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(767), "OTHER", new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(767) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 203,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(822), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(823) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 204,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(826), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(826) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 205,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(860), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(860) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 206,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(863), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(864) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 207,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(866), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(867) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 208,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(869), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(869) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 209,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(872), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(872) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 210,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(875), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(876) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 211,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(878), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(878) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 212,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(881), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(881) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 213,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(883), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(884) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 214,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(887), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(888) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 215,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(890), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(891) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 216,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(893), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(893) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 217,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(896), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(896) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 218,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(899), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(899) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 219,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(902), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(902) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 220,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(905), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(905) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 221,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(908), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(908) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 222,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(911), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(912) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 223,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(914), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(915) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(976), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(977) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(981), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(981) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(984), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(984) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(987), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(987) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(990), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(990) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(993), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(994) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(996), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(997) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(999), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1000) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1002), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1003) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(175), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(176) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(180), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(180) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(182), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(183) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(185), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(186) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(188), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(188) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(191), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(192) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(194), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(194) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(196), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(197) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(199), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(200) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(202), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(203) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(205), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(206) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(208), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(209) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(218), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(218) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(221), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(221) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(224), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(224) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(226), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(227) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(229), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(230) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(233), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(233) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(235), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(236) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(238), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(239) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(241), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(241) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(243), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(244) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(246), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(247) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(249), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(249) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(251), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(252) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(254), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(255) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(257), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(257) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(260), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(260) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(262), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(263) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(265), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(266) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(268), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(268) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(271), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(271) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(273), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(274) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(277), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(277) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(279), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(280) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(282), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(283) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(285), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(285) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(288), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(288) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(290), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(291) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(293), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(294) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(296), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(296) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(298), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(299) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(301), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(302) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(304), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(304) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(306), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(307) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(309), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(310) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1100), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1101) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1104), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1105) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1107), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1107) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1109), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1110) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1112), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1112) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1114), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1115) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1117), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1118) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1119), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1120) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1122), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1123) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1125), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1126) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1127), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1128) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1130), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1131) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1132), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1133) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1135), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1135) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1137), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1138) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1140), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1140) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1142), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1142) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1144), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1145) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1147), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1147) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1149), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1150) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1151), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1152) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1154), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1154) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1156), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1157) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1159), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1159) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1161), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1162) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9738), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9739) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9744), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9753) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9767), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9767) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9769), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9770) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9772), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9772) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9778), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9779) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9781), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9782) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9784), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9784) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9787), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9788) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9790), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9791) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9793), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9794) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9796), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9796) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9798), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9799) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9801), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9801) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9804), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9804) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9806), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9807) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9809), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9809) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9812), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9812) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9814), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9815) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9817), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9818) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9819), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9820) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9822), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9823) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9825), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9825) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9827), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9828) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9830), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9831) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9833), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9834) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9836), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9836) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9838), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9839) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9841), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9842) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9844), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9845) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9847), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9847) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9850), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9850) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9852), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9853) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9856), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9856) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9858), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9859) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9861), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9861) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9863), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9864) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9866), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9866) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9869), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9869) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9871), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9872) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9874), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9874) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9876), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9877) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9879), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9879) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9882), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9882) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9884), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9885) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9887), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9887) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9889), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9890) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9892), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9892) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9894), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9895) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9926), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9927) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9929), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9929) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9931), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9932) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9934), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9935) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9937), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9937) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9939), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9940) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9942), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9942) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9944), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9945) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9947), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9947) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9949), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9950) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9952), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9952) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9954), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9955) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9957), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9957) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9959), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9960) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9962), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9962) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9964), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9965) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9968), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9968) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9970), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9971) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9973), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9973) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 69,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9975), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9976) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 70,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9977), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9978) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 71,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9980), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9980) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 72,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9982), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9983) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 73,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9985), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9985) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 74,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9987), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9988) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 75,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9990), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9990) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 76,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9992), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9992) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 77,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9994), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9995) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 78,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9996), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9997) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 79,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9999), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9999) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 80,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(1), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(2) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 81,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(4), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(4) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 82,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(6), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(7) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 83,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(9), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(9) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 84,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(11), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(12) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 85,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(14), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(14) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 86,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(16), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(17) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 87,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(18), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(19) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 88,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(21), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(21) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 89,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(23), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(24) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 90,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(26), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(26) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 91,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(28), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(29) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 92,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(30), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(31) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 93,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(33), new DateTime(2025, 10, 13, 16, 48, 8, 494, DateTimeKind.Local).AddTicks(33) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9585), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9585) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9591), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9591) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9594), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9594) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9597), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9597) });

            migrationBuilder.UpdateData(
                table: "UserRoleMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9484), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(9486) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(8521), new DateTime(2025, 10, 13, 16, 48, 8, 493, DateTimeKind.Local).AddTicks(8528), "$2a$11$QHunR9Z2CayoNlBp94peg.D.h/0JVv.7YKt.waQnyxsOeRHOler6." });
        }
    }
}
