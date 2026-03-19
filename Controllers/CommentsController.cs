using Microsoft.AspNetCore.Mvc;
using EcoForumAPI.Services;
using EcoForumAPI.DTO;
using EcoForumAPI.Attributes;
using EcoForumAPI.Enums;
using ClaimTypes = System.Security.Claims.ClaimTypes;

namespace EcoForumAPI.Controllers;

[ApiController]
[Route("api/comments")]
public class CommentsController : ControllerBase
{
    private readonly ICommentService _service;

    public CommentsController(ICommentService service)
    {
        _service = service;
    }

    [HttpGet]
    [RequireRole(UserRole.Guest, UserRole.User, UserRole.Admin)]
    public async Task<IActionResult> GetComments()
    {
        return Ok(await _service.GetComments());
    }

    [HttpGet("post/{postId}")]
    [RequireRole(UserRole.Guest, UserRole.User, UserRole.Admin)]
    public async Task<IActionResult> GetCommentsByPost(int postId)
    {
        return Ok(await _service.GetCommentsByPost(postId));
    }

    [HttpGet("{id}")]
    [RequireRole(UserRole.Guest, UserRole.User, UserRole.Admin)]
    public async Task<IActionResult> GetComment(int id)
    {
        var comment = await _service.GetComment(id);
        if (comment == null)
            return NotFound();

        return Ok(comment);
    }

    [HttpPost]
    [RequireRole(UserRole.User, UserRole.Admin)]
    public async Task<IActionResult> CreateComment([FromBody] CreateCommentDto dto)
    {
        // Get UserId from JWT claims
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized("User not authenticated");
        }
        
        var comment = await _service.CreateComment(dto, userId);
        return CreatedAtAction(nameof(GetComment), new { id = comment.Id }, comment);
    }

    [HttpPut("{id}")]
    [RequireRole(UserRole.User, UserRole.Admin)]
    public async Task<IActionResult> UpdateComment(int id, [FromBody] UpdateCommentDto dto)
    {
        // Get UserId from JWT claims
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized("User not authenticated");
        }
        
        try
        {
            var updatedComment = await _service.UpdateComment(id, dto, userId);
            return Ok(updatedComment);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Forbid(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    [RequireRole(UserRole.User, UserRole.Admin)]
    public async Task<IActionResult> DeleteComment(int id)
    {
        // Check if user can delete this comment
        var comment = await _service.GetComment(id);
        if (comment == null)
            return NotFound();

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized("User not authenticated");
        }
        
        // Admin can delete any comment, User can only delete their own
        if (comment.AuthorId != userId)
        {
            return Forbid("You can only delete your own comments");
        }
        
        var result = await _service.DeleteComment(id);
        if (!result)
            return NotFound();

        return NoContent();
    }
}
