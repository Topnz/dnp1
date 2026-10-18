namespace JsonPlaceholderClient;

public class HttpPostService : IPostService
{
    private readonly HttpClient client;

    public HttpPostService(HttpClient client)
    {
        this.client = client;
    }

    public async Task<ICollection<Post>> GetAsync()
    {
        return await client.GetAsJsonAsync<Post>("/posts");
    }

    public async Task<Post> AddAsync(Post post)
    {
        var response = await client.PostAsJsonAsync<Post>("/posts", post);
        return await response.ReadAsJsonAsync<Post>();
    }

    public async Task<Post> DeleteAsync(Post post)
    {
        var response = await client.DeleteAsync("/posts/" + post.Id);
        response.EnsureSuccessStatusCode();
        return post;
    }

    public async Task<Post> UpdateAsync(Post post)
    {
        var response = await client.PutAsJsonAsync<Post>("/posts/" + post.Id, post);
        return await response.ReadAsJsonAsync<Post>();
    }
}