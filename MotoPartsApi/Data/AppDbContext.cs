using Microsoft.EntityFrameworkCore;
using MotoPartsApi.Models;

namespace MotoPartsApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Part> Parts { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Part>().HasData(
            new Part
            {
                Id = 1,
                Name = "Filtru ulei",
                PartNumber = "5GH-13440-60",
                Category = "Motor",
                Price = 45.99m,
                Stock = 25,
                CompatibleModel = "XT600E",
                Description = "Filtru de ulei pentru schimbul periodic al uleiului de motor."
            },
            new Part
            {
                Id = 2,
                Name = "Kit lant si pinioane",
                PartNumber = "DID-520-XT600",
                Category = "Transmisie",
                Price = 320.00m,
                Stock = 8,
                CompatibleModel = "XT600E",
                Description = "Set complet lant DID 520 cu pinion fata si coroana spate."
            },
            new Part
            {
                Id = 3,
                Name = "Placute frana fata",
                PartNumber = "BP-XT600-F",
                Category = "Frane",
                Price = 89.50m,
                Stock = 15,
                CompatibleModel = "XT600E",
                Description = "Set placute frana fata, material sinterizat pentru uz mixt."
            },
            new Part
            {
                Id = 4,
                Name = "Bujie NGK",
                PartNumber = "NGK-DPR8EA-9",
                Category = "Aprindere",
                Price = 22.00m,
                Stock = 50,
                CompatibleModel = "XT600E",
                Description = "Bujie standard NGK pentru motorul monocilindric XT600E."
            }
        );
    }
}
