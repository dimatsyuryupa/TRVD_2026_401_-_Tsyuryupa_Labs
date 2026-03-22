namespace EcoForumAPI.DTO;

public class CommentDto
{
    public int Id { get; set; }
    public string Content { get; set; }
    public DateTime CreatedAt { get; set; }
    public string Author { get; set; }
    public int AuthorId { get; set; }
    public int PostId { get; set; }
}

public class CreateCommentDto
{
    public string Content { get; set; }
    public int PostId { get; set; }
}

public class UpdateCommentDto
{
    public string Content { get; set; }
}
