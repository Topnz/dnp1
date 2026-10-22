using System.Net.Http.Json;
using ApiContracts;

namespace BlazorApp.Services;

public class HttpUserService : IUserService
{
    private readonly HttpClient client;

    public HttpUserService(HttpClient client)
    {
        this.client = client;
    }

    public async Task<UserDto> AddUserAsync(CreateUserDto request)
    {
        HttpResponseMessage response = await client.PostAsJsonAsync("users", request);
        return await response.ReadOrThrowAsync<UserDto>();
    }

    public async Task<UserDto> UpdateUserAsync(int id, UpdateUserDto request)
    {
        HttpResponseMessage response = await client.PatchAsJsonAsync($"users/{id}", request);
        return await response.ReadOrThrowAsync<UserDto>();
    }

    public async Task DeleteUserAsync(int id)
    {
        HttpResponseMessage response = await client.DeleteAsync($"users/{id}");
        await response.ThrowIfErrorAsync();
    }

    public async Task<UserDto> GetUserAsync(int id)
    {
        HttpResponseMessage response = await client.GetAsync($"users/{id}");
        return await response.ReadOrThrowAsync<UserDto>();
    }

    public async Task<List<UserDto>> GetUsersAsync(string? username = null)
    {
        string uri = "users";
        if (!string.IsNullOrWhiteSpace(username))
        {
            uri += $"?username={Uri.EscapeDataString(username)}";
        }

        HttpResponseMessage response = await client.GetAsync(uri);
        return await response.ReadOrThrowAsync<List<UserDto>>();
    }
}
