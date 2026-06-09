using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BaratrumApi.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTripsRequestsAndAutos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Autos_DriverId",
                table: "Autos");

            migrationBuilder.AddColumn<int>(
                name: "AutoId",
                table: "Trips",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Price",
                table: "Trips",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "SeatsCount",
                table: "BookingRequests",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Trips_AutoId",
                table: "Trips",
                column: "AutoId");

            migrationBuilder.CreateIndex(
                name: "IX_Autos_DriverId",
                table: "Autos",
                column: "DriverId");

            migrationBuilder.AddForeignKey(
                name: "FK_Trips_Autos_AutoId",
                table: "Trips",
                column: "AutoId",
                principalTable: "Autos",
                principalColumn: "AutoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Trips_Autos_AutoId",
                table: "Trips");

            migrationBuilder.DropIndex(
                name: "IX_Trips_AutoId",
                table: "Trips");

            migrationBuilder.DropIndex(
                name: "IX_Autos_DriverId",
                table: "Autos");

            migrationBuilder.DropColumn(
                name: "AutoId",
                table: "Trips");

            migrationBuilder.DropColumn(
                name: "Price",
                table: "Trips");

            migrationBuilder.DropColumn(
                name: "SeatsCount",
                table: "BookingRequests");

            migrationBuilder.CreateIndex(
                name: "IX_Autos_DriverId",
                table: "Autos",
                column: "DriverId",
                unique: true);
        }
    }
}
