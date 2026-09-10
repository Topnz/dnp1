using CLI.UI.ManagePosts;
using CLI.UI.ManageUsers;
using CLI.UI.ManageComments;
using RepositoryContracts;

namespace CLI.UI;

public class CliApp
{
    public IUserRepository UserRepository;
    public ICommentRepository CommentRepository;
    public IPostRepository PostRepository;
    public bool running = true;
    
    
    //Views Variables
    private CreateUserView _createUserView;
    private CreatePostView _createPostView;
    private ViewPostsView _viewPostsView;
    
    public CliApp(IUserRepository userRepository,
        ICommentRepository commentRepository, IPostRepository postRepository)
    {
        this.UserRepository = userRepository;
        this.CommentRepository = commentRepository;
        this.PostRepository = postRepository;
        
        
        //Views Objects initialisation
        _createUserView = new CreateUserView(UserRepository);
        _createPostView = new CreatePostView(PostRepository);
        _viewPostsView = new ViewPostsView(PostRepository, CommentRepository);
    }

    public async Task StartAsync()
    {
        while (running)
        {
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine("");
            }
            Console.WriteLine("==========================================================");
            Console.WriteLine("Welcome to the forum!");
            Console.WriteLine(
                "Please write want you want to do, you can choose between the following:");
            Console.WriteLine("Create new user (createuser)");
            Console.WriteLine("Create new post (createpost)");
            Console.WriteLine("View posts overview (viewposts)");
            Console.WriteLine("Write quit to quit the program!");
            Console.WriteLine("==========================================================");
            
            string userInput = Console.ReadLine();

            switch (userInput)
            {
                case "createuser":
                    await _createUserView.OpenCreateUserView();
                    break;
                case "createpost":
                    await _createPostView.OpenCreatePostView();
                    break;
                case "viewposts":
                    await _viewPostsView.OpenViewPostsView();
                    break;
                case "quit":
                    return;
                default:
                    Console.WriteLine("Write something");
                    break;
            }
        }
    }
}