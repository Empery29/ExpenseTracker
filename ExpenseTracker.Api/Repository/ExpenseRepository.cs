using ExpenseTracker.Api.Data;
using ExpenseTracker.Api.Enum;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace ExpenseTracker.Api.Repository
{
    public class ExpenseRepository : IExpenseRepository
    {
        private readonly ExpenseTrackerDbContext _context;

        public ExpenseRepository(ExpenseTrackerDbContext context)
        {
            _context = context;
        }

        public async Task<Expense> AddExpenseAsync(Expense expense)
        {
            var expenses = await _context.Expenses.AddAsync(expense);
            await _context.SaveChangesAsync();
            return expenses.Entity;
        }

        public async Task<IEnumerable<Expense>> CustomFilterDuration(DateTime startDate, DateTime endDate)
        {
            return await _context.Expenses.Where(x => x.Date >= startDate && x.Date <= endDate).ToListAsync();
        }

        public async void DeleteExpenseAsync(int id)
        {
            _context.Expenses.Remove(await GetExpenseByIdAsync(id));
        }

        public async Task<IEnumerable<Expense>> FilterByDuration(DurationType duration)
        {
            DateTime startDate = DateTime.UtcNow;
            switch((int)duration)
            {
                case 1:
                                        startDate = DateTime.UtcNow.AddDays(-7);
                    break;
                    case 2:
                        startDate = DateTime.UtcNow.AddMonths(-1);
                    break;
                    case 3:
                        startDate = DateTime.UtcNow.AddMonths(-3);
                    break;
            }
            return await _context.Expenses.Where(x => x.Date >= startDate).ToListAsync();
        }

        public async Task<IEnumerable<Expense>> GetAllExpensesAsync()
        {
           return await _context.Expenses.ToListAsync();
        }

      

        public async Task<Expense> GetExpenseByIdAsync(int id)
        {
            var model = await _context.Expenses.FirstOrDefaultAsync(x => x.Id == id);
            if (model == null)
            {
                throw new Exception("Expense not found");
            }
            await _context.SaveChangesAsync();
            return  model;
        }

      

        public async Task<Expense> UpdateExpenseAsync(Expense expense)
        {
           var model = _context.Expenses.Update(expense);
            await _context.SaveChangesAsync();
            return model.Entity;
        }
    }
}
