using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using test2.Api.Data;
using test2.Api.Entities;
using test2.Shared.Dtos;

namespace test2.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly DataContext _context;

        public CategoriesController(DataContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<CategoryDto>>> GetAll()
        {
            return await _context.Categories
                .OrderBy(c => c.Id)
                .Select(c => new CategoryDto { Id = c.Id, Name = c.Name })
                .ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<CategoryDto>> Create(CategoryDto dto)
        {
            var name = dto.Name.Trim();

            
            var names = await _context.Categories.Select(c => c.Name).ToListAsync();
            if (names.Any(n => string.Equals(n, name, StringComparison.OrdinalIgnoreCase)))
                return Conflict();

            var category = new Category { Name = name };
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return new CategoryDto { Id = category.Id, Name = category.Name };
        }
                [HttpDelete]
        public async Task<IActionResult> Delete([FromQuery] string name)
        {
            var category = await _context.Categories.FirstOrDefaultAsync(c => c.Name == name);
            if (category == null)
                return NotFound();

            var products = await _context.Products.Where(p => p.Category == name).ToListAsync();
            _context.Products.RemoveRange(products);
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync(); // удаляется всё сразу или ничего

            return NoContent();
        }
    }
}