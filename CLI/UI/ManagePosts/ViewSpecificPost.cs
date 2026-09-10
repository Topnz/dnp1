using RepositoryContracts;
using Entities;
using CLI.UI.ManageComments;

namespace CLI.UI.ManagePosts;

public class ViewSpecificPost(IPostRepository postRepository, ICommentRepository commentRepository)
{
    public async Task OpenViewSpecificPost(Post post)
    {
        Console.WriteLine($"Title: {post.Title} Body: {post.Body} UserId: {post.UserId} Id: {post.Id}");

        List<Comment> comments = commentRepository.GetMany().Where(c => c.PostId == post.Id).ToList();
        
        if (comments.Count == 0)
        {
            Console.WriteLine("No comments on this post yet.");
        }
        else
        {
            Console.WriteLine("Comments:");
            for (int i = 0; i < comments.Count; i++)
            {
                Console.WriteLine($"- {comments[i].Body} (Id: {comments[i].Id}, UserId: {comments[i].UserId})");
            }
        }
        
        Console.WriteLine("Do you want to write a comment on this post? (y/n)");
        string? answer = Console.ReadLine();
        
        if (answer is not null && answer.Trim().ToLower() == "y")
        {
            var commentOnPostView = new CommentOnPostView(commentRepository);
            await commentOnPostView.OpenCommentOnPostView(post.Id);
        }
    }
}