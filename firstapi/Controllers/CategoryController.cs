using firstapi.Data;
using firstapi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace firstapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController(AppDbContext context) : ControllerBase
    {
        //get: api/category
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Category>>> GetCategories()
        {
            return Ok(await context.Categories.ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Category>> GetCategory(int id)
        {
            var category = await context.Categories.FindAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            return Ok(category);
        }

        [HttpPost]
        public async Task<ActionResult<Category>> PostCategory(Category category)
        {
            //check exist category name
            if (await context.Categories.AnyAsync(c => c.Name == category.Name))
            {
                return BadRequest();
            }

            category.CreatedDate = DateTime.Now;
            context.Categories.Add(category);
            await context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetCategory), new { id = category.Id }, category);
        }

        //put: api/category
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCategory([FromRoute]int id,[FromBody] Category category)
        {
            if (id != category.Id)
            {
                return BadRequest();
            }

            var existingCategory = await context.Categories.FindAsync(id);
            if (existingCategory == null)
            {
                return NotFound();
            }

            if (await context.Categories.AnyAsync(c => c.Name == category.Name && c.Id != id))
            {
                return BadRequest();
            }

            existingCategory.Name = category.Name;
            existingCategory.Description = category.Description;
            existingCategory.UpdatedDate = DateTime.Now;
            await context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await context.Categories.FindAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            context.Categories.Remove(category);
            await context.SaveChangesAsync();
            return NoContent();
        }
        //patch:api/category
        [HttpPatch("{id}")]
        public async Task<IActionResult> PatchCategory(int id, string description)
        {
            var category = await context.Categories.FindAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            category.Description = description;
            category.UpdatedDate = DateTime.Now;
            await context.SaveChangesAsync();
            return NoContent();
        }
    }
}