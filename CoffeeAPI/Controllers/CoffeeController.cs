using CoffeeAPI.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoffeeAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoffeeController(CoffeeDbContext context) : ControllerBase
    {
        private readonly CoffeeDbContext _context = context;

        [HttpGet]
        public async Task<ActionResult<List<Coffee>>> GetCoffees() 
        {
            return Ok(await _context.Coffees.ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Coffee>> GetCoffeeById(int id)
        {
            var co = await _context.Coffees.FindAsync(id);
            if (co is null)
            {
                return NotFound();
            }

            return Ok(co);
        }

        [HttpPost]
        public async Task<ActionResult<Coffee>> AddCoffee(Coffee newCoffee) 
        {
            if (newCoffee is null)
                return BadRequest();

            _context.Coffees.Add(newCoffee);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCoffeeById), new { id = newCoffee.id }, newCoffee);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCoffee(int id, Coffee updatesCoffee) 
        {
            var co = await _context.Coffees.FindAsync(id);
            if (co is null)
                return NotFound();

            co.Brand = updatesCoffee.Brand;
            co.Made = updatesCoffee.Made;
            co.Caffeine = updatesCoffee.Caffeine;
            co.Amount = updatesCoffee.Amount;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCoffee(int id) 
        {
            var co = await _context.Coffees.FindAsync(id);
            if (co is null) 
            {
                return NotFound();
            }

            _context.Coffees.Remove(co);
            await _context.SaveChangesAsync();

            return NoContent();

        }
    }
}
