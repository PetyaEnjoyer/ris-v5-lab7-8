using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AutoSalon.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddWarrantyMileageLimit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MileageLimitKm",
                table: "Warranties",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MileageLimitKm",
                table: "Warranties");
        }
    }
}
