using ExpenseTracker.Api.Enum;
using ExpenseTracker.Api.Model;

namespace ExpenseTracker.Api.Data
{


    public class Expense
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public decimal Amount { get; set; }
        public string? UserId { get; set; }
        public UserApp? User { get; set; }
        public Category Category { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow;
    }
}
