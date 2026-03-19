using System.ComponentModel.DataAnnotations;

namespace EcoForumAPI.Models;

public class Comment
{
    public int Id { get; set; }

    [Required]
    [MaxLength(2000)]
    public string Content { get; set; }

    public DateTime CreatedAt { get; set; }

    public int UserId { get; set; }

    public User Author { get; set; }

    public int PostId { get; set; }

    public Post Post { get; set; }
}