using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FinanceAPI.Data;
using FinanceAPI.Models;

namespace FinanceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CategoriesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/categories?userId=1
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetCategories([FromQuery] int userId)
        {
            var categories = await _context.Categories
                .Where(c => c.UserId == userId)
                .OrderBy(c => c.Type)
                .ThenBy(c => c.Name)
                .Select(c => new
                {
                    c.Id,
                    c.Name,
                    Type = c.Type.ToString(),
                    c.IsDefault
                })
                .ToListAsync();

            return Ok(categories);
        }

        // POST: api/categories
        [HttpPost]
        public async Task<ActionResult<object>> CreateCategory(
            [FromBody] CreateCategoryDto dto,
            [FromQuery] int userId)
        {
            // Check if category with same name already exists for user
            var exists = await _context.Categories
                .AnyAsync(c => c.UserId == userId && c.Name.ToLower() == dto.Name.ToLower());

            if (exists)
            {
                return BadRequest(new { message = "Category with this name already exists" });
            }

            var category = new Category
            {
                Name = dto.Name,
                Type = dto.Type,
                IsDefault = false,
                UserId = userId
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            var response = new
            {
                category.Id,
                category.Name,
                Type = category.Type.ToString(),
                category.IsDefault
            };

            return CreatedAtAction(nameof(GetCategories), new { userId }, response);
        }

        // DELETE: api/categories/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id, [FromQuery] int userId)
        {
            var category = await _context.Categories
                .Include(c => c.Transactions)
                .Include(c => c.Budgets)
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

            if (category == null)
            {
                return NotFound(new { message = "Category not found" });
            }

            // Don't allow deleting default categories
            if (category.IsDefault)
            {
                return BadRequest(new { message = "Cannot delete default categories" });
            }

            // Check if category has transactions
            if (category.Transactions.Any())
            {
                return BadRequest(new { message = "Cannot delete category with existing transactions" });
            }

            // Delete associated budgets first
            if (category.Budgets.Any())
            {
                _context.Budgets.RemoveRange(category.Budgets);
            }

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Category deleted successfully" });
        }
    }

    // DTO for creating category
    public class CreateCategoryDto
    {
        public string Name { get; set; } = string.Empty;
        public CategoryType Type { get; set; }
    }
}