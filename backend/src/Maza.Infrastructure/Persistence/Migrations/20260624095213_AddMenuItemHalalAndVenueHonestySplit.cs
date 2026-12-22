using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Maza.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddMenuItemHalalAndVenueHonestySplit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "honesty_score",
                table: "venues",
                newName: "prices_match_menu_score");

            migrationBuilder.AddColumn<decimal>(
                name: "portions_match_photo_score",
                table: "venues",
                type: "numeric(3,2)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "is_halal",
                table: "menu_items",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<string>(
                name: "description_en",
                table: "badges",
                type: "character varying(280)",
                maxLength: 280,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "description_ru",
                table: "badges",
                type: "character varying(280)",
                maxLength: 280,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "description_tj",
                table: "badges",
                type: "character varying(280)",
                maxLength: 280,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "portions_match_photo_score",
                table: "venues");

            migrationBuilder.DropColumn(
                name: "is_halal",
                table: "menu_items");

            migrationBuilder.DropColumn(
                name: "description_en",
                table: "badges");

            migrationBuilder.DropColumn(
                name: "description_ru",
                table: "badges");

            migrationBuilder.DropColumn(
                name: "description_tj",
                table: "badges");

            migrationBuilder.RenameColumn(
                name: "prices_match_menu_score",
                table: "venues",
                newName: "honesty_score");
        }
    }
}
