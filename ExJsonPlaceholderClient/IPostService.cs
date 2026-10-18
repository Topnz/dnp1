namespace JsonPlaceholderClient;

public interface IPostService
{
    Task<ICollection<Post>> GetAsync();
    Task<Post> AddAsync(Post post);
    Task<Post> DeleteAsync(Post post);
    Task<Post> UpdateAsync(Post post);
}