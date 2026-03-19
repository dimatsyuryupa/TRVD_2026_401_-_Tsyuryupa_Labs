using EcoForumAPI.DTO;
using EcoForumAPI.Models;
using EcoForumAPI.Repositories;

namespace EcoForumAPI.Services;

public class PostService : IPostService
{
    private readonly IPostRepository _repository;

    public PostService(IPostRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<PostDto>> GetPosts()
    {
        var posts = await _repository.GetAllAsync();
        return posts.Select(p => new PostDto
        {
            Id = p.Id,
            Title = p.Title,
            Content = p.Content,
            Author = p.Author?.Username ?? "Unknown",
            AuthorId = p.UserId
        });
    }

    public async Task<PostDto?> GetPost(int id)
    {
        var post = await _repository.GetByIdAsync(id);
        if (post == null) return null;
        return new PostDto
        {
            Id = post.Id,
            Title = post.Title,
            Content = post.Content,
            Author = post.Author?.Username ?? "Unknown",
            AuthorId = post.UserId
        };
    }

    public async Task CreatePost(CreatePostDto dto, int userId)
    {
        var post = new Post
        {
            Title = dto.Title,
            Content = dto.Content,
            UserId = userId,
            CreatedAt = DateTime.UtcNow
        };
        await _repository.AddAsync(post);
    }

    public async Task DeletePost(int id, int userId, bool isAdmin)
    {
        var post = await _repository.GetByIdAsync(id);
        if (post == null)
            throw new KeyNotFoundException("Post not found");
        
        if (!isAdmin && post.UserId != userId)
            throw new UnauthorizedAccessException("You can only delete your own posts");
        
        await _repository.DeleteAsync(id);
    }

    public async Task<PostDto> UpdatePost(int id, UpdatePostDto dto, int userId)
    {
        var post = await _repository.GetByIdAsync(id);
        if (post == null)
            throw new InvalidOperationException("Post not found");
        if (post.UserId != userId)
            throw new UnauthorizedAccessException("You can only edit your own posts");
        post.Title = dto.Title;
        post.Content = dto.Content;
        await _repository.UpdateAsync(post);
        return new PostDto
        {
            Id = post.Id,
            Title = post.Title,
            Content = post.Content,
            Author = post.Author?.Username ?? "Unknown",
            AuthorId = post.UserId
        };
    }
}