using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Api.Dtos
{
    public class RegisterUserResponseDto
    {
        [Required] public string FirstName { get; set; }
        [Required] public string UserName { get; set; }
        [Required] public string Email { get; set; }
        [Required] public string Token { get; set; }
    }
}
