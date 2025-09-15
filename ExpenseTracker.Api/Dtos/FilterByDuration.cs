using ExpenseTracker.Api.Enum;

namespace ExpenseTracker.Api.Dtos
{
    public class FilterByDuration
    {
        public DurationType? Duration { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
