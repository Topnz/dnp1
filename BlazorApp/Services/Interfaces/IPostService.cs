using ApiContracts;

namespace BlazorApp.Services;

public interface IPostService
{
    Task<PostDto> AddPostAsync(CreatePostDto request);
    Task<PostDto> UpdatePostAsync(int id, UpdatePostDto request);
    Task DeletePostAsync(int id);
    Task<PostDto> GetPostAsync(int id);
    Task<List<PostDto>> GetPostsAsync(int? userId = null, string? title = null);
}
