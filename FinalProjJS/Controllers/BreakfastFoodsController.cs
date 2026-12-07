using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FinalProjJS.Data;
using FinalProjJS.Models;

namespace FinalProjJS.Controllers
{

 [ApiController]
[Route("api/[controller]")]
public class BreakfastFoodsController(AppDbContext db) : ControllerBase
{
    [HttpGet("{id?}")]
    public async Task<ActionResult<IEnumerable<Breakfast>>> Get(int? id)
    {
        if (id is null or 0)
            return await db.BreakfastFoods.Take(5).ToListAsync();

        var item = await db.BreakfastFoods.FindAsync(id);
        return item is null ? NotFound() : new List<Breakfast> { item };
    }

    [HttpPost]
    public async Task<ActionResult<Breakfast>> Create(Breakfast breakfast)
    {
        db.BreakfastFoods.Add(breakfast);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = breakfast.Id }, breakfast);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Breakfast breakfast)
    {
        if (id != breakfast.Id) return BadRequest();
        if (!await db.BreakfastFoods.AnyAsync(b => b.Id == id)) return NotFound();
        db.Entry(breakfast).State = EntityState.Modified;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await db.BreakfastFoods.FindAsync(id);
        if (item is null) return NotFound();
        db.BreakfastFoods.Remove(item);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
}

