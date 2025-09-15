using ExpenseTracker.Api.Data;
using ExpenseTracker.Api.Dtos;
using ExpenseTracker.Api.Enum;
using ExpenseTracker.Api.Repository;

namespace ExpenseTracker.Api.Services
{
    public class ExpenseService : IExpenseService
    {
        private readonly IExpenseRepository _repo;
        public ExpenseService(IExpenseRepository repo)
        {
            _repo = repo;
        }
        public async Task<ExpenseDto> AddAsync(ExpenseDto expenseDto)
        {
            var expense = new Expense
            {
                Amount = expenseDto.Amount,
                Date = expenseDto.Date,
                Description = expenseDto.Description,
                Category = expenseDto.Category
            };

            var model = await _repo.AddExpenseAsync(expense);
            return new ExpenseDto
            {
                Id = model.Id,
                Amount = model.Amount,
                Date = model.Date,
                Description = model.Description,
                Category = model.Category
            };  

        }

        public void DeleteAsync(int id)
        {
            _repo.DeleteExpenseAsync(id);
        }

        public async Task<IEnumerable<ExpenseDto>> FilterByDuration(FilterByDuration duration)
        {
            IEnumerable<Expense> expense= null;
            if (duration.EndDate != null && duration.StartDate != null)
            {
                expense = await _repo.CustomFilterDuration(duration.StartDate.Value, duration.EndDate.Value);
            }
            else
            {
                expense = await _repo.FilterByDuration(duration.Duration.Value);
            }
            return expense.Select(expense => new ExpenseDto
            {
                Id = expense.Id,
                Amount = expense.Amount,
                Date = expense.Date,
                Description = expense.Description,
                Category = expense.Category
            });

        }

        public async Task<IEnumerable<ExpenseDto>> GetAllAsync()
        {
            var expenses = await _repo.GetAllExpensesAsync();
            return expenses.Select(expense => new ExpenseDto
            {
                Id = expense.Id,
                Amount = expense.Amount,
                Date = expense.Date,
                Description = expense.Description,
                Category = expense.Category
            });
          
        }

        public async Task<ExpenseDto> GetByIdAsync(int id)
        {
            var expense = await _repo.GetExpenseByIdAsync(id);
            return new ExpenseDto
            {
                Id = expense.Id,
                Amount = expense.Amount,
                Date = expense.Date,
                Description = expense.Description,
                Category = expense.Category
            };
        }

      
        public Task<ExpenseDto> UpdateAsync(int id, ExpenseDto expenseDto)
        {
            var expense = new Expense
            {
                Id = id,
                Amount = expenseDto.Amount,
                Date = expenseDto.Date,
                Description = expenseDto.Description,
                Category = expenseDto.Category
            };
            return _repo.UpdateExpenseAsync(expense).ContinueWith(task =>
            {
                var model = task.Result;
                return new ExpenseDto
                {
                    Id = model.Id,
                    Amount = model.Amount,
                    Date = model.Date,
                    Description = model.Description,
                    Category = model.Category
                };
            });

        }
    }
}
