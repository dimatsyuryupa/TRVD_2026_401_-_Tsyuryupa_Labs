using EcoForumAPI.DTO;
using EcoForumAPI.Models;
using EcoForumAPI.Repositories;

namespace EcoForumAPI.Services;

public class CommentService : ICommentService
{
    private readonly ICommentRepository _repository;

    public CommentService(ICommentRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<CommentDto>> GetComments()
    {
        var comments = await _repository.GetAllAsync();

        return comments.Select(c => new CommentDto
        {
            Id = c.Id,
            Content = c.Content,
            CreatedAt = c.CreatedAt,
            Author = c.Author?.Username ?? "Unknown",
            AuthorId = c.UserId,
            PostId = c.PostId
        });
    }

    public async Task<IEnumerable<CommentDto>> GetCommentsByPost(int postId)
    {
        var comments = await _repository.GetByPostIdAsync(postId);

        return comments.Select(c => new CommentDto
        {
            Id = c.Id,
            Content = c.Content,
            CreatedAt = c.CreatedAt,
            Author = c.Author?.Username ?? "Unknown",
            AuthorId = c.UserId,
            PostId = c.PostId
        });
    }

    public async Task<CommentDto?> GetComment(int id)
    {
        var comment = await _repository.GetByIdAsync(id);
        if (comment == null) return null;

        return new CommentDto
        {
            Id = comment.Id,
            Content = comment.Content,
            CreatedAt = comment.CreatedAt,
            Author = comment.Author?.Username ?? "Unknown",
            AuthorId = comment.UserId,
            PostId = comment.PostId
        };
    }

    public async Task<CommentDto> CreateComment(CreateCommentDto dto, int userId)
    {
        var comment = new Comment
        {
            Content = dto.Content,
            UserId = userId,
            PostId = dto.PostId,
            CreatedAt = DateTime.UtcNow
        };

        var createdComment = await _repository.AddAsync(comment);

        return new CommentDto
        {
            Id = createdComment.Id,
            Content = createdComment.Content,
            CreatedAt = createdComment.CreatedAt,
            Author = "User", // TODO: Load actual author
            AuthorId = createdComment.UserId,
            PostId = createdComment.PostId
        };
    }

    public async Task<bool> DeleteComment(int id)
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

    public async Task<CommentDto> UpdateComment(int id, UpdateCommentDto dto, int userId)
    {
        var comment = await _repository.GetByIdAsync(id);
        
        if (comment == null)
            throw new InvalidOperationException("Comment not found");

        if (comment.UserId != userId)
            throw new UnauthorizedAccessException("You can only edit your own comments");

        comment.Content = dto.Content;

        await _repository.UpdateAsync(comment);

        return new CommentDto
        {
            Id = comment.Id,
            Content = comment.Content,
            CreatedAt = comment.CreatedAt,
            Author = comment.Author?.Username ?? "Unknown",
            AuthorId = comment.UserId,
            PostId = comment.PostId
        };
    }
}
