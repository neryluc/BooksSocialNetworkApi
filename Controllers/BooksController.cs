using BooksSocialNetworkApi.Controllers.DTOs;
using BooksSocialNetworkApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace BooksSocialNetworkApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BooksController : ControllerBase
{
    private readonly BooksSocialNetworkContext _context;

    public BooksController(BooksSocialNetworkContext context)
    {
        _context = context;
    }

    [HttpPost]
    public ActionResult CreateBook(CreateBookDTO createBookDTO)
    {
        var book = new Book
        {
            Id = Guid.NewGuid(),
            Summary = createBookDTO.Summary,
            Title = createBookDTO.Title
        };

        _context.Books.Add(book);
        _context.SaveChanges();

        var response = new GetBookDTO
        {
            Id = book.Id,
            Summary = book.Summary,
            Title = book.Title
        };

        return CreatedAtAction(nameof(GetBookById), new { bookId = response.Id}, response);
    }

    [HttpGet("{bookId}")]
    public ActionResult<GetBookDTO> GetBookById(Guid bookId)
    {
        var book = _context.Books.Find(bookId);

        if(book == null)
        {
            return NotFound("Book not found.");
        }

        return new GetBookDTO
        {
            Id = book.Id,
            Summary = book.Summary,
            Title = book.Title
        };
    }
}