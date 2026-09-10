using RepositoryContracts;
using Entities;

namespace CLI.UI.ManageComments;

public class CommentOnPostView(ICommentRepository commentRepository)
{
    public async Task OpenCommentOnPostView(int postId)
    {
        Console.WriteLine("Please write a comment for the post:");

        string? body = Console.ReadLine();
        
        if (body is null)
        {
            Console.WriteLine("No input received.");
            return;
        }
        
        Comment comment = new()
        {
            Body = body,
            PostId = postId
        };

        Comment createdComment = await commentRepository.AddAsync(comment);
        
        Console.WriteLine($"Comment: {createdComment.Body} Id: {createdComment.Id} UserId: {createdComment.UserId} PostId: {createdComment.PostId}");
    }
}