using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WinFormsAppTrainingViewer.Migrations
{
    /// <inheritdoc />
    public partial class FixWorkoutModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ActivityType",
                table: "Workouts");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ActivityType",
                table: "Workouts",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }
    }
}
