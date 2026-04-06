namespace FinanaceDashboard.Models
{
    public class Transaction
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public DateTime Date { get; set; } = DateTime.UtcNow;
        public string? Notes { get; set; }
        public int UserId { get; set; }
        public User? User { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}
