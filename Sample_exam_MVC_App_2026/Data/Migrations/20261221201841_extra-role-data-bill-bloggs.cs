using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Sample_exam_MVC_App_2026.Data.Migrations
{
    /// <inheritdoc />
    public partial class extraroledatabillbloggs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "305a900a-1917-4566-80f4-d85e096f6ce8", "c2187c7d-2da2-4f34-8bc4-aba670f8767a" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "fd265f59-ff3a-4540-b191-2b34959ae49e", "c2187c7d-2da2-4f34-8bc4-aba670f8767a" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "305a900a-1917-4566-80f4-d85e096f6ce8");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "fd265f59-ff3a-4540-b191-2b34959ae49e");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "c2187c7d-2da2-4f34-8bc4-aba670f8767a");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "1ad07bd5-2aab-4b8f-96a7-330490562fdc", "332034c5-c3de-480a-b6b5-5e47cd85d252", "Employee", "EMPLOYEE" },
                    { "b3388246-c54f-4c2b-935f-bda5b663d2d0", "f24b6c2b-db3c-4f35-92c3-97ec3e5081ea", "FlightDesk", "FLIGHTDESK" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { "32a27224-705f-4577-8a82-1fbaf46d1292", 0, "924a5d81-70a1-4203-8ddf-3c67fd840272", "bill.bloggs@atu.ie", true, false, null, null, "BILL.BLOGGS@ATU.IE", "AQAAAAIAAYagAAAAEFy6npEDfSHZKkGsHcUzRu33p5/37not5SMg3YbbWEEaLrZsZ/Ie7+Xjx+vABz1iZA==", null, false, "50d99912-e61d-406b-b54f-097ba405e3dd", false, "bill.bloggs@atu.ie" },
                    { "6b36debf-c71c-46ca-937a-ded843e6f3e0", 0, "2579040b-65e8-4069-a69b-b4de2713247a", "paul.powell@atu.ie", true, false, null, null, "PAUL.POWELL@ATU.IE", "AQAAAAIAAYagAAAAEM5TQflHl9qlXi9BDhdhLtXqCBEq4/BuYD4XQVa7+mtVSwNZSNBKsqg7rLsY6mXzVg==", null, false, "beeccf71-0bf5-4a60-84b9-403f38b52ffc", false, "paul.powell@atu.ie" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[,]
                {
                    { "1ad07bd5-2aab-4b8f-96a7-330490562fdc", "32a27224-705f-4577-8a82-1fbaf46d1292" },
                    { "1ad07bd5-2aab-4b8f-96a7-330490562fdc", "6b36debf-c71c-46ca-937a-ded843e6f3e0" },
                    { "b3388246-c54f-4c2b-935f-bda5b663d2d0", "6b36debf-c71c-46ca-937a-ded843e6f3e0" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "1ad07bd5-2aab-4b8f-96a7-330490562fdc", "32a27224-705f-4577-8a82-1fbaf46d1292" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "1ad07bd5-2aab-4b8f-96a7-330490562fdc", "6b36debf-c71c-46ca-937a-ded843e6f3e0" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "b3388246-c54f-4c2b-935f-bda5b663d2d0", "6b36debf-c71c-46ca-937a-ded843e6f3e0" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1ad07bd5-2aab-4b8f-96a7-330490562fdc");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "b3388246-c54f-4c2b-935f-bda5b663d2d0");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "32a27224-705f-4577-8a82-1fbaf46d1292");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "6b36debf-c71c-46ca-937a-ded843e6f3e0");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "305a900a-1917-4566-80f4-d85e096f6ce8", "df9e8772-5488-4b44-9a26-b968abea8780", "FlightDesk", "FLIGHTDESK" },
                    { "fd265f59-ff3a-4540-b191-2b34959ae49e", "363c96ee-700c-433b-b9f7-25f4f76a6c9f", "Employee", "EMPLOYEE" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "c2187c7d-2da2-4f34-8bc4-aba670f8767a", 0, "e117e98e-b6f9-4b7f-8ec8-50431b4ff235", "paul.powell@atu.ie", true, false, null, null, "PAUL.POWELL@ATU.IE", "AQAAAAIAAYagAAAAEDBNxvQJDJExKcKSvJ89mwQ9qiRj4ucOiSa1fpf7y8igvHEYff1R+uXkh6eU8G7sqA==", null, false, "e92c847b-b15f-403c-913a-3523e02c1bbb", false, "paul.powell@atu.ie" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[,]
                {
                    { "305a900a-1917-4566-80f4-d85e096f6ce8", "c2187c7d-2da2-4f34-8bc4-aba670f8767a" },
                    { "fd265f59-ff3a-4540-b191-2b34959ae49e", "c2187c7d-2da2-4f34-8bc4-aba670f8767a" }
                });
        }
    }
}
