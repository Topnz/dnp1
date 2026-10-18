namespace JsonPlaceholderClient;

public class HttpTodoService : ITodoService
{
    private readonly HttpClient client;

    public HttpTodoService(HttpClient client)
    {
        this.client = client;
    }

    public async Task<ICollection<Todo>> GetAsync()
    {
        return await client.GetAsJsonAsync<Todo>("/todos");
    }

    public async Task<Todo> AddAsync(Todo todo)
    {
        var response = await client.PostAsJsonAsync<Todo>("/todos", todo);
        return await response.ReadAsJsonAsync<Todo>();
    }

    public async Task<Todo> DeleteAsync(Todo todo)
    {
        var response = await client.DeleteAsync("/todos/" + todo.Id);
        response.EnsureSuccessStatusCode();
        return todo;
    }

    public async Task<Todo> UpdateAsync(Todo todo)
    {
        var response = await client.PutAsJsonAsync<Todo>("/todos/" + todo.Id, todo);
        return await response.ReadAsJsonAsync<Todo>();
    }
}