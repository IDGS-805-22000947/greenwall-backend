using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GreenWall.Api.Migrations
{
    /// <inheritdoc />
    public partial class AgregaEstadoActivoAMaterial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsActivo",
                table: "Materiales",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsActivo",
                table: "Materiales");
        }
    }
}
