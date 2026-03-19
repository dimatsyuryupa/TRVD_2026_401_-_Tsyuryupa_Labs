using EcoForumAPI.DTO;

namespace EcoForumAPI.Services;

public interface ICommentService
{
    Task<IEnumerable<CommentDto>> GetComments();
    Task<IEnumerable<CommentDto>> GetCommentsByPost(int postId);
    Task<CommentDto?> GetComment(int id);
    Task<CommentDto> CreateComment(CreateCommentDto dto, int userId);
    Task<CommentDto> UpdateComment(int id, UpdateCommentDto dto, int userId);
    Task<bool> DeleteComment(int id);
}
