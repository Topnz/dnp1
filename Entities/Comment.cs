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

    private Comment() { } // EFC: EF Core materializes entities through a parameterless constructor

    public int Id { get; set; }
    public required string Body { get; set; }
    public int PostId { get; set; } // EFC: foreign key to Post (found by naming convention: <Navigation>Id)
    public int UserId { get; set; } // EFC: foreign key to User (found by naming convention: <Navigation>Id)

    // EFC: navigation properties, a comment belongs to one post and one user
    public Post Post { get; private set; } = null!;
    public User User { get; private set; } = null!;
}
