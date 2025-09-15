using ExpenseTracker.Api.Dtos;
using ExpenseTracker.Api.Model;
using Microsoft.AspNetCore.Identity;

namespace ExpenseTracker.Api.Authentication
{
    public class AuthManager : IAuthManger
    {
        private readonly UserManager<UserApp> _userManager;
        private readonly SignInManager<UserApp> _signInManager;
        public AuthManager(UserManager<UserApp> userManager, SignInManager<UserApp> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }
      
        public async Task<bool> Login(LoginDto login)
        {
            bool isValiduser = false;
            try
            {
                var user = await _userManager.FindByEmailAsync(login.Email);

                isValiduser = await _userManager.CheckPasswordAsync(user, login.Password);  
            }
            catch (Exception)
            {
                throw;
            }
            return isValiduser;
        }

        public async Task<IEnumerable<IdentityError>> Register(UserApp user)
        {
            var users = new UserApp()
            {
                FirstName = user.FirstName,
                UserName = user.UserName,
                LastName = user.LastName,
                Email = user.Email,
            };

            var result = _userManager.CreateAsync(users, user.PasswordHash);
            return Array.Empty<IdentityError>();




            //if (result.Succeeded)
            //{
            //   return await Array.Empty<IdentityError>();
            //}
            //return result.Errors;
        }
    }
}
