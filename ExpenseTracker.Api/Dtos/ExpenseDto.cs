using ExpenseTracker.Api.Enum;

namespace ExpenseTracker.Api.Dtos
{
    public class ExpenseDto
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public decimal Amount { get; set; }
        public Category Category { get; set; } 
        public DateTime Date { get; set; } = DateTime.UtcNow;
    }
}
