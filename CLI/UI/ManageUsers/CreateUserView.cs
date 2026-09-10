using Entities;
using RepositoryContracts;

namespace CLI.UI.ManageUsers;

public class CreateUserView(IUserRepository userRepository)
{
    public async Task OpenCreateUserView()
    {
        Console.WriteLine("Please write a username for the user:");

        string? username = Console.ReadLine();
        
        if (username is null)
        {
            Console.WriteLine("No input received.");
            return;
        }
        
        Console.WriteLine("Please write a password for the user");

        string? password = Console.ReadLine();
        if (password is null)
        {
            Console.WriteLine("No input received.");
            return;
        }

        User user = new()
        {
            Username = username,
            Password = password
        };

        User createdUser = await userRepository.AddAsync(user);
        
        Console.WriteLine($"Username: {createdUser.Username} Password: {createdUser.Password} Id: {createdUser.Id}");
    }
}