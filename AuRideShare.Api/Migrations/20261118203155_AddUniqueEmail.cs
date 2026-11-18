using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuRideShare.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueEmail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Brugere_Email",
                table: "Brugere",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Brugere_Email",
                table: "Brugere");
        }
    }
}
