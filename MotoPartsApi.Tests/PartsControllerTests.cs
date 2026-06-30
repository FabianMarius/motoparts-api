using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MotoPartsApi.Controllers;
using MotoPartsApi.Data;
using MotoPartsApi.Models;
using Xunit;

namespace MotoPartsApi.Tests;

public class PartsControllerTests
{
    // Metoda ajutatoare: creeaza un AppDbContext "in memory" (in RAM, nu pe disc).
    // Fiecare test primeste o baza de date proaspata si izolata.
    private AppDbContext CreateInMemoryContext(string databaseName)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: databaseName)
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public void GetParts_ReturneazaToatePiesele()
    {
        // Arrange - pregatim baza de date cu 2 piese
        var context = CreateInMemoryContext("test_GetParts");
        context.Parts.Add(new Part { Name = "Filtru ulei", PartNumber = "A1", Category = "Motor", Price = 45m, Stock = 10, CompatibleModel = "XT600E", Description = "test" });
        context.Parts.Add(new Part { Name = "Bujie", PartNumber = "B2", Category = "Aprindere", Price = 22m, Stock = 5, CompatibleModel = "XT600E", Description = "test" });
        context.SaveChanges();

        var controller = new PartsController(context);

        // Act - apelam metoda
        ActionResult<List<Part>> result = controller.GetParts();

        // Assert - verificam ca raspunsul e OK si contine 2 piese
        OkObjectResult okResult = Assert.IsType<OkObjectResult>(result.Result);
        List<Part> parts = Assert.IsType<List<Part>>(okResult.Value);
        Assert.Equal(2, parts.Count);
    }

    [Fact]
    public void CreatePart_AdaugaPiesaNoua()
    {
        // Arrange - baza goala
        var context = CreateInMemoryContext("test_CreatePart");
        var controller = new PartsController(context);

        var piesaNoua = new Part { Name = "Amortizor", PartNumber = "C3", Category = "Suspensie", Price = 540m, Stock = 3, CompatibleModel = "XT600E", Description = "test" };

        // Act - cream piesa
        ActionResult<Part> result = controller.CreatePart(piesaNoua);

        // Assert - raspuns 201 Created si piesa exista in baza
        Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(1, context.Parts.Count());
    }

    [Fact]
    public void DeletePart_IdInexistent_ReturneazaNotFound()
    {
        // Arrange - baza goala (nu exista piesa cu id 99)
        var context = CreateInMemoryContext("test_DeletePart");
        var controller = new PartsController(context);

        // Act - incercam sa stergem o piesa care nu exista
        IActionResult result = controller.DeletePart(99);

        // Assert - raspuns 404 Not Found
        Assert.IsType<NotFoundResult>(result);
    }
}
