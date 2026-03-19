using Microsoft.AspNetCore.Mvc;
using EcoForumAPI.Services;
using EcoForumAPI.DTO;
using Microsoft.AspNetCore.Authorization;
using ClaimTypes = System.Security.Claims.ClaimTypes;

namespace EcoForumAPI.Controllers;

[ApiController]
[Route("api/posts")]
public class PostsController : ControllerBase
{
    private readonly IPostService _service;

    public PostsController(IPostService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetPosts()
    {
        return Ok(await _service.GetPosts());
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetPost(int id)
    {
        var post = await _service.GetPost(id);
        if (post == null)
            return NotFound();

        return Ok(post);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> CreatePost([FromBody] CreatePostDto dto)
    {
        // Get UserId from JWT claims
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized("User not authenticated");
        }
        
        await _service.CreatePost(dto, userId);
        return StatusCode(201);
    }

    [HttpPut("{id}")]
    [Authorize]
    public async Task<IActionResult> UpdatePost(int id, [FromBody] UpdatePostDto dto)
    {
        // Get UserId from JWT claims
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized("User not authenticated");
        }
        
        try
        {
            var updatedPost = await _service.UpdatePost(id, dto, userId);
            return Ok(updatedPost);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Forbid(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> DeletePost(int id)
    {
        // Get UserId from JWT claims
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized("User not authenticated");
        }
        
        // Get user role to check if admin
        var roleClaim = User.FindFirst(ClaimTypes.Role)?.Value;
        var isAdmin = roleClaim == "Admin";
        
        // Check if user can delete this post
        var post = await _service.GetPost(id);
        if (post == null)
            return NotFound();
        
        try
        {
            await _service.DeletePost(id, userId, isAdmin);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Forbid(ex.Message);
        }
    }
}