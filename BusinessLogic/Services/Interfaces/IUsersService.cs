using Entities;

namespace BusinessLogic.Services;

public interface IUsersService
{
    Task<User> CreateAsync(string username, string password);
    Task<User> UpdateAsync(int id, string username, string password);
    Task DeleteAsync(int id);
    Task<User> GetSingleAsync(int id);
    List<User> GetMany(string? username);
}
