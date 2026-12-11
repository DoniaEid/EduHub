using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduHub.Migrations
{
    /// <inheritdoc />
    public partial class update : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CourseAnnouncements_InstructorProfiles_InstructorId",
                table: "CourseAnnouncements");

            migrationBuilder.DropForeignKey(
                name: "FK_Courses_InstructorProfiles_InstructorId",
                table: "Courses");

            migrationBuilder.DropForeignKey(
                name: "FK_InstructorProfiles_AspNetUsers_UserId",
                table: "InstructorProfiles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_InstructorProfiles",
                table: "InstructorProfiles");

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

            migrationBuilder.AddForeignKey(
                name: "FK_CourseAnnouncements_InstructorProfile_InstructorId",
                table: "CourseAnnouncements",
                column: "InstructorId",
                principalTable: "InstructorProfile",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CourseAnnouncements_InstructorProfile_InstructorId",
                table: "CourseAnnouncements");

            migrationBuilder.DropForeignKey(
                name: "FK_Courses_InstructorProfile_InstructorId",
                table: "Courses");

            migrationBuilder.DropForeignKey(
                name: "FK_InstructorProfile_AspNetUsers_UserId",
                table: "InstructorProfile");

            migrationBuilder.DropPrimaryKey(
                name: "PK_InstructorProfile",
                table: "InstructorProfile");

            migrationBuilder.RenameTable(
                name: "InstructorProfile",
                newName: "InstructorProfiles");

            migrationBuilder.RenameIndex(
                name: "IX_InstructorProfile_UserId",
                table: "InstructorProfiles",
                newName: "IX_InstructorProfiles_UserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_InstructorProfiles",
                table: "InstructorProfiles",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CourseAnnouncements_InstructorProfiles_InstructorId",
                table: "CourseAnnouncements",
                column: "InstructorId",
                principalTable: "InstructorProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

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
    }
}
