using BooksSocialNetworkApi.Exceptions;
using BooksSocialNetworkApi.Models;
using BooksSocialNetworkApi.Services.Input;
using BooksSocialNetworkApi.Services.Output;
using Microsoft.EntityFrameworkCore;

namespace BooksSocialNetworkApi.Services;

public class UserService
{
    private readonly BooksSocialNetworkContext _context;

    public UserService(BooksSocialNetworkContext context)
    {
        _context = context;
    }

    public CreateUserResponse CreateUser(CreateUserInput createUserInput)
    {
        var newUser = new User
        {
            Id = Guid.NewGuid(),
            Name = createUserInput.Name,
            Email = createUserInput.Email,
            Profile = createUserInput.Profile
        };

        _context.Users.Add(newUser);
        _context.SaveChanges();

        return new CreateUserResponse
        {
            Id = newUser.Id,
            Name = newUser.Name,
            Email = newUser.Email,
            Profile = newUser.Profile
        };
    }

    public GetUserResponse GetUser(Guid userId)
    {
        var user = _context.Users.Find(userId);

        if(user == null)
        {
            throw new EntityNotFoundException("User not found.");
        }

        var response = new GetUserResponse
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Profile = user.Profile
        };

        return response;
    }

    public IEnumerable<GetUserResponse> GetAllUsers()
    {
        return _context.Users.Select(user => new GetUserResponse
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Profile = user.Profile
        }).ToList();
    }

    public IEnumerable<GetUserBooksResponse> GetUserBooks(Guid userId)
    {
        var user = _context.Users
            .Include(user => user.FavoritesBooks)
            .FirstOrDefault(user => user.Id == userId);

        if(user == null)
        {
            throw new EntityNotFoundException("User not found.");
        }

        return user.FavoritesBooks.Select(favoriteBook => new GetUserBooksResponse
        {
            Id = favoriteBook.Id,
            Title = favoriteBook.Title,
            Summary = favoriteBook.Summary
        });
    }

    public IEnumerable<GetUserBooksResponse> AddBookToFavorites(Guid userId, Guid bookId)
    {
        var user = _context.Users
            .Include(user => user.FavoritesBooks)
            .FirstOrDefault(user => user.Id == userId);

        if(user == null)
        {
            throw new EntityNotFoundException("User not found.");
        }

        var book = _context.Books.FirstOrDefault(book => book.Id == bookId);

        if(book == null)
        {
            throw new EntityNotFoundException("Book not found.");
        }

        user.FavoritesBooks.Add(book);
        
        _context.SaveChanges();

        return user.FavoritesBooks.Select(favoriteBook => new GetUserBooksResponse
        {
            Id = favoriteBook.Id,
            Title = favoriteBook.Title,
            Summary = favoriteBook.Summary
        });
    }
}