using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MotoPartsApi.Controllers;
using MotoPartsApi.Data;
using MotoPartsApi.Models;
using Xunit;

namespace MotoPartsApi.Tests;

public class PartsControllerTests
{
    // Helper method: creates an in-memory AppDbContext (in RAM, not on disk).
    // Each test gets a fresh, isolated database.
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
        // Arrange - seed the database with 2 parts
        var context = CreateInMemoryContext("test_GetParts");
        context.Parts.Add(new Part { Name = "Filtru ulei", PartNumber = "A1", Category = "Motor", Price = 45m, Stock = 10, CompatibleModel = "XT600E", Description = "test" });
        context.Parts.Add(new Part { Name = "Bujie", PartNumber = "B2", Category = "Aprindere", Price = 22m, Stock = 5, CompatibleModel = "XT600E", Description = "test" });
        context.SaveChanges();

        var controller = new PartsController(context);

        // Act - call the method
        ActionResult<List<Part>> result = controller.GetParts();

        // Assert - response is OK and contains 2 parts
        OkObjectResult okResult = Assert.IsType<OkObjectResult>(result.Result);
        List<Part> parts = Assert.IsType<List<Part>>(okResult.Value);
        Assert.Equal(2, parts.Count);
    }

    [Fact]
    public void CreatePart_AdaugaPiesaNoua()
    {
        // Arrange - empty database
        var context = CreateInMemoryContext("test_CreatePart");
        var controller = new PartsController(context);

        var piesaNoua = new Part { Name = "Amortizor", PartNumber = "C3", Category = "Suspensie", Price = 540m, Stock = 3, CompatibleModel = "XT600E", Description = "test" };

        // Act - create the part
        ActionResult<Part> result = controller.CreatePart(piesaNoua);

        // Assert - response is 201 Created and the part exists in the database
        Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(1, context.Parts.Count());
    }

    [Fact]
    public void DeletePart_IdInexistent_ReturneazaNotFound()
    {
        // Arrange - empty database (no part with id 99 exists)
        var context = CreateInMemoryContext("test_DeletePart");
        var controller = new PartsController(context);

        // Act - try to delete a part that does not exist
        IActionResult result = controller.DeletePart(99);

        // Assert - response is 404 Not Found
        Assert.IsType<NotFoundResult>(result);
    }
}
