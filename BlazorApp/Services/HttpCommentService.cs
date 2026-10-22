using System.Net.Http.Json;
using ApiContracts;

namespace BlazorApp.Services;

public class HttpCommentService : ICommentService
{
    private readonly HttpClient client;

    public HttpCommentService(HttpClient client)
    {
        this.client = client;
    }

    public async Task<CommentDto> AddCommentAsync(CreateCommentDto request)
    {
        HttpResponseMessage response = await client.PostAsJsonAsync("comments", request);
        return await response.ReadOrThrowAsync<CommentDto>();
    }

    public async Task<CommentDto> UpdateCommentAsync(int id, UpdateCommentDto request)
    {
        HttpResponseMessage response = await client.PatchAsJsonAsync($"comments/{id}", request);
        return await response.ReadOrThrowAsync<CommentDto>();
    }

    public async Task DeleteCommentAsync(int id)
    {
        HttpResponseMessage response = await client.DeleteAsync($"comments/{id}");
        await response.ThrowIfErrorAsync();
    }

    public async Task<CommentDto> GetCommentAsync(int id)
    {
        HttpResponseMessage response = await client.GetAsync($"comments/{id}");
        return await response.ReadOrThrowAsync<CommentDto>();
    }

    public async Task<List<CommentDto>> GetCommentsAsync(int? postId = null, int? userId = null)
    {
        List<string> query = new();
        if (postId is not null)
        {
            query.Add($"postId={postId}");
        }
        if (userId is not null)
        {
            query.Add($"userId={userId}");
        }

        string uri = query.Count == 0 ? "comments" : $"comments?{string.Join("&", query)}";
        HttpResponseMessage response = await client.GetAsync(uri);
        return await response.ReadOrThrowAsync<List<CommentDto>>();
    }
}
