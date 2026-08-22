using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VisualNotes.API.Migrations
{
    /// <inheritdoc />
    public partial class AddCanvasPropertiesToNote : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "Height",
                table: "Notes",
                type: "REAL",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "PositionX",
                table: "Notes",
                type: "REAL",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "PositionY",
                table: "Notes",
                type: "REAL",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "Width",
                table: "Notes",
                type: "REAL",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<int>(
                name: "ZIndex",
                table: "Notes",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Height",
                table: "Notes");

            migrationBuilder.DropColumn(
                name: "PositionX",
                table: "Notes");

            migrationBuilder.DropColumn(
                name: "PositionY",
                table: "Notes");

            migrationBuilder.DropColumn(
                name: "Width",
                table: "Notes");

            migrationBuilder.DropColumn(
                name: "ZIndex",
                table: "Notes");
        }
    }
}
