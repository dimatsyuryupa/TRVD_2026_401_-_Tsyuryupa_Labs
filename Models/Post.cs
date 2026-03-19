using System.ComponentModel.DataAnnotations;

namespace EcoForumAPI.Models;

public class Post
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; }

    [Required]
    [MaxLength(5000)]
    public string Content { get; set; }

    public DateTime CreatedAt { get; set; }

    public int UserId { get; set; }

    public User Author { get; set; }

    public ICollection<Comment> Comments { get; set; }
}