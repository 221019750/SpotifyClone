using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SpotifyClone.Migrations
{
    /// <inheritdoc />
    public partial class SongsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AudioFilePath",
                table: "Songs");

            migrationBuilder.RenameColumn(
                name: "CoverImagePath",
                table: "Songs",
                newName: "FileName");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "FileName",
                table: "Songs",
                newName: "CoverImagePath");

            migrationBuilder.AddColumn<string>(
                name: "AudioFilePath",
                table: "Songs",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }
    }
}
