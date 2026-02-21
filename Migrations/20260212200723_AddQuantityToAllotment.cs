using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ManualAuthProject.Migrations
{
    /// <inheritdoc />
    public partial class AddQuantityToAllotment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "QuantityToAllot",
                table: "AssetAllotments",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "QuantityToAllot",
                table: "AssetAllotments");
        }
    }
}
