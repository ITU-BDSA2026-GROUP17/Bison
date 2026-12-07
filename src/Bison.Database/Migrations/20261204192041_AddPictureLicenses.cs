using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bison.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddPictureLicenses : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "License",
                table: "Posts",
                type: "INTEGER",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "License",
                table: "Posts");
        }
    }
}
