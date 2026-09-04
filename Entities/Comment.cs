namespace Entities;

public class Comment
{
    public int CommentId { get; set; }
    public int PostId { get; set; }
    public int WrittenBy { get; set; } 
    public string Body { get; set; }

    public Comment(int commentId, int postId, int writtenBy, string body)
    {
        CommentId = commentId;
        PostId = postId;
        WrittenBy = writtenBy;
        Body = body;
    }
}