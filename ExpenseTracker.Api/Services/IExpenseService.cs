using ExpenseTracker.Api.Dtos;

namespace ExpenseTracker.Api.Services
{
    public interface IExpenseService
    {
        Task<IEnumerable<ExpenseDto>> GetAllAsync();
        Task<IEnumerable<ExpenseDto>> FilterByDuration(FilterByDuration duration);
        Task<ExpenseDto> GetByIdAsync(int id);
        Task<ExpenseDto> AddAsync(ExpenseDto expenseDto);
        Task<ExpenseDto> UpdateAsync(int id, ExpenseDto expenseDto);
        void DeleteAsync(int id);


    }
}
