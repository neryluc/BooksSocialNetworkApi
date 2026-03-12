using Microsoft.AspNetCore.Mvc;
using BooksSocialNetworkApi.Models;
using BooksSocialNetworkApi.Controllers.DTOs;

namespace BooksSocialNetworkApi.Controllers;

[Route("/api/[controller]")]
[ApiController]
public class UserController : ControllerBase {

    private readonly BooksSocialNetworkContext _context;

    public UserController(BooksSocialNetworkContext context)
    {
        _context = context;
    }

    [HttpPost]
    public ActionResult<User> CreateUser(CreateUserDTO createUserDTO)
    {
        var newUser = new User
        {
            Id = Guid.NewGuid(),
            Name = createUserDTO.Name,
            Profile = createUserDTO.Profile,
            Email = createUserDTO.Email
        };

        _context.Users.Add(newUser);
        _context.SaveChanges();

        var response = new GetUserDTO
        {
            Id = newUser.Id,
            Name = newUser.Name,
            Email = newUser.Email,
            Profile = newUser.Profile
        };

        return CreatedAtAction(nameof(GetById), new { userId = newUser.Id}, response);
    }

    [HttpGet("{userId}")]
    public ActionResult<GetUserDTO> GetById(Guid userId)
    {
        var user = _context.Users.Find(userId);
        if(user == null)
        {
            return NotFound();
        }

        var response = new GetUserDTO
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Profile = user.Profile
        };

        return response;
    }

    [HttpGet]
    public ActionResult<IEnumerable<GetUserDTO>> GetAll()
    {
        return _context.Users.Select(user => new GetUserDTO
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Profile = user.Profile

        }).ToList();
    }

    [HttpGet("{userId}/favorites")]
    public ActionResult<IEnumerable<Book>> GetFavoritesBooks(Guid userId)
    {
        var user = _context.Users.Find(userId);

        if(user == null)
        {
            return NotFound("User not found.");
        }

        return user.FavoritesBooks;
    }

    [HttpPost("{userId}/books/favorites/{bookId}")]
    public ActionResult PostFavoriteBook(long userId, long bookId)
    {
        var user = _context.Users.Find(userId);

        if(user == null)
        {
            return NotFound("User not found.");
        }

        var book = _context.Books.Find(bookId);

        if(book == null)
        {
            return NotFound("Book not found.");
        }

        user.FavoritesBooks.Add(book);
        
        _context.SaveChanges();

        return Accepted();
    }
    
}