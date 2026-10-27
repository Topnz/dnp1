using Entities;

namespace BusinessLogic.Services;

public interface IPostsService
{
    Task<Post> CreateAsync(string title, string body, int userId);
    Task<Post> UpdateAsync(int id, string title, string body);
    Task DeleteAsync(int id);
    Task<Post> GetSingleAsync(int id);
    List<Post> GetMany(int? userId, string? title);
}
