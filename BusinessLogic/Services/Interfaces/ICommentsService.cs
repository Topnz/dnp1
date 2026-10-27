using Entities;

namespace BusinessLogic.Services;

public interface ICommentsService
{
    Task<Comment> CreateAsync(string body, int postId, int userId);
    Task<Comment> UpdateAsync(int id, string body);
    Task DeleteAsync(int id);
    Task<Comment> GetSingleAsync(int id);
    List<Comment> GetMany(int? postId, int? userId);
}
