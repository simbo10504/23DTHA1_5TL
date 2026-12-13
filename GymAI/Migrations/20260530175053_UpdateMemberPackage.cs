using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymAI.Migrations
{
    /// <inheritdoc />
    public partial class UpdateMemberPackage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Duration",
                table: "Packages");

            migrationBuilder.DropColumn(
                name: "PackageName",
                table: "Members");

            migrationBuilder.AddColumn<int>(
                name: "DurationMonth",
                table: "Packages",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PackageId",
                table: "Members",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Members_PackageId",
                table: "Members",
                column: "PackageId");

            migrationBuilder.AddForeignKey(
                name: "FK_Members_Packages_PackageId",
                table: "Members",
                column: "PackageId",
                principalTable: "Packages",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Members_Packages_PackageId",
                table: "Members");

            migrationBuilder.DropIndex(
                name: "IX_Members_PackageId",
                table: "Members");

            migrationBuilder.DropColumn(
                name: "DurationMonth",
                table: "Packages");

            migrationBuilder.DropColumn(
                name: "PackageId",
                table: "Members");

            migrationBuilder.AddColumn<string>(
                name: "Duration",
                table: "Packages",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PackageName",
                table: "Members",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
