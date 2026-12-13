using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymAI.Migrations
{
    /// <inheritdoc />
    public partial class AddTrainerToUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AttendanceScore",
                table: "Assessments");

            migrationBuilder.DropColumn(
                name: "DisciplineScore",
                table: "Assessments");

            migrationBuilder.DropColumn(
                name: "InBodyScore",
                table: "Assessments");

            migrationBuilder.DropColumn(
                name: "TechniqueScore",
                table: "Assessments");

            migrationBuilder.RenameColumn(
                name: "StartWeight",
                table: "Assessments",
                newName: "Weight");

            migrationBuilder.RenameColumn(
                name: "StartBMI",
                table: "Assessments",
                newName: "Score");

            migrationBuilder.RenameColumn(
                name: "MuscleGain",
                table: "Assessments",
                newName: "MuscleMass");

            migrationBuilder.RenameColumn(
                name: "FatLoss",
                table: "Assessments",
                newName: "Height");

            migrationBuilder.RenameColumn(
                name: "CurrentWeight",
                table: "Assessments",
                newName: "BodyFat");

            migrationBuilder.RenameColumn(
                name: "CurrentBMI",
                table: "Assessments",
                newName: "BMI");

            migrationBuilder.RenameColumn(
                name: "CoachComment",
                table: "Assessments",
                newName: "Note");

            migrationBuilder.AddColumn<int>(
                name: "TrainerId",
                table: "Users",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_TrainerId",
                table: "Users",
                column: "TrainerId");

            migrationBuilder.CreateIndex(
                name: "IX_CheckIns_MemberId",
                table: "CheckIns",
                column: "MemberId");

            migrationBuilder.AddForeignKey(
                name: "FK_CheckIns_Members_MemberId",
                table: "CheckIns",
                column: "MemberId",
                principalTable: "Members",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Trainers_TrainerId",
                table: "Users",
                column: "TrainerId",
                principalTable: "Trainers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CheckIns_Members_MemberId",
                table: "CheckIns");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_Trainers_TrainerId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_TrainerId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_CheckIns_MemberId",
                table: "CheckIns");

            migrationBuilder.DropColumn(
                name: "TrainerId",
                table: "Users");

            migrationBuilder.RenameColumn(
                name: "Weight",
                table: "Assessments",
                newName: "StartWeight");

            migrationBuilder.RenameColumn(
                name: "Score",
                table: "Assessments",
                newName: "StartBMI");

            migrationBuilder.RenameColumn(
                name: "Note",
                table: "Assessments",
                newName: "CoachComment");

            migrationBuilder.RenameColumn(
                name: "MuscleMass",
                table: "Assessments",
                newName: "MuscleGain");

            migrationBuilder.RenameColumn(
                name: "Height",
                table: "Assessments",
                newName: "FatLoss");

            migrationBuilder.RenameColumn(
                name: "BodyFat",
                table: "Assessments",
                newName: "CurrentWeight");

            migrationBuilder.RenameColumn(
                name: "BMI",
                table: "Assessments",
                newName: "CurrentBMI");

            migrationBuilder.AddColumn<int>(
                name: "AttendanceScore",
                table: "Assessments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DisciplineScore",
                table: "Assessments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "InBodyScore",
                table: "Assessments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TechniqueScore",
                table: "Assessments",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
