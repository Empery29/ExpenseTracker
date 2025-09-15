using ExpenseTracker.Api.Enum;

namespace ExpenseTracker.Api.Dtos
{
    public class CreateExpenseRequestDto
    {
        public string Description { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow;
        public Category Category { get; set; }
    }
}
