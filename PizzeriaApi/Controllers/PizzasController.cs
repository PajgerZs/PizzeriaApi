using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PizzeriaApi.Models;
using PizzeriaApi.Models.DTOs;

namespace PizzeriaApi.Controllers
{
    [Route("pizzas")]
    [ApiController]
    public class PizzasController : ControllerBase
    {
        private readonly PizzeriaContext _context;

        public PizzasController(PizzeriaContext context)
        {
            _context = context;
        }

        [HttpPost("newPizza")]
        public async Task<IActionResult> NewPizza([FromBody] NewPizzaDto dto)
        {
            try
            {
                var categoryExists = await _context.Categories.AnyAsync(c => c.Id == dto.CategoryId);
                if (!categoryExists)
                {
                    return NotFound(new { message = "A megadott kategória nem található.", result = "" });
                }

                var pizza = new Pizza
                {
                    Id = Guid.NewGuid(),
                    Name = dto.Name,
                    Price = dto.Price,
                    SizeCm = dto.SizeCm,
                    PrepMinutes = dto.PrepMinutes,
                    RegTime = DateTime.Now,
                    CategoryId = dto.CategoryId
                };

                await _context.Pizzas.AddAsync(pizza);
                await _context.SaveChangesAsync();

                return StatusCode(201, new { message = "Sikeres rögzítés.", result = pizza });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Hiba történt: {ex.Message}", result = "" });
            }
        }

        [HttpGet("allPizza")]
        public async Task<IActionResult> AllPizza()
        {
            try
            {
                var pizzas = await _context.Pizzas.ToListAsync();
                if (pizzas.Count == 0)
                {
                    return NotFound(new { message = "Nincs megjeleníthető pizza.", result = "" });
                }

                return Ok(new { message = "Sikeres lekérdezés.", result = pizzas });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Hiba történt: {ex.Message}", result = "" });
            }
        }

        [HttpGet("byId")]
        public async Task<IActionResult> ById([FromQuery] Guid id)
        {
            try
            {
                var pizza = await _context.Pizzas.FirstOrDefaultAsync(p => p.Id == id);
                if (pizza == null)
                {
                    return NotFound(new { message = "A keresett pizza nem található.", result = "" });
                }

                return Ok(new { message = "Sikeres lekérdezés.", result = pizza });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Hiba történt: {ex.Message}", result = "" });
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> Update([FromQuery] Guid id, [FromBody] UpdatePizzaDto dto)
        {
            try
            {
                var pizza = await _context.Pizzas.FirstOrDefaultAsync(p => p.Id == id);
                if (pizza == null)
                {
                    return NotFound(new { message = "A módosítandó pizza nem található.", result = "" });
                }

                var categoryExists = await _context.Categories.AnyAsync(c => c.Id == dto.CategoryId);
                if (!categoryExists)
                {
                    return NotFound(new { message = "A megadott kategória nem található.", result = "" });
                }

                pizza.Name = dto.Name;
                pizza.Price = dto.Price;
                pizza.SizeCm = dto.SizeCm;
                pizza.PrepMinutes = dto.PrepMinutes;
                pizza.CategoryId = dto.CategoryId;

                await _context.SaveChangesAsync();

                return Ok(new { message = "Sikeres módosítás.", result = pizza });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Hiba történt: {ex.Message}", result = "" });
            }
        }

        [HttpDelete("deletePizza")]
        public async Task<IActionResult> DeletePizza([FromQuery] Guid id)
        {
            try
            {
                var pizza = await _context.Pizzas.FirstOrDefaultAsync(p => p.Id == id);
                if (pizza == null)
                {
                    return NotFound(new { message = "A törlendő pizza nem található.", result = "" });
                }

                _context.Pizzas.Remove(pizza);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Sikeres törlés.", result = pizza });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Hiba történt: {ex.Message}", result = "" });
            }
        }
    }
}
