using BooksSocialNetworkApi.Models;

namespace BooksSocialNetworkApi.Modes;

public class Author
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public List<Book> Publications { get; set; } = new List<Book>();
}