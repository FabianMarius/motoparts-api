using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MotoPartsApi.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Parts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    PartNumber = table.Column<string>(type: "TEXT", nullable: false),
                    Category = table.Column<string>(type: "TEXT", nullable: false),
                    Price = table.Column<decimal>(type: "TEXT", nullable: false),
                    Stock = table.Column<int>(type: "INTEGER", nullable: false),
                    CompatibleModel = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Parts", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Parts",
                columns: new[] { "Id", "Category", "CompatibleModel", "Description", "Name", "PartNumber", "Price", "Stock" },
                values: new object[,]
                {
                    { 1, "Motor", "XT600E", "Filtru de ulei pentru schimbul periodic al uleiului de motor.", "Filtru ulei", "5GH-13440-60", 45.99m, 25 },
                    { 2, "Transmisie", "XT600E", "Set complet lant DID 520 cu pinion fata si coroana spate.", "Kit lant si pinioane", "DID-520-XT600", 320.00m, 8 },
                    { 3, "Frane", "XT600E", "Set placute frana fata, material sinterizat pentru uz mixt.", "Placute frana fata", "BP-XT600-F", 89.50m, 15 },
                    { 4, "Aprindere", "XT600E", "Bujie standard NGK pentru motorul monocilindric XT600E.", "Bujie NGK", "NGK-DPR8EA-9", 22.00m, 50 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Parts");
        }
    }
}
