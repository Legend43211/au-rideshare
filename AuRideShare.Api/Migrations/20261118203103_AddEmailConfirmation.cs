using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuRideShare.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddEmailConfirmation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "EmailConfirmationTokenExpires",
                table: "Brugere",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmailConfirmationTokenHash",
                table: "Brugere",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "EmailConfirmed",
                table: "Brugere",
                type: "boolean",
                nullable: false,
                defaultValue: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EmailConfirmationTokenExpires",
                table: "Brugere");

            migrationBuilder.DropColumn(
                name: "EmailConfirmationTokenHash",
                table: "Brugere");

            migrationBuilder.DropColumn(
                name: "EmailConfirmed",
                table: "Brugere");
        }
    }
}
