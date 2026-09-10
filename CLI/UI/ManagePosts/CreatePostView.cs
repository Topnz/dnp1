using RepositoryContracts;
using Entities;

namespace CLI.UI.ManagePosts;

public class CreatePostView(IPostRepository postRepository)
{
    public async Task OpenCreatePostView()
    {
        Console.WriteLine("Please write a post title for the post:");

        string? postTitle = Console.ReadLine();
        
        if (postTitle is null)
        {
            Console.WriteLine("No input received.");
            return;
        }
        
        Console.WriteLine("Please write a text for the post");

        string? body = Console.ReadLine();
        if (body is null)
        {
            Console.WriteLine("No input received.");
            return;
        }

        Post post = new()
        {
            Title = postTitle,
            Body = body
        };

        Post createdPost = await postRepository.AddAsync(post);
        
        Console.WriteLine($"Title: {createdPost.Title} Text: {createdPost.Body} Id: {createdPost.Id} UserId: {createdPost.UserId}");    
    }
}