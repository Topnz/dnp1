using Entities;
using RepositoryContracts;

namespace BusinessLogic.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository userRepo;

    public AuthService(IUserRepository userRepo)
    {
        this.userRepo = userRepo;
    }

    public Task<User?> ValidateUser(string username, string password)
    {
        // Usernames are case-insensitive, matching the uniqueness check in UsersService.
        // NOTE: passwords are stored in plain text. A real system would store a salted hash instead.
        User? user = userRepo.GetMany().FirstOrDefault(u =>
            u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) && u.Password == password);

        return Task.FromResult(user);
    }
}
