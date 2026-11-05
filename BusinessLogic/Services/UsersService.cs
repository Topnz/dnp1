using BusinessLogic.Exceptions;
using Entities;
using RepositoryContracts;

namespace BusinessLogic.Services;

public class UsersService : IUsersService
{
    private readonly IUserRepository userRepo;

    public UsersService(IUserRepository userRepo)
    {
        this.userRepo = userRepo;
    }

    public async Task<User> CreateAsync(string username, string password)
    {
        ValidateCredentials(username, password);
        EnsureUsernameIsAvailable(username);

        User user = new()
        {
            Username = username,
            Password = password
        };
        return await userRepo.AddAsync(user);
    }

    public async Task<User> UpdateAsync(int id, string username, string password)
    {
        ValidateCredentials(username, password);
        EnsureUsernameIsAvailable(username, id);

        User user = await GetSingleAsync(id);
        user.Username = username;
        user.Password = password;
        await userRepo.UpdateAsync(user);
        return user;
    }

    public async Task DeleteAsync(int id)
    {
        await GetSingleAsync(id);
        await userRepo.DeleteAsync(id);
    }

    public async Task<User> GetSingleAsync(int id)
    {
        try
        {
            return await userRepo.GetSingleAsync(id);
        }
        catch (InvalidOperationException)
        {
            throw new NotFoundException($"User with ID '{id}' not found");
        }
    }

    public List<User> GetMany(string? username)
    {
        IQueryable<User> users = userRepo.GetMany();

        if (!string.IsNullOrWhiteSpace(username))
        {
            string lowered = username.ToLower();
            users = users.Where(u => u.Username.ToLower().Contains(lowered));
        }

        return users.ToList();
    }

    private static void ValidateCredentials(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            throw new ValidationException("Username is required");
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            throw new ValidationException("Password is required");
        }
    }

    private void EnsureUsernameIsAvailable(string username, int? exceptId = null)
    {
        string lowered = username.ToLower();
        bool taken = userRepo.GetMany().Any(u =>
            u.Id != exceptId && u.Username.ToLower() == lowered);

        if (taken)
        {
            throw new ConflictException($"Username '{username}' is already taken");
        }
    }
}
