using MyFirstBlog.Dtos;

namespace MyFirstBlog.Services
{
    public class PostService : IPostService
    {
        public PostDto CreatePost(CreatePostDto dto)
        {
            return new PostDto
            {
                Id = dto.Id != Guid.Empty ? dto.Id : Guid.NewGuid(),
                Title = dto.Title,
                Slug = dto.Slug,
                Description = dto.Description,    // <-- changed from Body to Description
                CreatedDate = dto.CreatedDate != default ? dto.CreatedDate : DateTime.UtcNow
            };
        }
    }
}
