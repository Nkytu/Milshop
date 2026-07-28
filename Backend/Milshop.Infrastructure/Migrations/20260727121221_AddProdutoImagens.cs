using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Milshop.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddProdutoImagens : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Imagens",
                table: "Produtos",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Imagens",
                table: "Produtos");
        }
    }
}
