using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace JobPortal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddEducationMasterCodes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Specialization",
                table: "Educations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4719), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4720) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4730), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4730) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4732), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4733) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4735), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4735) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4737), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4737) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4740), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4740) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4742), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4742) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4744), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4745) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4747), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4747) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4749), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4750) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4752), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4752) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4754), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4754) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4756), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4757) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4759), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4759) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4761), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4761) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4763), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4764) });

            migrationBuilder.UpdateData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4765), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4766) });

            migrationBuilder.InsertData(
                table: "MasterCodes",
                columns: new[] { "Id", "CodeName", "CodeType", "CreatedBy", "CreatedOn", "DisplayName", "IsActive", "IsDeleted", "ModifiedBy", "ModifiedOn", "SortOrder" },
                values: new object[,]
                {
                    { 118, "10thOrSSC", "Education", 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4775), "10th Grade / Secondary School Certificate (SSC)", true, false, 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4775), 10 },
                    { 119, "12thOrHSC", "Education", 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4777), "12th Grade / Higher Secondary Certificate (HSC)", true, false, 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4778), 11 },
                    { 120, "Diploma", "Education", 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4779), "Diploma (after 10th or 12th)", true, false, 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4780), 12 },
                    { 121, "BA", "Education", 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4782), "Bachelor of Arts (BA)", true, false, 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4782), 13 },
                    { 122, "BSc", "Education", 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4784), "Bachelor of Science (BSc)", true, false, 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4784), 14 },
                    { 123, "BCom", "Education", 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4786), "Bachelor of Commerce (BCom)", true, false, 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4787), 15 },
                    { 124, "BBA", "Education", 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4789), "Bachelor of Business Administration (BBA)", true, false, 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4789), 16 },
                    { 125, "BCA", "Education", 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4791), "Bachelor of Computer Applications (BCA)", true, false, 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4791), 17 },
                    { 126, "BE_BTech", "Education", 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4793), "Bachelor of Engineering / Technology (BE/BTech)", true, false, 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4794), 18 },
                    { 127, "BArch", "Education", 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4795), "Bachelor of Architecture (BArch)", true, false, 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4796), 19 },
                    { 128, "BPharm", "Education", 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4798), "Bachelor of Pharmacy (BPharm)", true, false, 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4798), 20 },
                    { 129, "BEd", "Education", 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4800), "Bachelor of Education (BEd)", true, false, 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4800), 21 },
                    { 130, "MA", "Education", 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4802), "Master of Arts (MA)", true, false, 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4803), 22 },
                    { 131, "MSc", "Education", 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4805), "Master of Science (MSc)", true, false, 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4805), 23 },
                    { 132, "MCom", "Education", 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4807), "Master of Commerce (MCom)", true, false, 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4807), 24 },
                    { 133, "MBA", "Education", 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4809), "Master of Business Administration (MBA)", true, false, 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4810), 25 },
                    { 134, "MCA", "Education", 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4812), "Master of Computer Applications (MCA)", true, false, 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4812), 26 },
                    { 135, "ME_MTech", "Education", 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4814), "Master of Engineering / Technology (ME/MTech)", true, false, 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4815), 27 },
                    { 136, "MArch", "Education", 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4817), "Master of Architecture (MArch)", true, false, 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4817), 28 },
                    { 137, "MPharm", "Education", 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4819), "Master of Pharmacy (MPharm)", true, false, 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4819), 29 },
                    { 138, "MEd", "Education", 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4821), "Master of Education (MEd)", true, false, 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4822), 30 },
                    { 139, "MPhil", "Education", 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4823), "Master of Philosophy (MPhil)", true, false, 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4824), 31 },
                    { 140, "PhD", "Education", 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4826), "Doctor of Philosophy (PhD)", true, false, 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4826), 32 },
                    { 141, "PostDoc", "Education", 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4828), "Postdoctoral Research", true, false, 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4828), 33 },
                    { 142, "ITI", "Education", 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4830), "ITI (Industrial Training Institute)", true, false, 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4831), 34 },
                    { 143, "Polytechnic", "Education", 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4833), "Polytechnic", true, false, 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4833), 35 },
                    { 144, "CA", "Education", 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4835), "Chartered Accountant (CA)", true, false, 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4835), 36 },
                    { 145, "CS", "Education", 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4837), "Company Secretary (CS)", true, false, 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4838), 37 },
                    { 146, "CMA", "Education", 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4839), "Cost and Management Accountant (CMA)", true, false, 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4840), 38 },
                    { 147, "LLB", "Education", 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4842), "Law Degree (LLB)", true, false, 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4842), 39 },
                    { 148, "LLM", "Education", 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4844), "Law Degree (LLM)", true, false, 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4844), 40 },
                    { 149, "MBBS", "Education", 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4846), "Medical Degree (MBBS)", true, false, 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4847), 41 },
                    { 150, "BDS", "Education", 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4849), "Medical Degree (BDS)", true, false, 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4849), 42 },
                    { 151, "BAMS", "Education", 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4851), "Medical Degree (BAMS)", true, false, 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4851), 43 },
                    { 152, "BHMS", "Education", 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4853), "Medical Degree (BHMS)", true, false, 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4854), 44 },
                    { 153, "MD", "Education", 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4855), "Medical Degree (MD)", true, false, 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4856), 45 },
                    { 154, "MS", "Education", 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4858), "Medical Degree (MS)", true, false, 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4858), 46 },
                    { 155, "AssociateDegree", "Education", 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4860), "Associate Degree", true, false, 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4861), 47 },
                    { 156, "GED", "Education", 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4862), "GED (General Educational Development)", true, false, 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4863), 48 },
                    { 157, "Other", "Education", 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4865), "Other", true, false, 1, new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4865), 49 }
                });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4963), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4964) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4974), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4975) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4977), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4977) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4979), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4979) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4981), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4982) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4984), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4984) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4986), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4987) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4989), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4989) });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4991), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4992) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4499), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4500) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4510), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4511) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4513), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4514) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4515), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4516) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4518), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4518) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4520), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4521) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4522), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4523) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4525), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4525) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4527), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4527) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4530), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4530) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4532), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4532) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4534), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4534) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4536), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4537) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4538), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4539) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4544), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4544) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4546), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4546) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4548), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4549) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4551), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4551) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4553), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4553) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4555), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4555) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4557), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4558) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4559), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4560) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4562), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4562) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4564), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4564) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4566), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4567) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4568), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4569) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4571), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4571) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4573), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4573) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4575), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4575) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4577), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4578) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4579), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4580) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4582), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4582) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4584), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4584) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4586), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4587) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4589), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4589) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4591), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4591) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4593), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4594) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4595), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4596) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4604), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4604) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4606), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4607) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4608), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4609) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4611), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4611) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4613), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4613) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4615), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4615) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4617), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4618) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4619), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4620) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5059), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5060) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5067), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5067) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5069), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5069) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5071), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5071) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5073), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5073) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5075), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5076) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5077), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5078) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5079), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5080) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5082), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5082) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5084), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5084) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5086), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5086) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5088), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5088) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5090), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5090) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5092), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5092) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5094), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5094) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5096), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5096) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5098), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5098) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5100), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5101) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5102), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5103) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5105), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5105) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5107), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5107) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5109), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5109) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5111), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5111) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5113), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5113) });

            migrationBuilder.UpdateData(
                table: "RoleMenuMappings",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5115), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(5115) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4010), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4012) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4022), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4029) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4042), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4043) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4045), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4046) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4048), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4048) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4076), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4076) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4091), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4092) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4094), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4095) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4097), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4098) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4101), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4101) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4103), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4104) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4106), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4107) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4108), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4109) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4111), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4111) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4113), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4114) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4115), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4116) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4118), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4118) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4121), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4121) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4123), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4123) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4125), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4126) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4136), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4136) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4138), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4139) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4141), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4142) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4144), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4145) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4146), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4147) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4149), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4149) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4151), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4152) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4154), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4154) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4156), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4157) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4159), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4159) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4161), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4162) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4164), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4164) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4166), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4167) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4170), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4171) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4173), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4173) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4175), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4176) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4178), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4178) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4180), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4181) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4183), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4183) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4185), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4186) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4188), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4188) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4190), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4191) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4193), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4193) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4195), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4196) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4197), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4198) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4200), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4200) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4202), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4203) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4205), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4206) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4207), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4208) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4210), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4210) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4213), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4213) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4217), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4218) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4220), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4220) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4222), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4223) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4225), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4225) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4227), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4228) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4231), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4232) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4233), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4234) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4236), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4236) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4238), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4239) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4241), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4241) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4243), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4244) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4246), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4246) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4249), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4250) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4252), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4252) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4256), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4256) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4258), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4259) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4260), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4261) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 69,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4263), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4263) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 70,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4265), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4266) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 71,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4268), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4269) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 72,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4271), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4272) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 73,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4274), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4274) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 74,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4276), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4277) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 75,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4279), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4279) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 76,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4281), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4282) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 77,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4284), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4284) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 78,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4286), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4287) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 79,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4289), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4289) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 80,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4291), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4292) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 81,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4294), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4294) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 82,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4296), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4297) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 83,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4298), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4299) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 84,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4301), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4301) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 85,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4311), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4311) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 86,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4313), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4314) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 87,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4316), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4316) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 88,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4318), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4319) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 89,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4321), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4321) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 90,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4323), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4324) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 91,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4326), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4326) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 92,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4328), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4329) });

            migrationBuilder.UpdateData(
                table: "RolePermissionMappings",
                keyColumn: "Id",
                keyValue: 93,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4331), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(4331) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(3785), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(3786) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(3799), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(3800) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(3803), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(3803) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(3805), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(3806) });

            migrationBuilder.UpdateData(
                table: "UserRoleMappings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(3674), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(3675) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "ModifiedOn", "Password" },
                values: new object[] { new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(2869), new DateTime(2025, 10, 10, 12, 53, 45, 999, DateTimeKind.Local).AddTicks(2874), "$2a$11$qEQXQ9WbjqWx9XRIT6X5BO29j0IiG4xXN/Q1yOQXPTfIm6WsnHfbi" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 118);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 119);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 120);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 121);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 122);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 123);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 124);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 125);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 126);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 127);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 128);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 129);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 130);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 131);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 132);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 133);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 134);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 135);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 136);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 137);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 138);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 139);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 140);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 141);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 142);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 143);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 144);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 145);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 146);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 147);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 148);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 149);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 150);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 151);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 152);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 153);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 154);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 155);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 156);

            migrationBuilder.DeleteData(
                table: "MasterCodes",
                keyColumn: "Id",
                keyValue: 157);

            migrationBuilder.DropColumn(
                name: "Specialization",
                table: "Educations");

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
        }
    }
}
