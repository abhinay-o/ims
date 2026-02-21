using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ManualAuthProject.Migrations
{
    /// <inheritdoc />
    public partial class UpdateAllotmentSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsReturned",
                table: "AssetAllotments",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsReturned",
                table: "AssetAllotments");
        }
    }
}
