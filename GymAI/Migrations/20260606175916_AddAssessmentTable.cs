using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymAI.Migrations
{
    /// <inheritdoc />
    public partial class AddAssessmentTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Comment",
                table: "Assessments");

            migrationBuilder.RenameColumn(
                name: "Score",
                table: "Assessments",
                newName: "TechniqueScore");

            migrationBuilder.AddColumn<int>(
                name: "AttendanceScore",
                table: "Assessments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "CoachComment",
                table: "Assessments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "CurrentBMI",
                table: "Assessments",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "CurrentWeight",
                table: "Assessments",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<int>(
                name: "DisciplineScore",
                table: "Assessments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<double>(
                name: "FatLoss",
                table: "Assessments",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<int>(
                name: "InBodyScore",
                table: "Assessments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<double>(
                name: "MuscleGain",
                table: "Assessments",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<string>(
                name: "Result",
                table: "Assessments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "StartBMI",
                table: "Assessments",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "StartWeight",
                table: "Assessments",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.CreateTable(
                name: "BodyProgresses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MemberId = table.Column<int>(type: "int", nullable: false),
                    Weight = table.Column<double>(type: "float", nullable: false),
                    BMI = table.Column<double>(type: "float", nullable: false),
                    BodyFat = table.Column<double>(type: "float", nullable: false),
                    RecordDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BodyProgresses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BodyProgresses_Members_MemberId",
                        column: x => x.MemberId,
                        principalTable: "Members",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BodyProgresses_MemberId",
                table: "BodyProgresses",
                column: "MemberId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BodyProgresses");

            migrationBuilder.DropColumn(
                name: "AttendanceScore",
                table: "Assessments");

            migrationBuilder.DropColumn(
                name: "CoachComment",
                table: "Assessments");

            migrationBuilder.DropColumn(
                name: "CurrentBMI",
                table: "Assessments");

            migrationBuilder.DropColumn(
                name: "CurrentWeight",
                table: "Assessments");

            migrationBuilder.DropColumn(
                name: "DisciplineScore",
                table: "Assessments");

            migrationBuilder.DropColumn(
                name: "FatLoss",
                table: "Assessments");

            migrationBuilder.DropColumn(
                name: "InBodyScore",
                table: "Assessments");

            migrationBuilder.DropColumn(
                name: "MuscleGain",
                table: "Assessments");

            migrationBuilder.DropColumn(
                name: "Result",
                table: "Assessments");

            migrationBuilder.DropColumn(
                name: "StartBMI",
                table: "Assessments");

            migrationBuilder.DropColumn(
                name: "StartWeight",
                table: "Assessments");

            migrationBuilder.RenameColumn(
                name: "TechniqueScore",
                table: "Assessments",
                newName: "Score");

            migrationBuilder.AddColumn<string>(
                name: "Comment",
                table: "Assessments",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
