using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Sample_exam_DataModel_2026.Migrations
{
    /// <inheritdoc />
    public partial class datamigrationS000000095 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Passengers_Flights_FlightNumber",
                table: "Passengers");

            migrationBuilder.AlterColumn<int>(
                name: "FlightNumber",
                table: "Passengers",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.InsertData(
                table: "Flights",
                columns: new[] { "FlightID", "Country", "DepartureDate", "Destination", "FlightNumber", "MaxSeats", "Origin" },
                values: new object[,]
                {
                    { 1, "Italy", new DateTime(2021, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rome", "IT-001", 110, "Dublin" },
                    { 2, "England", new DateTime(2022, 1, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "London", "EN-002", 110, "Dublin" },
                    { 3, "France", new DateTime(2022, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Paris", "FR-001", 120, "Dublin" },
                    { 4, "Belguim", new DateTime(2022, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Brussels", "BE-001", 88, "Dublin" },
                    { 5, "Ireland", new DateTime(2022, 1, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dublin", "DU-001", 110, "London" }
                });

            migrationBuilder.InsertData(
                table: "Passengers",
                columns: new[] { "PassengerID", "BaggageCharge", "FlightNumber", "Name", "TicketPrice", "TicketType" },
                values: new object[,]
                {
                    { 1, 30.00m, 2, "Fred Farnell", 51.83m, "Economy" },
                    { 2, 10.00m, 2, "Tom Mc Manus", 127.00m, "First Class" },
                    { 3, 10.00m, 3, "Bill Trimble", 140.00m, "First Class" },
                    { 4, 15.00m, 4, "Fidelma Mc Donald", 50.92m, "Economy" },
                    { 5, 15.00m, 1, "Mary Malone", 66.22m, "Economy" },
                    { 6, 10.00m, 5, "Tom Mc Manus", 127.00m, "First Class" }
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Passengers_Flights_FlightNumber",
                table: "Passengers",
                column: "FlightNumber",
                principalTable: "Flights",
                principalColumn: "FlightID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Passengers_Flights_FlightNumber",
                table: "Passengers");

            migrationBuilder.DeleteData(
                table: "Passengers",
                keyColumn: "PassengerID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Passengers",
                keyColumn: "PassengerID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Passengers",
                keyColumn: "PassengerID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Passengers",
                keyColumn: "PassengerID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Passengers",
                keyColumn: "PassengerID",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Passengers",
                keyColumn: "PassengerID",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Flights",
                keyColumn: "FlightID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Flights",
                keyColumn: "FlightID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Flights",
                keyColumn: "FlightID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Flights",
                keyColumn: "FlightID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Flights",
                keyColumn: "FlightID",
                keyValue: 5);

            migrationBuilder.AlterColumn<int>(
                name: "FlightNumber",
                table: "Passengers",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Passengers_Flights_FlightNumber",
                table: "Passengers",
                column: "FlightNumber",
                principalTable: "Flights",
                principalColumn: "FlightID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
