using System.Net.Http.Json;
using ApiContracts;

namespace BlazorApp.Services;

public class HttpPostService : IPostService
{
    private readonly HttpClient client;

    public HttpPostService(HttpClient client)
    {
        this.client = client;
    }

    public async Task<PostDto> AddPostAsync(CreatePostDto request)
    {
        HttpResponseMessage response = await client.PostAsJsonAsync("posts", request);
        return await response.ReadOrThrowAsync<PostDto>();
    }

    public async Task<PostDto> UpdatePostAsync(int id, UpdatePostDto request)
    {
        HttpResponseMessage response = await client.PatchAsJsonAsync($"posts/{id}", request);
        return await response.ReadOrThrowAsync<PostDto>();
    }

    public async Task DeletePostAsync(int id)
    {
        HttpResponseMessage response = await client.DeleteAsync($"posts/{id}");
        await response.ThrowIfErrorAsync();
    }

    public async Task<PostDto> GetPostAsync(int id)
    {
        HttpResponseMessage response = await client.GetAsync($"posts/{id}");
        return await response.ReadOrThrowAsync<PostDto>();
    }

    public async Task<List<PostDto>> GetPostsAsync(int? userId = null, string? title = null)
    {
        List<string> query = new();
        if (userId is not null)
        {
            query.Add($"userId={userId}");
        }
        if (!string.IsNullOrWhiteSpace(title))
        {
            query.Add($"title={Uri.EscapeDataString(title)}");
        }

        string uri = query.Count == 0 ? "posts" : $"posts?{string.Join("&", query)}";
        HttpResponseMessage response = await client.GetAsync(uri);
        return await response.ReadOrThrowAsync<List<PostDto>>();
    }
}
