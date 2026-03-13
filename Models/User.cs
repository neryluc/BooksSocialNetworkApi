using BooksSocialNetworkApi.Models;

namespace BooksSocialNetworkApi.Models;

public class User
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Profile { get; set; }
    public string Email { get; set; }
    public List<User> Connections { get; set; } = new List<User>();
    public List<Book> FavoritesBooks { get; set; } = new List<Book>();
    public List<Author> FavoritesAuthors { get; set; } = new List<Author>();
}