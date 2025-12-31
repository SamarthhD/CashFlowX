using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FinanceAPI.Data;
using FinanceAPI.Models;

namespace FinanceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/dashboard/summary?userId=1&month=12&year=2024
        [HttpGet("summary")]
        public async Task<ActionResult<object>> GetSummary(
            [FromQuery] int userId,
            [FromQuery] int? month = null,
            [FromQuery] int? year = null)
        {
            var targetMonth = month ?? DateTime.Now.Month;
            var targetYear = year ?? DateTime.Now.Year;

            var transactions = await _context.Transactions
                .Include(t => t.Category)
                .Where(t => t.UserId == userId 
                    && t.Date.Month == targetMonth 
                    && t.Date.Year == targetYear)
                .ToListAsync();

            var totalIncome = transactions
                .Where(t => t.Category.Type == CategoryType.Income)
                .Sum(t => t.Amount);

            var totalExpense = transactions
                .Where(t => t.Category.Type == CategoryType.Expense)
                .Sum(t => t.Amount);

            var balance = totalIncome - totalExpense;

            var transactionCount = transactions.Count;

            var summary = new
            {
                TotalIncome = totalIncome,
                TotalExpense = totalExpense,
                Balance = balance,
                TransactionCount = transactionCount,
                Month = targetMonth,
                Year = targetYear
            };

            return Ok(summary);
        }

        // GET: api/dashboard/category-breakdown?userId=1&month=12&year=2024
        [HttpGet("category-breakdown")]
        public async Task<ActionResult<object>> GetCategoryBreakdown(
            [FromQuery] int userId,
            [FromQuery] int? month = null,
            [FromQuery] int? year = null)
        {
            var targetMonth = month ?? DateTime.Now.Month;
            var targetYear = year ?? DateTime.Now.Year;

            var expensesByCategory = await _context.Transactions
                .Include(t => t.Category)
                .Where(t => t.UserId == userId 
                    && t.Date.Month == targetMonth 
                    && t.Date.Year == targetYear
                    && t.Category.Type == CategoryType.Expense)
                .GroupBy(t => new { t.Category.Id, t.Category.Name })
                .Select(g => new
                {
                    CategoryId = g.Key.Id,
                    CategoryName = g.Key.Name,
                    Amount = g.Sum(t => t.Amount),
                    Count = g.Count()
                })
                .OrderByDescending(x => x.Amount)
                .ToListAsync();

            var incomeByCategory = await _context.Transactions
                .Include(t => t.Category)
                .Where(t => t.UserId == userId 
                    && t.Date.Month == targetMonth 
                    && t.Date.Year == targetYear
                    && t.Category.Type == CategoryType.Income)
                .GroupBy(t => new { t.Category.Id, t.Category.Name })
                .Select(g => new
                {
                    CategoryId = g.Key.Id,
                    CategoryName = g.Key.Name,
                    Amount = g.Sum(t => t.Amount),
                    Count = g.Count()
                })
                .OrderByDescending(x => x.Amount)
                .ToListAsync();

            var result = new
            {
                Expenses = expensesByCategory,
                Income = incomeByCategory,
                Month = targetMonth,
                Year = targetYear
            };

            return Ok(result);
        }

        // GET: api/dashboard/monthly-trends?userId=1&months=6
        [HttpGet("monthly-trends")]
        public async Task<ActionResult<object>> GetMonthlyTrends(
            [FromQuery] int userId,
            [FromQuery] int months = 6)
        {
            var trends = new List<object>();

            for (int i = months - 1; i >= 0; i--)
            {
                var targetDate = DateTime.Now.AddMonths(-i);
                var month = targetDate.Month;
                var year = targetDate.Year;

                var transactions = await _context.Transactions
                    .Include(t => t.Category)
                    .Where(t => t.UserId == userId 
                        && t.Date.Month == month 
                        && t.Date.Year == year)
                    .ToListAsync();

                var income = transactions
                    .Where(t => t.Category.Type == CategoryType.Income)
                    .Sum(t => t.Amount);

                var expense = transactions
                    .Where(t => t.Category.Type == CategoryType.Expense)
                    .Sum(t => t.Amount);

                trends.Add(new
                {
                    Month = targetDate.ToString("MMM yyyy"), // "Dec 2024"
                    Income = income,
                    Expense = expense,
                    Balance = income - expense
                });
            }

            return Ok(trends);
        }

        // GET: api/dashboard/recent-transactions?userId=1&limit=10
        [HttpGet("recent-transactions")]
        public async Task<ActionResult<object>> GetRecentTransactions(
            [FromQuery] int userId,
            [FromQuery] int limit = 10)
        {
            var transactions = await _context.Transactions
                .Include(t => t.Category)
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.Date)
                .ThenByDescending(t => t.CreatedAt)
                .Take(limit)
                .Select(t => new
                {
                    t.Id,
                    t.Amount,
                    t.Date,
                    t.Description,
                    CategoryName = t.Category.Name,
                    CategoryType = t.Category.Type.ToString()
                })
                .ToListAsync();

            return Ok(transactions);
        }
    }
}