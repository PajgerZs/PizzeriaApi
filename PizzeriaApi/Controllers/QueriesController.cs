using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PizzeriaApi.Models;

namespace PizzeriaApi.Controllers
{
    [Route("queries")]
    [ApiController]
    public class QueriesController : ControllerBase
    {
        private readonly PizzeriaContext _context;

        public QueriesController(PizzeriaContext context)
        {
            _context = context;
        }

        [HttpGet("allCategoriesWithPizzas")]
        public async Task<IActionResult> AllCategoriesWithPizzas()
        {
            try
            {
                var categories = await _context.Categories
                    .Include(c => c.Pizzas)
                    .Select(c => new
                    {
                        c.Id,
                        c.Name,
                        c.Description,
                        c.RegTime,
                        Pizzas = c.Pizzas
                    })
                    .ToListAsync();

                return Ok(new { message = "Sikeres lekérdezés.", result = categories });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Hiba történt: {ex.Message}", result = "" });
            }
        }

        [HttpGet("allPizzasWithCategory")]
        public async Task<IActionResult> AllPizzasWithCategory()
        {
            try
            {
                var pizzasWithCategory = await _context.Pizzas
                    .Join(
                        _context.Categories,
                        pizza => pizza.CategoryId,
                        category => category.Id,
                        (pizza, category) => new
                        {
                            pizza.Id,
                            pizza.Name,
                            pizza.Price,
                            pizza.SizeCm,
                            pizza.PrepMinutes,
                            pizza.RegTime,
                            CategoryName = category.Name
                        }
                    )
                    .ToListAsync();

                return Ok(new { message = "Sikeres lekérdezés.", result = pizzasWithCategory });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Hiba történt: {ex.Message}", result = "" });
            }
        }

        [HttpGet("pizzasOfCategory")]
        public async Task<IActionResult> PizzasOfCategory([FromQuery] Guid categoryId)
        {
            try
            {
                var category = await _context.Categories
                    .Include(c => c.Pizzas)
                    .Where(c => c.Id == categoryId)
                    .Select(c => new
                    {
                        c.Id,
                        c.Name,
                        c.Description,
                        c.RegTime,
                        Pizzas = c.Pizzas
                    })
                    .FirstOrDefaultAsync();

                if (category == null)
                {
                    return NotFound(new { message = "A keresett kategória nem található.", result = "" });
                }

                return Ok(new { message = "Sikeres lekérdezés.", result = category });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Hiba történt: {ex.Message}", result = "" });
            }
        }

        [HttpGet("pizzaCountByCategory")]
        public async Task<IActionResult> PizzaCountByCategory()
        {
            try
            {
                var counts = await _context.Categories
                    .Select(c => new
                    {
                        CategoryName = c.Name,
                        PizzaCount = c.Pizzas.Count()
                    })
                    .OrderByDescending(x => x.PizzaCount)
                    .ToListAsync();

                return Ok(new { message = "Sikeres lekérdezés.", result = counts });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Hiba történt: {ex.Message}", result = "" });
            }
        }
    }
}
