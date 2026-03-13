using BooksSocialNetworkApi.Models;

namespace BooksSocialNetworkApi.Models;

public class Author
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public List<Book> Publications { get; set; } = new List<Book>();
}