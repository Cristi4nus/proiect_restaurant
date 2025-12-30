using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace proiect_restaurant.Migrations
{
    /// <inheritdoc />
    public partial class RemoveCategorieColumnFromProdus2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Categorie",
                table: "Produs");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Categorie",
                table: "Produs",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
