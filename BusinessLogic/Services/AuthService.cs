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
        string lowered = username.ToLower();
        User? user = userRepo.GetMany().FirstOrDefault(u =>
            u.Username.ToLower() == lowered && u.Password == password);

        return Task.FromResult(user);
    }
}
