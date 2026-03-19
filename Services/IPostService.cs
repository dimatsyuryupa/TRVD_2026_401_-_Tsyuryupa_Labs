using EcoForumAPI.DTO;

namespace EcoForumAPI.Services;

public interface IPostService
{
    Task<IEnumerable<PostDto>> GetPosts();

    Task<PostDto?> GetPost(int id);

    Task CreatePost(CreatePostDto dto, int userId);

    Task<PostDto> UpdatePost(int id, UpdatePostDto dto, int userId);

    Task DeletePost(int id, int userId, bool isAdmin);
}