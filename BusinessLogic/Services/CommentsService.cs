using BusinessLogic.Exceptions;
using Entities;
using RepositoryContracts;

namespace BusinessLogic.Services;

public class CommentsService : ICommentsService
{
    private readonly ICommentRepository commentRepo;
    private readonly IPostsService postsService;
    private readonly IUsersService usersService;

    public CommentsService(ICommentRepository commentRepo, IPostsService postsService, IUsersService usersService)
    {
        this.commentRepo = commentRepo;
        this.postsService = postsService;
        this.usersService = usersService;
    }

    public async Task<Comment> CreateAsync(string body, int postId, int userId)
    {
        ValidateBody(body);
        await EnsurePostExists(postId);
        await EnsureUserExists(userId);

        Comment comment = new(body, postId, userId);
        return await commentRepo.AddAsync(comment);
    }

    public async Task<Comment> UpdateAsync(int id, string body)
    {
        ValidateBody(body);

        Comment comment = await GetSingleAsync(id);
        comment.Body = body;
        await commentRepo.UpdateAsync(comment);
        return comment;
    }

    public async Task DeleteAsync(int id)
    {
        await GetSingleAsync(id);
        await commentRepo.DeleteAsync(id);
    }

    public async Task<Comment> GetSingleAsync(int id)
    {
        try
        {
            return await commentRepo.GetSingleAsync(id);
        }
        catch (InvalidOperationException)
        {
            throw new NotFoundException($"Comment with ID '{id}' not found");
        }
    }

    public List<Comment> GetMany(int? postId, int? userId)
    {
        IQueryable<Comment> comments = commentRepo.GetMany();

        if (postId is not null)
        {
            comments = comments.Where(c => c.PostId == postId);
        }

        if (userId is not null)
        {
            comments = comments.Where(c => c.UserId == userId);
        }

        return comments.ToList();
    }

    private static void ValidateBody(string body)
    {
        if (string.IsNullOrWhiteSpace(body))
        {
            throw new ValidationException("Body is required");
        }
    }

    private async Task EnsurePostExists(int postId)
    {
        try
        {
            await postsService.GetSingleAsync(postId);
        }
        catch (NotFoundException)
        {
            throw new ValidationException($"Post with ID '{postId}' does not exist");
        }
    }

    private async Task EnsureUserExists(int userId)
    {
        try
        {
            await usersService.GetSingleAsync(userId);
        }
        catch (NotFoundException)
        {
            throw new ValidationException($"User with ID '{userId}' does not exist");
        }
    }
}
