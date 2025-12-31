using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FinanceAPI.Data;
using FinanceAPI.DTOs;
using FinanceAPI.Models;

namespace FinanceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BudgetsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BudgetsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/budgets?userId=1&month=12&year=2024
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BudgetResponseDto>>> GetBudgets(
            [FromQuery] int userId,
            [FromQuery] int? month = null,
            [FromQuery] int? year = null)
        {
            var query = _context.Budgets
                .Include(b => b.Category)
                .Where(b => b.UserId == userId);

            // Default to current month/year if not provided
            var targetMonth = month ?? DateTime.Now.Month;
            var targetYear = year ?? DateTime.Now.Year;

            query = query.Where(b => b.Month == targetMonth && b.Year == targetYear);

            var budgets = await query.ToListAsync();

            // Calculate spent amount for each budget
            var budgetResponses = new List<BudgetResponseDto>();

            foreach (var budget in budgets)
            {
                // Get total spent in this category for this month/year
                var spent = await _context.Transactions
                    .Where(t => t.UserId == userId 
                        && t.CategoryId == budget.CategoryId
                        && t.Date.Month == budget.Month
                        && t.Date.Year == budget.Year
                        && t.Category.Type == CategoryType.Expense)
                    .SumAsync(t => (decimal?)t.Amount) ?? 0;

                budgetResponses.Add(new BudgetResponseDto
                {
                    Id = budget.Id,
                    CategoryId = budget.CategoryId,
                    CategoryName = budget.Category.Name,
                    MonthlyLimit = budget.MonthlyLimit,
                    Spent = spent,
                    Remaining = budget.MonthlyLimit - spent,
                    Month = budget.Month,
                    Year = budget.Year,
                    CreatedAt = budget.CreatedAt
                });
            }

            return Ok(budgetResponses);
        }

        // GET: api/budgets/5
        [HttpGet("{id}")]
        public async Task<ActionResult<BudgetResponseDto>> GetBudget(int id, [FromQuery] int userId)
        {
            var budget = await _context.Budgets
                .Include(b => b.Category)
                .FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);

            if (budget == null)
            {
                return NotFound(new { message = "Budget not found" });
            }

            // Calculate spent amount
            var spent = await _context.Transactions
                .Where(t => t.UserId == userId 
                    && t.CategoryId == budget.CategoryId
                    && t.Date.Month == budget.Month
                    && t.Date.Year == budget.Year
                    && t.Category.Type == CategoryType.Expense)
                .SumAsync(t => (decimal?)t.Amount) ?? 0;

            var response = new BudgetResponseDto
            {
                Id = budget.Id,
                CategoryId = budget.CategoryId,
                CategoryName = budget.Category.Name,
                MonthlyLimit = budget.MonthlyLimit,
                Spent = spent,
                Remaining = budget.MonthlyLimit - spent,
                Month = budget.Month,
                Year = budget.Year,
                CreatedAt = budget.CreatedAt
            };

            return Ok(response);
        }

        // POST: api/budgets
        [HttpPost]
        public async Task<ActionResult<BudgetResponseDto>> CreateBudget(
            [FromBody] CreateBudgetDto dto,
            [FromQuery] int userId)
        {
            // Verify category belongs to user
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == dto.CategoryId && c.UserId == userId);

            if (category == null)
            {
                return BadRequest(new { message = "Invalid category" });
            }

            // Check if budget already exists for this category/month/year
            var exists = await _context.Budgets
                .AnyAsync(b => b.UserId == userId 
                    && b.CategoryId == dto.CategoryId
                    && b.Month == dto.Month
                    && b.Year == dto.Year);

            if (exists)
            {
                return BadRequest(new { message = "Budget already exists for this category and month" });
            }

            var budget = new Budget
            {
                CategoryId = dto.CategoryId,
                MonthlyLimit = dto.MonthlyLimit,
                Month = dto.Month,
                Year = dto.Year,
                UserId = userId
            };

            _context.Budgets.Add(budget);
            await _context.SaveChangesAsync();

            // Reload with category
            await _context.Entry(budget).Reference(b => b.Category).LoadAsync();

            // Calculate spent
            var spent = await _context.Transactions
                .Where(t => t.UserId == userId 
                    && t.CategoryId == budget.CategoryId
                    && t.Date.Month == budget.Month
                    && t.Date.Year == budget.Year
                    && t.Category.Type == CategoryType.Expense)
                .SumAsync(t => (decimal?)t.Amount) ?? 0;

            var response = new BudgetResponseDto
            {
                Id = budget.Id,
                CategoryId = budget.CategoryId,
                CategoryName = budget.Category.Name,
                MonthlyLimit = budget.MonthlyLimit,
                Spent = spent,
                Remaining = budget.MonthlyLimit - spent,
                Month = budget.Month,
                Year = budget.Year,
                CreatedAt = budget.CreatedAt
            };

            return CreatedAtAction(nameof(GetBudget), new { id = budget.Id, userId }, response);
        }

        // PUT: api/budgets/5
        [HttpPut("{id}")]
        public async Task<ActionResult<BudgetResponseDto>> UpdateBudget(
            int id,
            [FromBody] UpdateBudgetDto dto,
            [FromQuery] int userId)
        {
            var budget = await _context.Budgets
                .Include(b => b.Category)
                .FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);

            if (budget == null)
            {
                return NotFound(new { message = "Budget not found" });
            }

            budget.MonthlyLimit = dto.MonthlyLimit;
            await _context.SaveChangesAsync();

            // Calculate spent
            var spent = await _context.Transactions
                .Where(t => t.UserId == userId 
                    && t.CategoryId == budget.CategoryId
                    && t.Date.Month == budget.Month
                    && t.Date.Year == budget.Year
                    && t.Category.Type == CategoryType.Expense)
                .SumAsync(t => (decimal?)t.Amount) ?? 0;

            var response = new BudgetResponseDto
            {
                Id = budget.Id,
                CategoryId = budget.CategoryId,
                CategoryName = budget.Category.Name,
                MonthlyLimit = budget.MonthlyLimit,
                Spent = spent,
                Remaining = budget.MonthlyLimit - spent,
                Month = budget.Month,
                Year = budget.Year,
                CreatedAt = budget.CreatedAt
            };

            return Ok(response);
        }

        // DELETE: api/budgets/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBudget(int id, [FromQuery] int userId)
        {
            var budget = await _context.Budgets
                .FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);

            if (budget == null)
            {
                return NotFound(new { message = "Budget not found" });
            }

            _context.Budgets.Remove(budget);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Budget deleted successfully" });
        }
    }
}