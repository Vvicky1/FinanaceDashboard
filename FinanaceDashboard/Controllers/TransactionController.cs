using FinanaceDashboard.Data;
using FinanaceDashboard.DTOs;
using FinanaceDashboard.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinanaceDashboard.Controllers
{
    [ApiController]
    [Route("api/transactions")]
    public class TransactionController : ControllerBase
    {
        private readonly AppDbContext _context;
        public TransactionController(AppDbContext context) { _context = context; }

        [HttpGet]
        public async Task<IActionResult> GetTransactions(
            [FromQuery] string? type, [FromQuery] string? category,
            [FromQuery] DateTime? from, [FromQuery] DateTime? to,
            [FromQuery] int? userId)
        {
            var q = _context.Transactions.Include(t => t.User).AsQueryable();
            if (!string.IsNullOrEmpty(type)) q = q.Where(t => t.Type == type);
            if (!string.IsNullOrEmpty(category)) q = q.Where(t => t.Category == category);
            if (from.HasValue) q = q.Where(t => t.Date >= from.Value);
            if (to.HasValue) q = q.Where(t => t.Date <= to.Value);
            if (userId.HasValue) q = q.Where(t => t.UserId == userId.Value);

            return Ok(await q.OrderByDescending(t => t.Date)
               .Select(t => new TransactionResponseDto
               {
                   Id = t.Id,
                   Amount = t.Amount,
                   Type = t.Type,
                   Category = t.Category,
                   Date = t.Date,
                   Notes = t.Notes,
                   UserId = t.UserId,
                   UserName = t.User != null ? t.User.Name : "Unknown"
               }).ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTransaction(int id)
        {
            var t = await _context.Transactions.Include(t => t.User)
                .FirstOrDefaultAsync(t => t.Id == id);
            if (t == null) return NotFound(new { error = "Not found." });
            return Ok(new TransactionResponseDto
            {
                Id = t.Id,
                Amount = t.Amount,
                Type = t.Type,
                Category = t.Category,
                Date = t.Date,
                Notes = t.Notes,
                UserId = t.UserId,
                UserName = t.User?.Name ?? "Unknown"
            });
        }
        [HttpPost]
        public async Task<IActionResult> CreateTransaction([FromBody] CreateTransactionDto dto)
        {
            if (dto.Amount <= 0)
                return BadRequest(new { error = "Amount must be > 0." });
            if (!new[] { "Income", "Expense" }.Contains(dto.Type))
                return BadRequest(new { error = "Type must be Income or Expense." });
            if (string.IsNullOrWhiteSpace(dto.Category))
                return BadRequest(new { error = "Category is required." });
            if (!await _context.Users.AnyAsync(u => u.Id == dto.UserId && u.IsActive))
                return BadRequest(new { error = "Invalid UserId." });

            var tx = new Transaction
            {
                Amount = dto.Amount,
                Type = dto.Type,
                Category = dto.Category,
                Date = dto.Date,
                Notes = dto.Notes,
                UserId = dto.UserId
            };
            _context.Transactions.Add(tx);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetTransaction), new { id = tx.Id },
                new { message = "Created.", id = tx.Id });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTransaction(int id, [FromBody] UpdateTransactionDto dto)
        {
            var tx = await _context.Transactions.FindAsync(id);
            if (tx == null) return NotFound(new { error = "Not found." });
            if (dto.Amount.HasValue) tx.Amount = dto.Amount.Value;
            if (dto.Type != null) tx.Type = dto.Type;
            if (dto.Category != null) tx.Category = dto.Category;
            if (dto.Date.HasValue) tx.Date = dto.Date.Value;
            if (dto.Notes != null) tx.Notes = dto.Notes;
            await _context.SaveChangesAsync();
            return Ok(new { message = "Updated." });
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTransaction(int id)
        {
            var tx = await _context.Transactions.IgnoreQueryFilters()
                .FirstOrDefaultAsync(t => t.Id == id);
            if (tx == null) return NotFound(new { error = "Not found." });
            tx.IsDeleted = true;
            await _context.SaveChangesAsync();
            return Ok(new { message = "Deleted." });
        }
    }
}
