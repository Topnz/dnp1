using ApiContracts;
using BusinessLogic.Services;
using Entities;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUsersService usersService;

    public UsersController(IUsersService usersService)
    {
        this.usersService = usersService;
    }

    [HttpPost]
    public async Task<IResult> AddUser([FromBody] CreateUserDto request)
    {
        User created = await usersService.CreateAsync(request.Username, request.Password);
        return Results.Created($"/users/{created.Id}", ToDto(created));
    }

    [HttpDelete("{id:int}")]
    public async Task<IResult> DeleteUser([FromRoute] int id)
    {
        await usersService.DeleteAsync(id);
        return Results.NoContent();
    }

    [HttpPatch("{id:int}")]
    public async Task<IResult> UpdateUser([FromRoute] int id, [FromBody] UpdateUserDto request)
    {
        User updated = await usersService.UpdateAsync(id, request.Username, request.Password);
        return Results.Ok(ToDto(updated));
    }

    [HttpGet("{id:int}")] //Single
    public async Task<IResult> GetUser([FromRoute] int id)
    {
        User user = await usersService.GetSingleAsync(id);
        return Results.Ok(ToDto(user));
    }

    [HttpGet] //All
    public IResult GetUsers([FromQuery] string? username)
    {
        List<UserDto> result = usersService.GetMany(username).Select(ToDto).ToList();
        return Results.Ok(result);
    }

    private static UserDto ToDto(User user) => new()
    {
        Id = user.Id,
        Username = user.Username
    };
}
