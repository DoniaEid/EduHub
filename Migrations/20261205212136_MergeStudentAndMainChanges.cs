using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduHub.Migrations
{
    /// <inheritdoc />
    public partial class MergeStudentAndMainChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CourseEnrollment_Courses_CourseId",
                table: "CourseEnrollment");

            migrationBuilder.DropForeignKey(
                name: "FK_CourseEnrollment_StudentProfile_StudentId",
                table: "CourseEnrollment");

            migrationBuilder.DropForeignKey(
                name: "FK_FavouriteCourse_Courses_CourseId",
                table: "FavouriteCourse");

            migrationBuilder.DropForeignKey(
                name: "FK_FavouriteCourse_StudentProfile_StudentId",
                table: "FavouriteCourse");

            migrationBuilder.DropForeignKey(
                name: "FK_LessonProgress_CourseEnrollment_EnrollmentId",
                table: "LessonProgress");

            migrationBuilder.DropPrimaryKey(
                name: "PK_FavouriteCourse",
                table: "FavouriteCourse");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CourseEnrollment",
                table: "CourseEnrollment");

            migrationBuilder.RenameTable(
                name: "FavouriteCourse",
                newName: "FavouriteCourses");

            migrationBuilder.RenameTable(
                name: "CourseEnrollment",
                newName: "CourseEnrollments");

            migrationBuilder.RenameIndex(
                name: "IX_FavouriteCourse_StudentId",
                table: "FavouriteCourses",
                newName: "IX_FavouriteCourses_StudentId");

            migrationBuilder.RenameIndex(
                name: "IX_FavouriteCourse_CourseId",
                table: "FavouriteCourses",
                newName: "IX_FavouriteCourses_CourseId");

            migrationBuilder.RenameIndex(
                name: "IX_CourseEnrollment_StudentId",
                table: "CourseEnrollments",
                newName: "IX_CourseEnrollments_StudentId");

            migrationBuilder.RenameIndex(
                name: "IX_CourseEnrollment_CourseId",
                table: "CourseEnrollments",
                newName: "IX_CourseEnrollments_CourseId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_FavouriteCourses",
                table: "FavouriteCourses",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CourseEnrollments",
                table: "CourseEnrollments",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CourseEnrollments_Courses_CourseId",
                table: "CourseEnrollments",
                column: "CourseId",
                principalTable: "Courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CourseEnrollments_StudentProfile_StudentId",
                table: "CourseEnrollments",
                column: "StudentId",
                principalTable: "StudentProfile",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FavouriteCourses_Courses_CourseId",
                table: "FavouriteCourses",
                column: "CourseId",
                principalTable: "Courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_FavouriteCourses_StudentProfile_StudentId",
                table: "FavouriteCourses",
                column: "StudentId",
                principalTable: "StudentProfile",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_LessonProgress_CourseEnrollments_EnrollmentId",
                table: "LessonProgress",
                column: "EnrollmentId",
                principalTable: "CourseEnrollments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CourseEnrollments_Courses_CourseId",
                table: "CourseEnrollments");

            migrationBuilder.DropForeignKey(
                name: "FK_CourseEnrollments_StudentProfile_StudentId",
                table: "CourseEnrollments");

            migrationBuilder.DropForeignKey(
                name: "FK_FavouriteCourses_Courses_CourseId",
                table: "FavouriteCourses");

            migrationBuilder.DropForeignKey(
                name: "FK_FavouriteCourses_StudentProfile_StudentId",
                table: "FavouriteCourses");

            migrationBuilder.DropForeignKey(
                name: "FK_LessonProgress_CourseEnrollments_EnrollmentId",
                table: "LessonProgress");

            migrationBuilder.DropPrimaryKey(
                name: "PK_FavouriteCourses",
                table: "FavouriteCourses");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CourseEnrollments",
                table: "CourseEnrollments");

            migrationBuilder.RenameTable(
                name: "FavouriteCourses",
                newName: "FavouriteCourse");

            migrationBuilder.RenameTable(
                name: "CourseEnrollments",
                newName: "CourseEnrollment");

            migrationBuilder.RenameIndex(
                name: "IX_FavouriteCourses_StudentId",
                table: "FavouriteCourse",
                newName: "IX_FavouriteCourse_StudentId");

            migrationBuilder.RenameIndex(
                name: "IX_FavouriteCourses_CourseId",
                table: "FavouriteCourse",
                newName: "IX_FavouriteCourse_CourseId");

            migrationBuilder.RenameIndex(
                name: "IX_CourseEnrollments_StudentId",
                table: "CourseEnrollment",
                newName: "IX_CourseEnrollment_StudentId");

            migrationBuilder.RenameIndex(
                name: "IX_CourseEnrollments_CourseId",
                table: "CourseEnrollment",
                newName: "IX_CourseEnrollment_CourseId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_FavouriteCourse",
                table: "FavouriteCourse",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CourseEnrollment",
                table: "CourseEnrollment",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CourseEnrollment_Courses_CourseId",
                table: "CourseEnrollment",
                column: "CourseId",
                principalTable: "Courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CourseEnrollment_StudentProfile_StudentId",
                table: "CourseEnrollment",
                column: "StudentId",
                principalTable: "StudentProfile",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FavouriteCourse_Courses_CourseId",
                table: "FavouriteCourse",
                column: "CourseId",
                principalTable: "Courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_FavouriteCourse_StudentProfile_StudentId",
                table: "FavouriteCourse",
                column: "StudentId",
                principalTable: "StudentProfile",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_LessonProgress_CourseEnrollment_EnrollmentId",
                table: "LessonProgress",
                column: "EnrollmentId",
                principalTable: "CourseEnrollment",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
