using System.ComponentModel.DataAnnotations;

namespace EcoForumAPI.DTO;

public class UpdateCommentDto
{
    [Required(ErrorMessage = "Content is required")]
    [MinLength(3, ErrorMessage = "Content must be at least 3 characters long")]
    [MaxLength(1000, ErrorMessage = "Content cannot exceed 1000 characters")]
    public string Content { get; set; }
}
