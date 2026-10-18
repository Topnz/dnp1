using System.Diagnostics.CodeAnalysis;

namespace Entities;

public class Comment
{
    [SetsRequiredMembers]
    public Comment(string body, int postId, int userId)
    {
        Body = body;
        PostId = postId;
        UserId = userId;
    }

    public int Id { get; set; }
    public required string Body { get; set; }
    public int PostId { get; set; }
    public int UserId { get; set; }
}
