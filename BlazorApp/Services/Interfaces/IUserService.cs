using ApiContracts;

namespace BlazorApp.Services;

public interface IUserService
{
    Task<UserDto> AddUserAsync(CreateUserDto request);
    Task<UserDto> UpdateUserAsync(int id, UpdateUserDto request);
    Task DeleteUserAsync(int id);
    Task<UserDto> GetUserAsync(int id);
    Task<List<UserDto>> GetUsersAsync(string? username = null);
}
