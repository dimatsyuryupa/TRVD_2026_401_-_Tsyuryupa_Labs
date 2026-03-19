using EcoForumAPI.DTO;

namespace EcoForumAPI.Services;

public interface IRoleService
{
    Task<IEnumerable<RoleDto>> GetRoles();
    Task<RoleDto?> GetRole(int id);
    Task<RoleDto> CreateRole(CreateRoleDto dto);
    Task<bool> DeleteRole(int id);
}
