using EcoForumAPI.DTO;
using EcoForumAPI.Models;

namespace EcoForumAPI.Services;

public interface IUserService
{
    Task<IEnumerable<UserDto>> GetUsers();
    Task<UserDto?> GetUser(int id);
    Task<User?> GetUserEntity(int id);
    Task<UserDto> CreateUser(CreateUserDto dto);
    Task<UserDto> CreateUser(UserDto user, string password);
    Task<bool> DeleteUser(int id);
}
