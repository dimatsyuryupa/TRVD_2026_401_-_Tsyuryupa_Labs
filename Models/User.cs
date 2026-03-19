using System.ComponentModel.DataAnnotations;

namespace EcoForumAPI.Models;

public class User
{
    public int Id { get; set; }

    [Required]
    [MinLength(3)]
    [MaxLength(20)]
    [RegularExpression(@"^[a-zA-Z0-9_]+$")]
    public string Username { get; set; }

    [Required]
    [EmailAddress]
    [MaxLength(100)]
    public string Email { get; set; }

    [Required]
    [MinLength(8)]
    [MaxLength(100)]
    public string PasswordHash { get; set; }

    [Required]
    public int RoleId { get; set; }

    public Role Role { get; set; }

    public ICollection<Post> Posts { get; set; }

    public ICollection<Comment> Comments { get; set; }
}