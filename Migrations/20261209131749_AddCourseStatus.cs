using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduHub.Migrations
{
    /// <inheritdoc />
    public partial class AddCourseStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Courses_InstructorProfile_InstructorId",
                table: "Courses");

            migrationBuilder.DropForeignKey(
                name: "FK_InstructorProfile_AspNetUsers_UserId",
                table: "InstructorProfile");

            migrationBuilder.DropIndex(
                name: "IX_LessonProgress_EnrollmentId",
                table: "LessonProgress");

            migrationBuilder.DropPrimaryKey(
                name: "PK_InstructorProfile",
                table: "InstructorProfile");

            migrationBuilder.EnsureSchema(
                name: "dbo");

            migrationBuilder.RenameTable(
                name: "CourseEnrollments",
                newName: "CourseEnrollments",
                newSchema: "dbo");

            migrationBuilder.RenameTable(
                name: "InstructorProfile",
                newName: "InstructorProfiles");

            migrationBuilder.RenameIndex(
                name: "IX_InstructorProfile_UserId",
                table: "InstructorProfiles",
                newName: "IX_InstructorProfiles_UserId");

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "Courses",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_InstructorProfiles",
                table: "InstructorProfiles",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_LessonProgress_EnrollmentId_LessonId",
                table: "LessonProgress",
                columns: new[] { "EnrollmentId", "LessonId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Courses_InstructorProfiles_InstructorId",
                table: "Courses",
                column: "InstructorId",
                principalTable: "InstructorProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InstructorProfiles_AspNetUsers_UserId",
                table: "InstructorProfiles",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Courses_InstructorProfiles_InstructorId",
                table: "Courses");

            migrationBuilder.DropForeignKey(
                name: "FK_InstructorProfiles_AspNetUsers_UserId",
                table: "InstructorProfiles");

            migrationBuilder.DropIndex(
                name: "IX_LessonProgress_EnrollmentId_LessonId",
                table: "LessonProgress");

            migrationBuilder.DropPrimaryKey(
                name: "PK_InstructorProfiles",
                table: "InstructorProfiles");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Courses");

            migrationBuilder.RenameTable(
                name: "CourseEnrollments",
                schema: "dbo",
                newName: "CourseEnrollments");

            migrationBuilder.RenameTable(
                name: "InstructorProfiles",
                newName: "InstructorProfile");

            migrationBuilder.RenameIndex(
                name: "IX_InstructorProfiles_UserId",
                table: "InstructorProfile",
                newName: "IX_InstructorProfile_UserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_InstructorProfile",
                table: "InstructorProfile",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_LessonProgress_EnrollmentId",
                table: "LessonProgress",
                column: "EnrollmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Courses_InstructorProfile_InstructorId",
                table: "Courses",
                column: "InstructorId",
                principalTable: "InstructorProfile",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InstructorProfile_AspNetUsers_UserId",
                table: "InstructorProfile",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
