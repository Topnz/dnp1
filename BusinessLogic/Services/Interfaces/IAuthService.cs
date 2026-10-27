using Entities;

namespace BusinessLogic.Services;

public interface IAuthService
{
    // Returns the user if the username and password match, otherwise null
    Task<User?> ValidateUser(string username, string password);
}
