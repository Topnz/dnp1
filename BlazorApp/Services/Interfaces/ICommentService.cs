using ApiContracts;

namespace BlazorApp.Services;

public interface ICommentService
{
    Task<CommentDto> AddCommentAsync(CreateCommentDto request);
    Task<CommentDto> UpdateCommentAsync(int id, UpdateCommentDto request);
    Task DeleteCommentAsync(int id);
    Task<CommentDto> GetCommentAsync(int id);
    Task<List<CommentDto>> GetCommentsAsync(int? postId = null, int? userId = null);
}
