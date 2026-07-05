using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CleanArchMvc.Infra.Data.Migrations;

/// <inheritdoc />
public partial class _20260704190428_SeedProducts : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "Products",
            columns: new[] { "Id", "CategoryId", "Description", "Image", "Name", "Price", "Stock" },
            values: new object[,]
            {
                { 1, 1, "Caderno espiral 200 folhas", "caderno.jpg", "Caderno", 15.90m, 50 },
                { 2, 1, "Lápis preto HB n°2", "lapis.jpg", "Lápis", 2.50m, 200 },
                { 3, 1, "Borracha branca", "borracha.jpg", "Borracha", 3.00m, 150 },
                {
                    4,
                    2,
                    "Fone sem fio com cancelamento de ruído",
                    "fone.jpg",
                    "Fone Bluetooth",
                    89.90m,
                    30,
                },
                { 5, 2, "Mouse USB com fio 1600DPI", "mouse.jpg", "Mouse óptico", 35.50m, 40 },
                { 6, 2, "Teclado RGB switch blue", "teclado.jpg", "Teclado Mecânico", 199.90m, 20 },
                { 7, 1, "Caneta esferográfica azul", "caneta.jpg", "Caneta Azul", 1.50m, 300 },
                { 8, 2, "Monitor LED Full HD 60Hz", "monitor.jpg", "Monitor 24\"", 699.99m, 15 },
            }
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(table: "Products", keyColumn: "Id", keyValue: 1);

        migrationBuilder.DeleteData(table: "Products", keyColumn: "Id", keyValue: 2);

        migrationBuilder.DeleteData(table: "Products", keyColumn: "Id", keyValue: 3);

        migrationBuilder.DeleteData(table: "Products", keyColumn: "Id", keyValue: 4);

        migrationBuilder.DeleteData(table: "Products", keyColumn: "Id", keyValue: 5);

        migrationBuilder.DeleteData(table: "Products", keyColumn: "Id", keyValue: 6);

        migrationBuilder.DeleteData(table: "Products", keyColumn: "Id", keyValue: 7);

        migrationBuilder.DeleteData(table: "Products", keyColumn: "Id", keyValue: 8);
    }
}
