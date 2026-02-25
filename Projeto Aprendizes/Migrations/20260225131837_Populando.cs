using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Projeto_Aprendizes.Migrations
{
    /// <inheritdoc />
    public partial class Populando : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Efetivados",
                columns: new[] { "Id", "Nome", "Setor" },
                values: new object[] { 1, "Davi", "TI" });

            migrationBuilder.InsertData(
                table: "JovensAprendizes",
                columns: new[] { "Id", "Disponibilidade", "Nome", "Setor" },
                values: new object[] { 1, true, "Yuri", "TI" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Efetivados",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "JovensAprendizes",
                keyColumn: "Id",
                keyValue: 1);
        }
    }
}
