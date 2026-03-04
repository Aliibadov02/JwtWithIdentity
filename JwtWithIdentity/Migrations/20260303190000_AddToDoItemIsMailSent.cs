using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JwtWithIdentity.Migrations
{
    /// <inheritdoc />
    public partial class AddToDoItemIsMailSent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsMailSent",
                table: "ToDoItems",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsMailSent",
                table: "ToDoItems");
        }
    }
}
