using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FinalProjJS.Data;
using FinalProjJS.Models;

namespace FinalProjJS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController(AppDbContext db) : ControllerBase
    {
        [HttpGet("{id?}")]
        public async Task<ActionResult<IEnumerable<Student>>> Get(int? id)
        {
            if (id is null or 0)
                return await db.Students.Take(5).ToListAsync();

            var item = await db.Students.FindAsync(id);
            return item is null ? NotFound() : new List<Student> { item };
        }

        [HttpPost]
        public async Task<ActionResult<Student>> Create(Student student)
        {
            db.Students.Add(student);
            await db.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = student.Id }, student);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Student student)
        {
            if (id != student.Id) return BadRequest();
            if (!await db.Students.AnyAsync(s => s.Id == id)) return NotFound();
            db.Entry(student).State = EntityState.Modified;
            await db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await db.Students.FindAsync(id);
            if (item is null) return NotFound();
            db.Students.Remove(item);
            await db.SaveChangesAsync();
            return NoContent();
        }
    }
}