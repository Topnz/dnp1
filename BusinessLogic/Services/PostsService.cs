using BusinessLogic.Exceptions;
using Entities;
using RepositoryContracts;

namespace BusinessLogic.Services;

public class PostsService : IPostsService
{
    private readonly IPostRepository postRepo;
    private readonly IUsersService usersService;

    public PostsService(IPostRepository postRepo, IUsersService usersService)
    {
        this.postRepo = postRepo;
        this.usersService = usersService;
    }

    public async Task<Post> CreateAsync(string title, string body, int userId)
    {
        ValidateContent(title, body);
        await EnsureUserExists(userId);

        Post post = new()
        {
            Title = title,
            Body = body,
            UserId = userId
        };
        return await postRepo.AddAsync(post);
    }

    public async Task<Post> UpdateAsync(int id, string title, string body)
    {
        ValidateContent(title, body);

        Post post = await GetSingleAsync(id);
        post.Title = title;
        post.Body = body;
        await postRepo.UpdateAsync(post);
        return post;
    }

    public async Task DeleteAsync(int id)
    {
        await GetSingleAsync(id);
        await postRepo.DeleteAsync(id);
    }

    public async Task<Post> GetSingleAsync(int id)
    {
        try
        {
            return await postRepo.GetSingleAsync(id);
        }
        catch (InvalidOperationException)
        {
            throw new NotFoundException($"Post with ID '{id}' not found");
        }
    }

    public List<Post> GetMany(int? userId, string? title)
    {
        IQueryable<Post> posts = postRepo.GetMany();

        if (userId is not null)
        {
            posts = posts.Where(p => p.UserId == userId);
        }

        if (!string.IsNullOrWhiteSpace(title))
        {
            string lowered = title.ToLower();
            posts = posts.Where(p => p.Title.ToLower().Contains(lowered));
        }

        return posts.ToList();
    }

    private static void ValidateContent(string title, string body)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ValidationException("Title is required");
        }

        if (string.IsNullOrWhiteSpace(body))
        {
            throw new ValidationException("Body is required");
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
