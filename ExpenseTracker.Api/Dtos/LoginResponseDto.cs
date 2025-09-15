using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Api.Dtos
{
    public class LoginResponseDto
    {
        [Required] public string Email { get; set; }
        [Required] public string Password { get; set; }
        [Required] public string Token { get; set; }
    }
}
