namespace Entities;

public class Post
{
    public int PostId { get; set; }
    public int WrittenBy { get; set; }
    public string Title { get; set; }
    public string Body { get; set; }

    public Post(int postId, int writtenBy, string title, string body)
    {
        PostId = postId;
        WrittenBy = writtenBy;
        Title = title;
        Body = body;
    }
}