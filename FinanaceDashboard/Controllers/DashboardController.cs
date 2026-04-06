using FinanaceDashboard.Data;
using FinanaceDashboard.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinanaceDashboard.Controllers
{
    [ApiController]
    [Route("api/dashboard")]
    public class DashboardController : ControllerBase
    {
        private readonly AppDbContext _context;
        public DashboardController(AppDbContext context) { _context = context; }

        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary([FromQuery] int? userId)
        {
            var q = _context.Transactions.Include(t => t.User).AsQueryable();
            if (userId.HasValue) q = q.Where(t => t.UserId == userId.Value);
            var all = await q.ToListAsync();

            var income = all.Where(t => t.Type == "Income").Sum(t => t.Amount);
            var expenses = all.Where(t => t.Type == "Expense").Sum(t => t.Amount);

            return Ok(new DashboardSummaryDto
            {
                TotalIncome = income,
                TotalExpenses = expenses,
                NetBalance = income - expenses,
                CategoryBreakdown = all
                    .GroupBy(t => new { t.Category, t.Type })
                    .Select(g => new CategorySummaryDto
                    {
                        Category = g.Key.Category,
                        Type = g.Key.Type,
                        Total = g.Sum(t => t.Amount)
                    }).OrderByDescending(c => c.Total).ToList(),
                MonthlyTrends = all
                    .GroupBy(t => t.Date.ToString("yyyy-MM"))
                    .Select(g => new MonthlyTrendDto
                    {
                        Month = g.Key,
                        Income = g.Where(t => t.Type == "Income").Sum(t => t.Amount),
                        Expenses = g.Where(t => t.Type == "Expense").Sum(t => t.Amount)
                    }).OrderBy(m => m.Month).ToList(),
                RecentActivity = all.OrderByDescending(t => t.Date).Take(10)
                    .Select(t => new TransactionResponseDto
                    {
                        Id = t.Id,
                        Amount = t.Amount,
                        Type = t.Type,
                        Category = t.Category,
                        Date = t.Date,
                        Notes = t.Notes,
                        UserId = t.UserId,
                        UserName = t.User?.Name ?? "Unknown"
                    }).ToList()
            });
        }
        [HttpGet("weekly")]
        public async Task<IActionResult> GetWeekly()
        {
            var since = DateTime.UtcNow.AddDays(-7);
            var txs = await _context.Transactions.Where(t => t.Date >= since).ToListAsync();
            var income = txs.Where(t => t.Type == "Income").Sum(t => t.Amount);
            var expense = txs.Where(t => t.Type == "Expense").Sum(t => t.Amount);
            return Ok(new { Period = "Last 7 days", Income = income, Expenses = expense, Net = income - expense });
        }
    }
}
