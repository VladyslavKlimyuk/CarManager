using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarManager.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCarSystem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.AddColumn<string>(
            //    name: "TransmissionType",
            //    table: "Cars",
            //    type: "text",
            //    nullable: false,
            //    defaultValue: "None");

            //migrationBuilder.AddColumn<string>(
            //    name: "FuelType",
            //    table: "Cars",
            //    type: "text",
            //    nullable: false,
            //    defaultValue: "None");

            //migrationBuilder.AddColumn<string>(
            //    name: "EngineType",
            //    table: "Cars",
            //    type: "text",
            //    nullable: false,
            //    defaultValue: "None");

            migrationBuilder.AddColumn<string>(
                name: "BodyType",
                table: "Cars",
                type: "text",
                nullable: false,
                defaultValue: "None");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropColumn(
            //    name: "TransmissionType",
            //    table: "Cars");

            //migrationBuilder.DropColumn(
            //    name: "FuelType",
            //    table: "Cars");

            //migrationBuilder.DropColumn(
            //    name: "EngineType",
            //    table: "Cars");

            migrationBuilder.DropColumn(
                name: "BodyType",
                table: "Cars");
        }
    }
}
