using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sample_exam_MVC_App_2026.Data.Migrations
{
    /// <inheritdoc />
    public partial class Datauserroleadded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
        }
    }
}
