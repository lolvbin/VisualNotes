using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VisualNotes.API.Migrations
{
    /// <inheritdoc />
    public partial class AddBoardNoteConnections : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BoardNoteConnections",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    BoardId = table.Column<int>(type: "INTEGER", nullable: false),
                    SourceNoteId = table.Column<int>(type: "INTEGER", nullable: false),
                    TargetNoteId = table.Column<int>(type: "INTEGER", nullable: false),
                    Label = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BoardNoteConnections", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BoardNoteConnections_Boards_BoardId",
                        column: x => x.BoardId,
                        principalTable: "Boards",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BoardNoteConnections_Notes_SourceNoteId",
                        column: x => x.SourceNoteId,
                        principalTable: "Notes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BoardNoteConnections_Notes_TargetNoteId",
                        column: x => x.TargetNoteId,
                        principalTable: "Notes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BoardNoteConnections_BoardId",
                table: "BoardNoteConnections",
                column: "BoardId");

            migrationBuilder.CreateIndex(
                name: "IX_BoardNoteConnections_SourceNoteId",
                table: "BoardNoteConnections",
                column: "SourceNoteId");

            migrationBuilder.CreateIndex(
                name: "IX_BoardNoteConnections_TargetNoteId",
                table: "BoardNoteConnections",
                column: "TargetNoteId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BoardNoteConnections");
        }
    }
}
