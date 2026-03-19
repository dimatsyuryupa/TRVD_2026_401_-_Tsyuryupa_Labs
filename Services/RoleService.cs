using EcoForumAPI.DTO;
using EcoForumAPI.Models;
using EcoForumAPI.Repositories;

namespace EcoForumAPI.Services;

public class RoleService : IRoleService
{
    private readonly IRoleRepository _repository;

    public RoleService(IRoleRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<RoleDto>> GetRoles()
    {
        var roles = await _repository.GetAllAsync();

        return roles.Select(r => new RoleDto
        {
            Id = r.Id,
            Name = r.Name
        });
    }

    public async Task<RoleDto?> GetRole(int id)
    {
        var role = await _repository.GetByIdAsync(id);
        if (role == null) return null;

        return new RoleDto
        {
            Id = role.Id,
            Name = role.Name
        };
    }

    public async Task<RoleDto> CreateRole(CreateRoleDto dto)
    {
        var role = new Role
        {
            Name = dto.Name
        };

        var createdRole = await _repository.AddAsync(role);

        return new RoleDto
        {
            Id = createdRole.Id,
            Name = createdRole.Name
        };
    }

    public async Task<bool> DeleteRole(int id)
    {
        try
        {
            await _repository.DeleteAsync(id);
            return true;
        }
        catch
        {
            return false;
        }
    }
}
