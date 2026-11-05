namespace Entities;

public class Post
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Body { get; set; }
    public int UserId { get; set; } // EFC: foreign key to User (found by naming convention: <Navigation>Id)

    // EFC: navigation properties, a post belongs to one user and has many comments
    public User User { get; private set; } = null!;
    public ICollection<Comment> Comments { get; private set; } = new List<Comment>();
}
