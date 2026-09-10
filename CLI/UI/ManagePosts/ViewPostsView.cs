using RepositoryContracts;
using Entities;

namespace CLI.UI.ManagePosts;

public class ViewPostsView(IPostRepository postRepository, ICommentRepository commentRepository)
{
    private readonly ViewSpecificPost _viewSpecificPost = new(postRepository, commentRepository);

    public async Task OpenViewPostsView()
    {
        var posts = postRepository.GetMany().ToList();

        for (int i = 0; i < posts.Count; i++)
        {
            Console.WriteLine($"Id: {posts[i].Id} - Title: {posts[i].Title}");
        }

        Console.WriteLine("Please write the ID of the post you want to see:");

        string? inputIndex = Console.ReadLine();

        if (inputIndex is null || !int.TryParse(inputIndex, out int id))
        {
            Console.WriteLine("Invalid input.");
            return;
        }

        Post post = await postRepository.GetSingleAsync(id);
        await _viewSpecificPost.OpenViewSpecificPost(post);
    }
}