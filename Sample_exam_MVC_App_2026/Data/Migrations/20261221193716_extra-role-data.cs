using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Sample_exam_MVC_App_2026.Data.Migrations
{
    /// <inheritdoc />
    public partial class extraroledata : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "0a19d826-01bf-4b90-b5ad-2921ec2efef3", "bd36125c-a904-41b6-ad36-00b67b6d73e3" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "0a19d826-01bf-4b90-b5ad-2921ec2efef3");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "bd36125c-a904-41b6-ad36-00b67b6d73e3");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "84c9d703-c338-4e36-a6d2-b617486d3f70", "914eebd4-dccf-4afc-9d1f-2bd01929a328", "Employee", "EMPLOYEE" },
                    { "85b803f3-878b-4657-8f14-c930b47a461a", "502642cc-3d93-4534-8e15-293149cc5fe8", "FlightDesk", "FLIGHTDESK" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "48a1389b-4800-4dcf-b36e-945c15c3b22e", 0, "38996f2a-8ed0-4d7a-8ec0-ac423c59dc64", "paul.powell@atu.ie", true, false, null, null, "PAUL.POWELL@ATU.IE", "AQAAAAIAAYagAAAAENDibctnGxtoa61XV3nWs0bM/w4bbGgNY5fHLwTEkO8kQy2Xf8hxmGgYdgQaV2W5zw==", null, false, "550aeca6-dd9c-4f42-be5e-260554e57262", false, "paul.powell@atu.ie" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[,]
                {
                    { "84c9d703-c338-4e36-a6d2-b617486d3f70", "48a1389b-4800-4dcf-b36e-945c15c3b22e" },
                    { "85b803f3-878b-4657-8f14-c930b47a461a", "48a1389b-4800-4dcf-b36e-945c15c3b22e" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "84c9d703-c338-4e36-a6d2-b617486d3f70", "48a1389b-4800-4dcf-b36e-945c15c3b22e" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "85b803f3-878b-4657-8f14-c930b47a461a", "48a1389b-4800-4dcf-b36e-945c15c3b22e" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "84c9d703-c338-4e36-a6d2-b617486d3f70");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "85b803f3-878b-4657-8f14-c930b47a461a");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "48a1389b-4800-4dcf-b36e-945c15c3b22e");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[] { "0a19d826-01bf-4b90-b5ad-2921ec2efef3", "b4e53dee-6823-4f2c-a5f3-98eb0f1fce59", "FlightDesk", "FLIGHTDESK" });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "bd36125c-a904-41b6-ad36-00b67b6d73e3", 0, "0690a132-27e9-429d-9624-05a0b79a345a", "paul.powell@atu.ie", true, false, null, null, "PAUL.POWELL@ATU.IE", "AQAAAAIAAYagAAAAEBlrtfE9gF6QWmzeOpGT0V/dqstyTAJ5M7IOMwT7DeBm5EFbxCbLcWCsgQpoZK1MMw==", null, false, "ac5991bb-64f1-4a41-87f4-e18227f2dd0e", false, "paul.powell@atu.ie" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "0a19d826-01bf-4b90-b5ad-2921ec2efef3", "bd36125c-a904-41b6-ad36-00b67b6d73e3" });
        }
    }
}
