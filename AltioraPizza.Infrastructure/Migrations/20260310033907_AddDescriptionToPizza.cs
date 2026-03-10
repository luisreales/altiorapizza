using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AltioraPizza.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDescriptionToPizza : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Decription",
                table: "Pizzas",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Decription",
                table: "Pizzas");
        }
    }
}
