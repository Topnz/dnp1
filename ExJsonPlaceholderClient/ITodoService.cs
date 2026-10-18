namespace JsonPlaceholderClient;

public interface ITodoService
{

    Task<ICollection<Todo>> GetAsync();
    Task<Todo> AddAsync(Todo todo);
    Task<Todo> DeleteAsync(Todo todo);
    Task<Todo> UpdateAsync(Todo todo);
}