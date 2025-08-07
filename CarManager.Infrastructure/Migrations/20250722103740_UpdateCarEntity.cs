using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarManager.Infrastructure.Migrations
{
    public partial class UpdateCarEntity : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsSold",
                table: "Cars",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "BuyerId",
                table: "Cars",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SoldAt",
                table: "Cars",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Cars_BuyerId",
                table: "Cars",
                column: "BuyerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Cars_AspNetUsers_BuyerId",
                table: "Cars",
                column: "BuyerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cars_AspNetUsers_BuyerId",
                table: "Cars");

            migrationBuilder.DropIndex(
                name: "IX_Cars_BuyerId",
                table: "Cars");

            migrationBuilder.DropColumn(
                name: "IsSold",
                table: "Cars");

            migrationBuilder.DropColumn(
                name: "BuyerId",
                table: "Cars");

            migrationBuilder.DropColumn(
                name: "SoldAt",
                table: "Cars");
        }
    }
}
