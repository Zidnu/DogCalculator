using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace API.Data.Migrations
{
    /// <inheritdoc />
    public partial class UseBirthDateInDog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AgeMonths",
                table: "Dogs");

            migrationBuilder.RenameColumn(
                name: "AgeCategory",
                table: "Dogs",
                newName: "BirthDate");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "BirthDate",
                table: "Dogs",
                newName: "AgeCategory");

            migrationBuilder.AddColumn<int>(
                name: "AgeMonths",
                table: "Dogs",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }
    }
}
