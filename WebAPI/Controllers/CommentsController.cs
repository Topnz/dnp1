using ApiContracts;
using BusinessLogic.Services;
using Entities;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class CommentsController : ControllerBase
{
    private readonly ICommentsService commentsService;

    public CommentsController(ICommentsService commentsService)
    {
        this.commentsService = commentsService;
    }

    [HttpPost]
    public async Task<IResult> AddComment([FromBody] CreateCommentDto request)
    {
        Comment created = await commentsService.CreateAsync(request.Body, request.PostId, request.UserId);
        return Results.Created($"/comments/{created.Id}", ToDto(created));
    }

    [HttpDelete("{id:int}")]
    public async Task<IResult> DeleteComment([FromRoute] int id)
    {
        await commentsService.DeleteAsync(id);
        return Results.NoContent();
    }

    [HttpPatch("{id:int}")]
    public async Task<IResult> UpdateComment([FromRoute] int id, [FromBody] UpdateCommentDto request)
    {
        Comment updated = await commentsService.UpdateAsync(id, request.Body);
        return Results.Ok(ToDto(updated));
    }

    [HttpGet("{id:int}")] //Single
    public async Task<IResult> GetComment([FromRoute] int id)
    {
        Comment comment = await commentsService.GetSingleAsync(id);
        return Results.Ok(ToDto(comment));
    }

    [HttpGet] //All
    public IResult GetComments([FromQuery] int? postId, [FromQuery] int? userId)
    {
        List<CommentDto> result = commentsService.GetMany(postId, userId).Select(ToDto).ToList();
        return Results.Ok(result);
    }

    private static CommentDto ToDto(Comment comment) => new()
    {
        Id = comment.Id,
        Body = comment.Body,
        PostId = comment.PostId,
        UserId = comment.UserId
    };
}
