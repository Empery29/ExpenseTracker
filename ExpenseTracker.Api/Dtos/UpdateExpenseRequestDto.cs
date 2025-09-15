namespace ExpenseTracker.Api.Dtos
{
    public class UpdateExpenseRequestDto
    {
        public string Description { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow;
    }
}
