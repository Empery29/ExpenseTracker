using ExpenseTracker.Api.Dtos;
using ExpenseTracker.Api.Enum;
using ExpenseTracker.Api.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Api.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ExpensesController : ControllerBase
    {
        private readonly IExpenseService _expenseService;
        public ExpensesController(IExpenseService expenseService)
        {
            _expenseService = expenseService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllExpenses()
        {
            var expenses = await _expenseService.GetAllAsync();
            return Ok(expenses);
        }



        [HttpPost]
        public async Task<IActionResult> FilterByDuration1([FromBody]FilterByDuration duration)
        {
            var expenses = await _expenseService.FilterByDuration(duration);
            if (expenses == null || !expenses.Any())
            {
                return NotFound();
            }
            return Ok(expenses);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetExpenseById(int id)
        {
            var expense = await _expenseService.GetByIdAsync(id);
            if (expense == null)
            {
                return NotFound();
            }
            return Ok(expense);
        }
        [HttpPost]
        public async Task<IActionResult> AddExpense([FromBody] ExpenseDto expenseDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var createdExpense = await _expenseService.AddAsync(expenseDto);
            return CreatedAtAction(nameof(GetExpenseById), new { id = createdExpense.Id }, createdExpense);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateExpense(int id, [FromBody] ExpenseDto expenseDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var updatedExpense = await _expenseService.UpdateAsync(id, expenseDto);
            if (updatedExpense == null)
            {
                return NotFound();
            }
            return Ok(updatedExpense);
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteExpense(int id)
        {
            _expenseService.DeleteAsync(id);
            return NoContent();
        }
    }
}
