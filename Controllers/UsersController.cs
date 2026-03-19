using Microsoft.AspNetCore.Mvc;
using EcoForumAPI.Services;
using EcoForumAPI.DTO;
using EcoForumAPI.Attributes;
using EcoForumAPI.Enums;

namespace EcoForumAPI.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly IUserService _service;

    public UsersController(IUserService service)
    {
        _service = service;
    }

    [HttpGet]
    [RequireRole(UserRole.Admin)]
    public async Task<IActionResult> GetUsers()
    {
        return Ok(await _service.GetUsers());
    }

    [HttpGet("{id}")]
    [RequireRole(UserRole.Admin)]
    public async Task<IActionResult> GetUser(int id)
    {
        var user = await _service.GetUser(id);
        if (user == null)
            return NotFound();

        return Ok(user);
    }

    [HttpPost("register")]
    [RequireRole(UserRole.Guest, UserRole.User, UserRole.Admin)]
    public async Task<IActionResult> Register([FromBody] CreateUserDto dto)
    {
        var user = await _service.CreateUser(dto);
        return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
    }

    [HttpDelete("{id}")]
    [RequireRole(UserRole.Admin)]
    public async Task<IActionResult> DeleteUser(int id)
    {
        var result = await _service.DeleteUser(id);
        if (!result)
            return NotFound();

        return NoContent();
    }

    [HttpGet("profile")]
    [RequireRole(UserRole.User, UserRole.Admin)]
    public async Task<IActionResult> GetProfile()
    {
        var currentUserId = HttpContext.Session.GetInt32("UserId");
        if (currentUserId == null)
            return Unauthorized();

        var user = await _service.GetUser(currentUserId.Value);
        if (user == null)
            return NotFound();

        return Ok(user);
    }
}
