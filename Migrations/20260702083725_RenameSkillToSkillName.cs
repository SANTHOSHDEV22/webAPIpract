using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace webAPIpract.Migrations
{
    /// <inheritdoc />
    public partial class RenameSkillToSkillName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Skill",
                table: "Employees",
                newName: "SkillName");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SkillName",
                table: "Employees",
                newName: "Skill");
        }
    }
}
