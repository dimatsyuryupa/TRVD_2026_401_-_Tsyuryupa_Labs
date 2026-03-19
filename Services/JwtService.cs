using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EcoForumAPI.Services;

public interface IJwtService
{
    string GenerateToken(int userId, string username, string role);
    ClaimsPrincipal? ValidateToken(string token);
}

public class JwtService : IJwtService
{
    private readonly string _secretKey;
    private readonly string _issuer;
    private readonly string _audience;

    public JwtService(IConfiguration configuration)
    {
        _secretKey = "YourSecretKeyHere12345678901234567890"; // Явно вказуємо ключ
        _issuer = "EcoForumAPI";
        _audience = "EcoForumAPI";
        
        Console.WriteLine($"JwtService - SecretKey: {_secretKey}, Issuer: {_issuer}, Audience: {_audience}");
    }

    public string GenerateToken(int userId, string username, string role)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_secretKey);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new Claim(JwtRegisteredClaimNames.Name, username),
            new Claim(JwtRegisteredClaimNames.Email, $"{username}@ecoforum.com"),
            new Claim(ClaimTypes.Role, role),
            new Claim("nameid", userId.ToString()),
            new Claim("unique_name", username),
            new Claim("role", role)
        };

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddHours(24),
            Issuer = _issuer,
            Audience = _audience,
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }

    public ClaimsPrincipal? ValidateToken(string token)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_secretKey);

        try
        {
            Console.WriteLine($"=== JWT Validation ===");
            Console.WriteLine($"Token: {token.Substring(0, Math.Min(50, token.Length))}...");
            Console.WriteLine($"SecretKey: {_secretKey}");
            Console.WriteLine($"Issuer: {_issuer}");
            Console.WriteLine($"Audience: {_audience}");

            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = true,
                ValidIssuer = _issuer,
                ValidateAudience = true,
                ValidAudience = _audience,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };

            var principal = tokenHandler.ValidateToken(token, validationParameters, out SecurityToken validatedToken);
            Console.WriteLine("JWT validation successful");
            Console.WriteLine($"Claims: {string.Join(", ", principal.Claims.Select(c => $"{c.Type}={c.Value}"))}");
            return principal;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"JWT validation failed: {ex.Message}");
            Console.WriteLine($"Exception type: {ex.GetType().Name}");
            return null;
        }
    }
}
