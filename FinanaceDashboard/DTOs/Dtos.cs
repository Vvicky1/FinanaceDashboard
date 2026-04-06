namespace FinanaceDashboard.DTOs
{
    public class CreateUserDto
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = "Viewer";
    }
    public class UserResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }
    public class UpdateUserDto
    {
        public string? Role { get; set; }
        public bool? IsActive { get; set; }
    }
    public class CreateTransactionDto
    {
        public decimal Amount { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public DateTime Date { get; set; } = DateTime.UtcNow;
        public string? Notes { get; set; }
        public int UserId { get; set; }
    }
    public class UpdateTransactionDto
    {
        public decimal? Amount { get; set; }
        public string? Type { get; set; }
        public string? Category { get; set; }
        public DateTime? Date { get; set; }
        public string? Notes { get; set; }
    }
    public class TransactionResponseDto
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string? Notes { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
    }
    public class DashboardSummaryDto
    {
        public decimal TotalIncome { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal NetBalance { get; set; }
        public List<CategorySummaryDto> CategoryBreakdown { get; set; } = new();
        public List<MonthlyTrendDto> MonthlyTrends { get; set; } = new();
        public List<TransactionResponseDto> RecentActivity { get; set; } = new();
    }
    public class CategorySummaryDto
    {
        public string Category { get; set; } = string.Empty;
        public decimal Total { get; set; }
        public string Type { get; set; } = string.Empty;
    }
    public class MonthlyTrendDto
    {
        public string Month { get; set; } = string.Empty;
        public decimal Income { get; set; }
        public decimal Expenses { get; set; }
    }

}
