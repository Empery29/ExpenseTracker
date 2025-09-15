using ExpenseTracker.Api.Authentication;
using ExpenseTracker.Api.Dtos;
using ExpenseTracker.Api.Model;
using ExpenseTracker.Api.Token;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly ITokenService _token;
        private readonly IAuthManger _authManager;

        private readonly UserManager<UserApp> _userManager;
        public AccountController(UserManager<UserApp> userManager, ITokenService token, IAuthManger authManager)
        {
            _token = token;
            _userManager = userManager;
            _authManager = authManager;
        }


        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterUserRequestDto userDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var appUser = new UserApp()
                {
                    FirstName = userDto.FirstName,
                    UserName = userDto.UserName,
                    LastName = userDto.LastName,
                    Email = userDto.Email,
                };

                var createUser = await _userManager.CreateAsync(appUser, userDto.Password);

                if (!createUser.Succeeded)
                {
                    var errors = createUser.Errors.Select(e => e.Description);
                    return BadRequest(new { Errors = errors });
                }

                // Ensure "User" role exists before adding
                var roleResult = await _userManager.AddToRoleAsync(appUser, "User");

                if (!roleResult.Succeeded)
                {
                    var errors = roleResult.Errors.Select(e => e.Description);
                    return BadRequest(new { Errors = errors });
                }

                return Ok(new RegisterUserResponseDto
                {
                    FirstName = userDto.FirstName,
                    UserName = userDto.UserName,
                    Email = userDto.Email,
                    Token = _token.CreateToken(appUser)
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.InnerException?.Message ?? ex.Message}");
            }
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await _userManager.FindByEmailAsync(loginDto.Email);
            if (user == null || !await _userManager.CheckPasswordAsync(user, loginDto.Password))
                return Unauthorized("Invalid Email or Password.");
            return Ok(new LoginResponseDto
            {
                Password = user.PasswordHash,
                Email = user.Email,
                Token = _token.CreateToken(user)
            });
        }
    }

        }
    



