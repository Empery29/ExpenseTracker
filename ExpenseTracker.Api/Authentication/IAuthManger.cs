using ExpenseTracker.Api.Dtos;
using ExpenseTracker.Api.Model;
using Microsoft.AspNetCore.Identity;

namespace ExpenseTracker.Api.Authentication
{
    public interface IAuthManger
    {
        Task<IEnumerable<IdentityError>> Register(UserApp user);

        //Task<(string token, IEnumerable<IdentityError> errors)> Login(string userName, string password);

        Task<bool> Login(LoginDto login);
    }
}
