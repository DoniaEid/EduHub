using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduHub.Migrations
{
    /// <inheritdoc />
    public partial class AddLessonResource : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ResourceUrl",
                table: "Lesson",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ResourceUrl",
                table: "Lesson");
        }
    }
}
