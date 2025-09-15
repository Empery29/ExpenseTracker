using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Api.Model
{
    public class UserApp : IdentityUser

    {
        [Required] public string FirstName { get; set; }
        [Required] public string LastName { get; set; }

    }
}
