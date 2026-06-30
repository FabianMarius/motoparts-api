using Microsoft.AspNetCore.Mvc;
using MotoPartsApi.Data;
using MotoPartsApi.Models;

namespace MotoPartsApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PartsController : ControllerBase
{
    private readonly AppDbContext _context;

    public PartsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/parts
    [HttpGet]
    public ActionResult<List<Part>> GetParts()
    {
        List<Part> parts = _context.Parts.ToList();
        return Ok(parts);
    }

    // GET: api/parts/1
    [HttpGet("{id}")]
    public ActionResult<Part> GetPart(int id)
    {
        Part? part = _context.Parts.Find(id);

        if (part == null)
        {
            return NotFound();
        }

        return Ok(part);
    }

    // POST: api/parts
    [HttpPost]
    public ActionResult<Part> CreatePart(Part newPart)
    {
        _context.Parts.Add(newPart);
        _context.SaveChanges();

        return CreatedAtAction(nameof(GetPart), new { id = newPart.Id }, newPart);
    }

    // PUT: api/parts/1
    [HttpPut("{id}")]
    public IActionResult UpdatePart(int id, Part updatedPart)
    {
        Part? part = _context.Parts.Find(id);

        if (part == null)
        {
            return NotFound();
        }

        part.Name = updatedPart.Name;
        part.PartNumber = updatedPart.PartNumber;
        part.Category = updatedPart.Category;
        part.Price = updatedPart.Price;
        part.Stock = updatedPart.Stock;
        part.CompatibleModel = updatedPart.CompatibleModel;
        part.Description = updatedPart.Description;

        _context.SaveChanges();

        return NoContent();
    }

    // DELETE: api/parts/1
    [HttpDelete("{id}")]
    public IActionResult DeletePart(int id)
    {
        Part? part = _context.Parts.Find(id);

        if (part == null)
        {
            return NotFound();
        }

        _context.Parts.Remove(part);
        _context.SaveChanges();

        return NoContent();
    }
}
