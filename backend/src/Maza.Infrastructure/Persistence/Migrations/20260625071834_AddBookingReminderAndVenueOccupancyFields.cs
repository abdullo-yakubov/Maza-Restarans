using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Maza.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddBookingReminderAndVenueOccupancyFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "occupancy_status",
                table: "venues",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "occupancy_updated_at",
                table: "venues",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "secret_guest_notes",
                table: "venues",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "secret_guest_verified_at",
                table: "venues",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "reminder2h_sent_at",
                table: "bookings",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "reminder30m_sent_at",
                table: "bookings",
                type: "timestamp with time zone",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "occupancy_status",
                table: "venues");

            migrationBuilder.DropColumn(
                name: "occupancy_updated_at",
                table: "venues");

            migrationBuilder.DropColumn(
                name: "secret_guest_notes",
                table: "venues");

            migrationBuilder.DropColumn(
                name: "secret_guest_verified_at",
                table: "venues");

            migrationBuilder.DropColumn(
                name: "reminder2h_sent_at",
                table: "bookings");

            migrationBuilder.DropColumn(
                name: "reminder30m_sent_at",
                table: "bookings");
        }
    }
}
