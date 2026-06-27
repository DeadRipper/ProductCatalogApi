using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProductCatalogApi.Migrations;

public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Products",
            columns: table => new
            {
                Id = table.Column<int>(nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(maxLength: 200, nullable: false),
                Description = table.Column<string>(maxLength: 1000, nullable: true),
                Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Stock = table.Column<int>(nullable: false),
                CreatedAt = table.Column<DateTime>(nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Products", x => x.Id);
            });

        migrationBuilder.InsertData(
            table: "Products",
            columns: new[] { "Id", "Name", "Description", "Price", "Stock", "CreatedAt" },
            values: new object[,]
            {
                { 1, "Laptop", "High-performance laptop", 3999.99m, 10, new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                { 2, "Mouse", "Wireless ergonomic mouse", 149.99m, 50, new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                { 3, "Keyboard", "Mechanical keyboard", 299.99m, 30, new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
            });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Products");
    }
}
