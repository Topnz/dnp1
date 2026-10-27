using ApiContracts;
using BusinessLogic.Services;
using Entities;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class PostsController : ControllerBase
{
    private readonly IPostsService postsService;

    public PostsController(IPostsService postsService)
    {
        this.postsService = postsService;
    }

    [HttpPost]
    public async Task<IResult> AddPost([FromBody] CreatePostDto request)
    {
        Post created = await postsService.CreateAsync(request.Title, request.Body, request.UserId);
        return Results.Created($"/posts/{created.Id}", ToDto(created));
    }

    [HttpDelete("{id:int}")]
    public async Task<IResult> DeletePost([FromRoute] int id)
    {
        await postsService.DeleteAsync(id);
        return Results.NoContent();
    }

    [HttpPatch("{id:int}")]
    public async Task<IResult> UpdatePost([FromRoute] int id, [FromBody] UpdatePostDto request)
    {
        Post updated = await postsService.UpdateAsync(id, request.Title, request.Body);
        return Results.Ok(ToDto(updated));
    }

    [HttpGet("{id:int}")] //Single
    public async Task<IResult> GetPost([FromRoute] int id)
    {
        Post post = await postsService.GetSingleAsync(id);
        return Results.Ok(ToDto(post));
    }

    [HttpGet] //All
    public IResult GetPosts([FromQuery] int? userId, [FromQuery] string? title)
    {
        List<PostDto> result = postsService.GetMany(userId, title).Select(ToDto).ToList();
        return Results.Ok(result);
    }

    private static PostDto ToDto(Post post) => new()
    {
        Id = post.Id,
        Title = post.Title,
        Body = post.Body,
        UserId = post.UserId
    };
}
