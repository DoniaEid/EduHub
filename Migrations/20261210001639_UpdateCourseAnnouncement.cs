using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduHub.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCourseAnnouncement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CourseAnnouncement_Courses_CourseId",
                table: "CourseAnnouncement");

            migrationBuilder.DropForeignKey(
                name: "FK_CourseAnnouncement_InstructorProfile_InstructorId",
                table: "CourseAnnouncement");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CourseAnnouncement",
                table: "CourseAnnouncement");

            migrationBuilder.RenameTable(
                name: "CourseAnnouncement",
                newName: "CourseAnnouncements");

            migrationBuilder.RenameColumn(
                name: "CourseId",
                table: "CourseAnnouncements",
                newName: "LessonId");

            migrationBuilder.RenameIndex(
                name: "IX_CourseAnnouncement_InstructorId",
                table: "CourseAnnouncements",
                newName: "IX_CourseAnnouncements_InstructorId");

            migrationBuilder.RenameIndex(
                name: "IX_CourseAnnouncement_CourseId",
                table: "CourseAnnouncements",
                newName: "IX_CourseAnnouncements_LessonId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CourseAnnouncements",
                table: "CourseAnnouncements",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CourseAnnouncements_InstructorProfile_InstructorId",
                table: "CourseAnnouncements",
                column: "InstructorId",
                principalTable: "InstructorProfile",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CourseAnnouncements_Lesson_LessonId",
                table: "CourseAnnouncements",
                column: "LessonId",
                principalTable: "Lesson",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CourseAnnouncements_InstructorProfile_InstructorId",
                table: "CourseAnnouncements");

            migrationBuilder.DropForeignKey(
                name: "FK_CourseAnnouncements_Lesson_LessonId",
                table: "CourseAnnouncements");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CourseAnnouncements",
                table: "CourseAnnouncements");

            migrationBuilder.RenameTable(
                name: "CourseAnnouncements",
                newName: "CourseAnnouncement");

            migrationBuilder.RenameColumn(
                name: "LessonId",
                table: "CourseAnnouncement",
                newName: "CourseId");

            migrationBuilder.RenameIndex(
                name: "IX_CourseAnnouncements_LessonId",
                table: "CourseAnnouncement",
                newName: "IX_CourseAnnouncement_CourseId");

            migrationBuilder.RenameIndex(
                name: "IX_CourseAnnouncements_InstructorId",
                table: "CourseAnnouncement",
                newName: "IX_CourseAnnouncement_InstructorId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CourseAnnouncement",
                table: "CourseAnnouncement",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CourseAnnouncement_Courses_CourseId",
                table: "CourseAnnouncement",
                column: "CourseId",
                principalTable: "Courses",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CourseAnnouncement_InstructorProfile_InstructorId",
                table: "CourseAnnouncement",
                column: "InstructorId",
                principalTable: "InstructorProfile",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
