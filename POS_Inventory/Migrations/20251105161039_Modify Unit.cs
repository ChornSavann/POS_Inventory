using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace POS_Inventory.Migrations
{
    /// <inheritdoc />
    public partial class ModifyUnit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Units",
                table: "Unit",
                newName: "Name");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Unit",
                newName: "Units");
        }
    }
}
