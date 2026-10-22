using System.Text.Json;
using Entities;
using RepositoryContracts;

namespace WebAPI.DummyData;

/// <summary>
/// Fills the repositories with dummy data from dummy-data.json when they are all empty.
/// Remove this folder and the call in Program.cs when switching to a database.
/// </summary>
public static class DummyDataSeeder
{
    public static async Task SeedAsync(IServiceProvider services, string jsonPath)
    {
        using IServiceScope scope = services.CreateScope();
        IUserRepository userRepo = scope.ServiceProvider.GetRequiredService<IUserRepository>();
        IPostRepository postRepo = scope.ServiceProvider.GetRequiredService<IPostRepository>();
        ICommentRepository commentRepo = scope.ServiceProvider.GetRequiredService<ICommentRepository>();

        if (userRepo.GetMany().Any() || postRepo.GetMany().Any() || commentRepo.GetMany().Any())
        {
            return;
        }

        string json = await File.ReadAllTextAsync(jsonPath);
        SeedData data = JsonSerializer.Deserialize<SeedData>(json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;

        // The repositories assign their own ids, so map the ids from the json to the new ones.
        Dictionary<int, int> userIds = new();
        foreach (SeedUser user in data.Users)
        {
            User created = await userRepo.AddAsync(new User { Username = user.Username, Password = user.Password });
            userIds[user.Id] = created.Id;
        }

        Dictionary<int, int> postIds = new();
        foreach (SeedPost post in data.Posts)
        {
            Post created = await postRepo.AddAsync(new Post
            {
                Title = post.Title,
                Body = post.Body,
                UserId = userIds[post.UserId]
            });
            postIds[post.Id] = created.Id;
        }

        foreach (SeedComment comment in data.Comments)
        {
            await commentRepo.AddAsync(new Comment(comment.Body, postIds[comment.PostId], userIds[comment.UserId]));
        }
    }

    private record SeedData(List<SeedUser> Users, List<SeedPost> Posts, List<SeedComment> Comments);

    private record SeedUser(int Id, string Username, string Password);

    private record SeedPost(int Id, string Title, string Body, int UserId);

    private record SeedComment(string Body, int PostId, int UserId);
}
