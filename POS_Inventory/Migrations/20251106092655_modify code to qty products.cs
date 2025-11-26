using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace POS_Inventory.Migrations
{
    /// <inheritdoc />
    public partial class modifycodetoqtyproducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Code",
                table: "Products",
                newName: "Qty");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Qty",
                table: "Products",
                newName: "Code");
        }
    }
}
