using ExpenseTracker.Api.Data;
using ExpenseTracker.Api.Enum;

namespace ExpenseTracker.Api.Repository
{
    public interface IExpenseRepository
    {
       Task<IEnumerable<Expense>> GetAllExpensesAsync();
        Task<IEnumerable<Expense>> FilterByDuration(DurationType duration);
        Task<IEnumerable<Expense>> CustomFilterDuration(DateTime startDate, DateTime endDate);
        Task<Expense> GetExpenseByIdAsync(int id);
        Task<Expense> AddExpenseAsync(Expense expense);
        Task<Expense> UpdateExpenseAsync(Expense expense);
        void DeleteExpenseAsync(int id);



    }
}
