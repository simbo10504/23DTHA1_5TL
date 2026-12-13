using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymAI.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTrainerPackage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PTPackage",
                table: "Trainers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PTPackage",
                table: "Trainers");
        }
    }
}
