using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using EcoForumAPI.Services;
using EcoForumAPI.DTO;
using EcoForumAPI.Enums;
using ClaimTypes = System.Security.Claims.ClaimTypes;

namespace EcoForumAPI.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly IJwtService _jwtService;

    public AuthController(IUserService userService, IJwtService jwtService)
    {
        _userService = userService;
        _jwtService = jwtService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] CreateUserDto dto)
    {
        try
        {
            // Check if username already exists
            var existingUsers = await _userService.GetUsers();
            if (existingUsers.Any(u => u.Username.Equals(dto.Username, StringComparison.OrdinalIgnoreCase)))
            {
                return BadRequest(new { message = "Username already exists" });
            }

            // Check if email already exists
            if (existingUsers.Any(u => u.Email.Equals(dto.Email, StringComparison.OrdinalIgnoreCase)))
            {
                return BadRequest(new { message = "Email already exists" });
            }

            // Create new user with default role "User"
            var user = new UserDto
            {
                Username = dto.Username,
                Email = dto.Email,
                Role = "User"
            };

            var createdUser = await _userService.CreateUser(user, dto.Password);
            
            return Ok(new { 
                message = "Registration successful",
                user = createdUser
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var users = await _userService.GetUsers();
        var user = users.FirstOrDefault(u => u.Username.Equals(dto.Username, StringComparison.OrdinalIgnoreCase));
        
        if (user == null)
        {
            return Unauthorized(new { message = "Invalid username or password" });
        }

        // Get the actual user entity from repository to access PasswordHash
        var userEntity = await _userService.GetUserEntity(user.Id);
        if (userEntity == null)
        {
            return Unauthorized(new { message = "Invalid username or password" });
        }

        if (!PasswordService.VerifyPassword(dto.Password, userEntity.PasswordHash))
        {
            return Unauthorized(new { message = "Invalid username or password" });
        }

        // Set session based on user role
        var userRole = user.Role == "Admin" ? UserRole.Admin : UserRole.User;
        
        // Generate JWT token
        var token = _jwtService.GenerateToken(user.Id, user.Username, user.Role);
        
        return Ok(new { 
            message = "Login successful",
            token = token,
            user = user,
            role = userRole
        });
    }

    [HttpPost("logout")]
    public IActionResult Logout()
    {
        return Ok(new { message = "Logout successful" });
    }

    [HttpGet("current-user")]
    public IActionResult GetCurrentUser()
    {
        Console.WriteLine("=== GetCurrentUser Debug ===");
        Console.WriteLine($"IsAuthenticated: {User.Identity?.IsAuthenticated}");
        
        // Log all claims
        if (User.Identity?.IsAuthenticated == true)
        {
            Console.WriteLine("All claims:");
            foreach (var claim in User.Claims)
            {
                Console.WriteLine($"  {claim.Type}: {claim.Value}");
            }
        }
        
        if (User.Identity?.IsAuthenticated != true)
        {
            Console.WriteLine("User is not authenticated");
            return Ok(new { 
                role = UserRole.Guest,
                userId = (int?)null
            });
        }

        // Try multiple claim types for userId
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                          ?? User.FindFirst("nameid")?.Value
                          ?? User.FindFirst("sub")?.Value;
                          
        // Try multiple claim types for role
        var roleClaim = User.FindFirst(ClaimTypes.Role)?.Value 
                       ?? User.FindFirst("role")?.Value;

        Console.WriteLine($"UserId claim: {userIdClaim}");
        Console.WriteLine($"Role claim: {roleClaim}");

        // Parse role - handle array format
        string? roleValue = null;
        if (!string.IsNullOrEmpty(roleClaim))
        {
            // Check if role is in array format: ["Admin","Admin"]
            if (roleClaim.StartsWith("[") && roleClaim.EndsWith("]"))
            {
                roleClaim = roleClaim.Trim('[', ']');
                var roles = roleClaim.Split(',', StringSplitOptions.RemoveEmptyEntries);
                if (roles.Length > 0)
                {
                    roleValue = roles[0].Trim('"');
                }
            }
            else
            {
                roleValue = roleClaim;
            }
        }

        Console.WriteLine($"Parsed role: {roleValue}");

        if (int.TryParse(userIdClaim, out var userId) && 
            !string.IsNullOrEmpty(roleValue) && 
            Enum.TryParse<UserRole>(roleValue, out var role))
        {
            Console.WriteLine($"Successfully parsed - userId: {userId}, role: {role}");
            return Ok(new { 
                role = role,
                userId = userId
            });
        }

        Console.WriteLine($"Failed to parse - userId: {userIdClaim}, role: {roleValue}");
        Console.WriteLine($"UserId parse result: {int.TryParse(userIdClaim, out _)}");
        Console.WriteLine($"RoleValue is null: {string.IsNullOrEmpty(roleValue)}");
        if (!string.IsNullOrEmpty(roleValue))
        {
            Console.WriteLine($"Role enum parse result: {Enum.TryParse<UserRole>(roleValue, out _)}");
        }
        
        return Ok(new { 
            role = UserRole.Guest,
            userId = (int?)null
        });
    }

    [HttpGet("debug/users")]
    public async Task<IActionResult> DebugUsers()
    {
        try
        {
            var users = await _userService.GetUsers();
            return Ok(new { 
                message = $"Found {users.Count()} users",
                users = users.Select(u => new { u.Id, u.Username, u.Role })
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message, stackTrace = ex.StackTrace });
        }
    }

    [HttpPost("debug/test-password")]
    public async Task<IActionResult> TestPassword([FromBody] TestPasswordDto dto)
    {
        try
        {
            var users = await _userService.GetUsers();
            var user = users.FirstOrDefault(u => u.Username.Equals(dto.Username, StringComparison.OrdinalIgnoreCase));
            
            if (user == null)
            {
                return Ok(new { message = "User not found" });
            }

            var userEntity = await _userService.GetUserEntity(user.Id);
            if (userEntity == null)
            {
                return Ok(new { message = "User entity not found" });
            }

            bool isValid = PasswordService.VerifyPassword(dto.Password, userEntity.PasswordHash);
            
            return Ok(new { 
                message = $"Password validation result: {isValid}",
                username = user.Username,
                storedHash = userEntity.PasswordHash.Substring(0, Math.Min(20, userEntity.PasswordHash.Length)) + "..."
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message, stackTrace = ex.StackTrace });
        }
    }

    [HttpGet("test")]
    public IActionResult TestEndpoint()
    {
        return Ok(new { 
            message = "API is working!",
            timestamp = DateTime.Now,
            isAuthenticated = User.Identity?.IsAuthenticated ?? false,
            user = User.Identity?.IsAuthenticated == true ? new {
                userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value,
                username = User.FindFirst(ClaimTypes.Name)?.Value,
                role = User.FindFirst(ClaimTypes.Role)?.Value
            } : null
        });
    }
}

public class LoginDto
{
    public string Username { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
}

public class TestPasswordDto
{
    public string Username { get; set; }
    public string Password { get; set; }
}
