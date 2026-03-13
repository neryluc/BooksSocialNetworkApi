using BooksSocialNetworkApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BooksSocialNetworkApi.Models;

public class BooksSocialNetworkContext : DbContext
{
    public BooksSocialNetworkContext(DbContextOptions<BooksSocialNetworkContext> options) : base(options)
    {
        
    }

    public DbSet<User> Users { get; set; } = null!;

    public DbSet<Author> Authors { get; set; } = null!;

    public DbSet<Book> Books { get; set; } = null!;

}