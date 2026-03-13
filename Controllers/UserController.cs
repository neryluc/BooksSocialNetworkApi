using Microsoft.AspNetCore.Mvc;
using BooksSocialNetworkApi.Models;
using BooksSocialNetworkApi.Controllers.DTOs;
using BooksSocialNetworkApi.Services;
using BooksSocialNetworkApi.Services.Input;
using BooksSocialNetworkApi.Services.Output;

namespace BooksSocialNetworkApi.Controllers;

[Route("/api/[controller]")]
[ApiController]
public class UserController : ControllerBase {

    private readonly UserService _userService;

    public UserController(UserService userService)
    {
        _userService = userService;
    }

    [HttpPost]
    public ActionResult<User> CreateUser(CreateUserDTO createUserDTO)
    {

        var createUserResponse = _userService.CreateUser(new CreateUserInput
        {
            Name = createUserDTO.Name,
            Profile = createUserDTO.Profile,
            Email = createUserDTO.Email
        });

        var response = new GetUserDTO
        {
            Id = createUserResponse.Id,
            Name = createUserResponse.Name,
            Email = createUserResponse.Email,
            Profile = createUserResponse.Profile
        };

        return CreatedAtAction(nameof(GetById), new { userId = response.Id}, response);
    }

    [HttpGet("{userId}")]
    public ActionResult<GetUserDTO> GetById(Guid userId)
    {
        var user = _userService.GetUser(userId);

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
        return _userService.GetAllUsers().Select(user => new GetUserDTO
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Profile = user.Profile

        }).ToList();
    }

    [HttpGet("{userId}/favorites")]
    public ActionResult<IEnumerable<GetUserBooksResponse>> GetFavoritesBooks(Guid userId)
    {
        return Ok(_userService.GetUserBooks(userId));
    }

    [HttpPost("{userId}/books/favorites/{bookId}")]
    public ActionResult<IEnumerable<GetUserBooksResponse>> PostFavoriteBook(Guid userId, Guid bookId)
    {
        var response = _userService.AddBookToFavorites(userId, bookId);

        return Accepted(response);
    }
    
}