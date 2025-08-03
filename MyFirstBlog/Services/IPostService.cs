using MyFirstBlog.Dtos;

namespace MyFirstBlog.Services
{
    public interface IPostService
    {
        PostDto CreatePost(CreatePostDto dto);
    }
}
