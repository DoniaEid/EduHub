using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduHub.Migrations
{
    /// <inheritdoc />
    public partial class deletecolumnincertificate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CertifierCredentialId",
                table: "Certificate");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CertifierCredentialId",
                table: "Certificate",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
