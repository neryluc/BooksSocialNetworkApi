using BooksSocialNetworkApi.Models;
using Microsoft.AspNetCore.Mvc;
using BooksSocialNetworkApi.Controllers.DTOs;
using BooksSocialNetworkApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BooksSocialNetworkApi.Controllers;

[Route("/api/[controller]")]
[ApiController]
public class AuthorsController : ControllerBase
{
    private readonly BooksSocialNetworkContext _context;

    public AuthorsController(BooksSocialNetworkContext context)
    {
        _context = context;
    }

    [HttpPost]
    public ActionResult CreateAuthor(CreateAuthorDTO createAuthorDTO)
    {
        var author = new Author
        {
            Id = Guid.NewGuid(),
            Name = createAuthorDTO.Name
        };

        _context.Authors.Add(author);
        _context.SaveChanges();

        var response = new GetAuthorDTO
        {
            Id = author.Id,
            Name = author.Name
        };

        return CreatedAtAction(nameof(GetAuthorById), new { authorId = response.Id}, response);
    }

    [HttpGet]
    public ActionResult<IEnumerable<GetAuthorDTO>> GetAuthors()
    {
        return _context.Authors.Select(author =>
            new GetAuthorDTO
            {
                Id = author.Id,
                Name = author.Name
            }
        ).ToList();
    }

    [HttpGet("{authorId}")]
    public ActionResult<GetAuthorDTO> GetAuthorById(Guid authorId)
    {
        var author = _context.Authors.Find(authorId);

        if(author == null)
        {
            return NotFound();
        }

        var response = new GetAuthorDTO
        {
            Id = author.Id,
            Name = author.Name
        };

        return response;
    }

    [HttpGet("{authorId}/books")]
    public ActionResult<IEnumerable<AuthorBookDTO>> GetAuthorBooks(Guid authorId)
    {
        var author = _context.Authors.Include(a => a.Publications).FirstOrDefault(a => a.Id == authorId);

        if(author == null)
        {
            return NotFound("Author not found.");
        }

        var response = author.Publications.Select(publication => new AuthorBookDTO
        {
            Id = publication.Id,
            Summary = publication.Summary,
            Title = publication.Title
        }).ToList();

        return response;
    }

    [HttpPost("{authorId}/books/{bookId}")]
    public ActionResult<AuthorBookDTO> AddBookToAuthor(Guid authorId, Guid bookId)
    {
        var author = _context.Authors.Find(authorId);

        if(author == null)
        {
            return NotFound("Author not found.");
        }

        var book = _context.Books.Find(bookId);

        if(book == null)
        {
            return NotFound("Book not found.");
        }

        author.Publications.Add(book);
        book.AuthorId = author.Id;
        _context.SaveChanges();

        return Accepted();
    }
    
}