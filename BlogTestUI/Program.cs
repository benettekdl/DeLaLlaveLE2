using BlogDataLibrary.Data;
using BlogDataLibrary.Database;
using BlogDataLibrary.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

class Program
{
    static async Task Main(string[] args)
    {
        var config = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json")
            .Build();

        var services = new ServiceCollection()
            .AddSingleton<IConfiguration>(config)
            .AddScoped<ISqlDataAccess, SqlDataAccess>()
            .AddScoped<SqlData>()
            .BuildServiceProvider();

        var db = services.GetRequiredService<SqlData>();

        bool running = true;

        while (running)
        {
            Console.WriteLine("\nChoose an option:");
            Console.WriteLine("1. Register");
            Console.WriteLine("2. Login");
            Console.WriteLine("3. Exit");
            Console.WriteLine("4. Add Post");
            Console.WriteLine("5. List All Posts");
            Console.WriteLine("6. Show Post Details");
            Console.Write("Enter choice: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Enter new username: ");
                    string newUserName = Console.ReadLine();

                    Console.Write("Enter first name: ");
                    string firstName = Console.ReadLine();

                    Console.Write("Enter last name: ");
                    string lastName = Console.ReadLine();

                    Console.Write("Enter new password: ");
                    string newPassword = Console.ReadLine();

                    var newUser = new UserModel
                    {
                        UserName = newUserName,
                        FirstName = firstName,
                        LastName = lastName,
                        Password = newPassword
                    };

                    await db.Register(newUser);
                    Console.WriteLine("User registered successfully!");
                    break;

                case "2":
                    Console.Write("Username: ");
                    string username = Console.ReadLine();

                    Console.Write("Password: ");
                    string password = Console.ReadLine();

                    var user = await db.Authenticate(username, password);

                    if (user != null)
                    {
                        Console.WriteLine($"Welcome {user.FirstName} {user.LastName}!");
                    }
                    else
                    {
                        Console.WriteLine("Invalid login.");
                    }
                    break;

                case "3":
                    running = false;
                    break;

                case "4":
                    Console.Write("UserId: ");
                    if (!int.TryParse(Console.ReadLine(), out int userId))
                    {
                        Console.WriteLine("Invalid UserId. Please enter a number.");
                        break;
                    }


                    Console.Write("Title: ");
                    string title = Console.ReadLine();

                    Console.Write("Content: ");
                    string content = Console.ReadLine();

                    var newPost = new PostModel
                    {
                        UserId = userId,
                        Title = title,
                        Content = content
                    };

                    await db.AddPost(newPost);
                    Console.WriteLine("Post added successfully!");
                    break;

                case "5":
                    var posts = await db.GetAllPosts();
                    foreach (var post in posts)
                    {
                        Console.WriteLine($"{post.Id}: {post.Title} by {post.UserName} on {post.DateCreated}");

                        string preview = !string.IsNullOrEmpty(post.Content)
                            ? (post.Content.Length > 20 ? post.Content.Substring(0, 20) + "..." : post.Content)
                            : "[No content]";

                        Console.WriteLine($"{preview}");
                        Console.WriteLine();
                    }
                    break;

                case "6":
                    Console.Write("Enter post ID: ");
                    int postId = int.Parse(Console.ReadLine());

                    var postDetails = await db.GetPostById(postId);
                    if (postDetails != null)
                    {
                        Console.WriteLine($"Title: {postDetails.Title}");
                        Console.WriteLine($"By UserId: {postDetails.UserId}");
                        Console.WriteLine($"Date: {postDetails.DateCreated}");
                        Console.WriteLine($"Content:\n{postDetails.Content}");
                    }
                    else
                    {
                        Console.WriteLine("Post not found.");
                    }
                    break;


                default:
                    Console.WriteLine("Invalid choice, try again.");
                    break;
            }
        }
    }
}
