using ExpenseTracker.Api.Model;

namespace ExpenseTracker.Api.Token
{
    public interface ITokenService
    {
        string CreateToken(UserApp user);
    }
}
