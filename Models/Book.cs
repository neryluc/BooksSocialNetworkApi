using BooksSocialNetworkApi.Models;

namespace BooksSocialNetworkApi.Models;

public class Book
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Summary { get; set; }
    public Guid AuthorId { get; set; }
    public Author Author { get; set; }
}