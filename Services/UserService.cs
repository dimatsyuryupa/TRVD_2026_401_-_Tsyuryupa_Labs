using EcoForumAPI.DTO;
using EcoForumAPI.Models;
using EcoForumAPI.Repositories;

namespace EcoForumAPI.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _repository;
    private readonly IRoleRepository _roleRepository;

    public UserService(IUserRepository repository, IRoleRepository roleRepository)
    {
        _repository = repository;
        _roleRepository = roleRepository;
    }

    public async Task<IEnumerable<UserDto>> GetUsers()
    {
        var users = await _repository.GetAllAsync();

        return users.Select(u => new UserDto
        {
            Id = u.Id,
            Username = u.Username,
            Email = u.Email,
            Role = u.Role?.Name ?? "No Role"
        });
    }

    public async Task<UserDto?> GetUser(int id)
    {
        var user = await _repository.GetByIdAsync(id);
        if (user == null) return null;

        return new UserDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            Role = user.Role?.Name ?? "No Role"
        };
    }

    public async Task<UserDto> CreateUser(CreateUserDto dto)
    {
        // Check if username already exists
        var existingUsers = await _repository.GetAllAsync();
        if (existingUsers.Any(u => u.Username.Equals(dto.Username, StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException("Username already exists");
        }

        // Check if email already exists
        if (existingUsers.Any(u => u.Email.Equals(dto.Email, StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException("Email already exists");
        }

        var user = new User
        {
            Username = dto.Username,
            Email = dto.Email,
            PasswordHash = PasswordService.HashPassword(dto.Password),
            RoleId = dto.RoleId ?? 1 // Default to User role if not specified
        };

        var createdUser = await _repository.AddAsync(user);

        // Load the role for the created user
        var userWithRole = await _repository.GetByIdAsync(createdUser.Id);

        return new UserDto
        {
            Id = createdUser.Id,
            Username = createdUser.Username,
            Email = createdUser.Email,
            Role = userWithRole?.Role?.Name ?? "User"
        };
    }

    public async Task<User?> GetUserEntity(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<UserDto> CreateUser(UserDto user, string password)
    {
        // Check if username already exists
        var existingUsers = await _repository.GetAllAsync();
        if (existingUsers.Any(u => u.Username.Equals(user.Username, StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException("Username already exists");
        }

        // Check if email already exists
        if (existingUsers.Any(u => u.Email.Equals(user.Email, StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException("Email already exists");
        }

        // Find the role by name using RoleRepository
        var allRoles = await _roleRepository.GetAllAsync();
        var userRole = allRoles.FirstOrDefault(r => r.Name == "User");
        
        if (userRole == null)
        {
            throw new InvalidOperationException("User role not found in database");
        }

        var newUser = new User
        {
            Username = user.Username,
            Email = user.Email,
            PasswordHash = PasswordService.HashPassword(password),
            RoleId = userRole.Id // Use the actual User role ID
        };

        var createdUser = await _repository.AddAsync(newUser);

        // Load the role for the created user
        var userWithRole = await _repository.GetByIdAsync(createdUser.Id);

        return new UserDto
        {
            Id = createdUser.Id,
            Username = createdUser.Username,
            Email = createdUser.Email,
            Role = userWithRole?.Role?.Name ?? "User"
        };
    }

    public async Task<bool> DeleteUser(int id)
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
