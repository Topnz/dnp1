using JsonPlaceholderClient;

namespace ExJsonPlaceholderClient.Tests;

// These tests call the real JSONPlaceholder API, so they need an internet connection.
// JSONPlaceholder fakes writes: new items always get id 101, and nothing is actually saved.
public class PostServiceTests
{
    private readonly IPostService service = new HttpPostService(new HttpClient
    {
        BaseAddress = new Uri("https://jsonplaceholder.typicode.com/")
    });

    [Fact]
    public async Task GetAsync_ReturnsAllPosts()
    {
        var posts = await service.GetAsync();

        Assert.Equal(100, posts.Count);
        var first = posts.First();
        Assert.Equal(1, first.Id);
        Assert.Equal(1, first.UserId);
        Assert.NotEmpty(first.Title);
        Assert.NotEmpty(first.Body);
    }

    [Fact]
    public async Task AddAsync_ReturnsPostWithNewId()
    {
        var post = new Post { UserId = 1, Title = "Test title", Body = "Test body" };

        var created = await service.AddAsync(post);

        Assert.Equal(101, created.Id);
        Assert.Equal("Test title", created.Title);
        Assert.Equal("Test body", created.Body);
    }

    [Fact]
    public async Task UpdateAsync_ReturnsUpdatedPost()
    {
        var post = new Post { Id = 1, UserId = 1, Title = "Updated title", Body = "Updated body" };

        var updated = await service.UpdateAsync(post);

        Assert.Equal(1, updated.Id);
        Assert.Equal("Updated title", updated.Title);
        Assert.Equal("Updated body", updated.Body);
    }

    [Fact]
    public async Task UpdateAsync_ThrowsForPostThatDoesNotExist()
    {
        var post = new Post { Id = 9999, Title = "Nope" };

        await Assert.ThrowsAsync<HttpRequestException>(() => service.UpdateAsync(post));
    }

    [Fact]
    public async Task DeleteAsync_ReturnsDeletedPost()
    {
        var post = new Post { Id = 1 };

        var deleted = await service.DeleteAsync(post);

        Assert.Equal(1, deleted.Id);
    }
}
