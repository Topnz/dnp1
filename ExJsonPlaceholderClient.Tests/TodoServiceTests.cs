using JsonPlaceholderClient;

namespace ExJsonPlaceholderClient.Tests;

// These tests call the real JSONPlaceholder API, so they need an internet connection.
// JSONPlaceholder fakes writes: new items always get id 201, and nothing is actually saved.
public class TodoServiceTests
{
    private readonly ITodoService service = new HttpTodoService(new HttpClient
    {
        BaseAddress = new Uri("https://jsonplaceholder.typicode.com/")
    });

    [Fact]
    public async Task GetAsync_ReturnsAllTodos()
    {
        var todos = await service.GetAsync();

        Assert.Equal(200, todos.Count);
        var first = todos.First();
        Assert.Equal(1, first.Id);
        Assert.Equal(1, first.UserId);
        Assert.NotEmpty(first.Title);
    }

    [Fact]
    public async Task AddAsync_ReturnsTodoWithNewId()
    {
        var todo = new Todo { UserId = 1, Title = "Test todo", Completed = false };

        var created = await service.AddAsync(todo);

        Assert.Equal(201, created.Id);
        Assert.Equal("Test todo", created.Title);
        Assert.False(created.Completed);
    }

    [Fact]
    public async Task UpdateAsync_ReturnsUpdatedTodo()
    {
        var todo = new Todo { Id = 1, UserId = 1, Title = "Updated todo", Completed = true };

        var updated = await service.UpdateAsync(todo);

        Assert.Equal(1, updated.Id);
        Assert.Equal("Updated todo", updated.Title);
        Assert.True(updated.Completed);
    }

    [Fact]
    public async Task UpdateAsync_ThrowsForTodoThatDoesNotExist()
    {
        var todo = new Todo { Id = 9999, Title = "Nope" };

        await Assert.ThrowsAsync<HttpRequestException>(() => service.UpdateAsync(todo));
    }

    [Fact]
    public async Task DeleteAsync_ReturnsDeletedTodo()
    {
        var todo = new Todo { Id = 1 };

        var deleted = await service.DeleteAsync(todo);

        Assert.Equal(1, deleted.Id);
    }
}
