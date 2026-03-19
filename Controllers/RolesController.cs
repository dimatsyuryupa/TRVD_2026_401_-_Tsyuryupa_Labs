using Microsoft.AspNetCore.Mvc;
using EcoForumAPI.Services;
using EcoForumAPI.DTO;
using EcoForumAPI.Attributes;
using EcoForumAPI.Enums;

namespace EcoForumAPI.Controllers;

[ApiController]
[Route("api/roles")]
public class RolesController : ControllerBase
{
    private readonly IRoleService _service;

    public RolesController(IRoleService service)
    {
        _service = service;
    }

    [HttpGet]
    [RequireRole(UserRole.Admin)]
    public async Task<IActionResult> GetRoles()
    {
        return Ok(await _service.GetRoles());
    }

    [HttpGet("{id}")]
    [RequireRole(UserRole.Admin)]
    public async Task<IActionResult> GetRole(int id)
    {
        var role = await _service.GetRole(id);
        if (role == null)
            return NotFound();

        return Ok(role);
    }

    [HttpPost]
    [RequireRole(UserRole.Admin)]
    public async Task<IActionResult> CreateRole([FromBody] CreateRoleDto dto)
    {
        var role = await _service.CreateRole(dto);
        return CreatedAtAction(nameof(GetRole), new { id = role.Id }, role);
    }

    [HttpDelete("{id}")]
    [RequireRole(UserRole.Admin)]
    public async Task<IActionResult> DeleteRole(int id)
    {
        var result = await _service.DeleteRole(id);
        if (!result)
            return NotFound();

        return NoContent();
    }
}
