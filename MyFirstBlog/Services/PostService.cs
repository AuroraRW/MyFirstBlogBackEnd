namespace MyFirstBlog.Services;

using MyFirstBlog.Helpers;
using MyFirstBlog.Entities;
using System.Text.RegularExpressions;
using MyFirstBlog.Dtos;

public interface IPostService
{
    IEnumerable<PostDto> GetPosts();
    PostDto GetPost(string slug);
    PostDto CreatePost(CreatePostDto dto);
}

public class PostService : IPostService
{
    private DataContext _context;

    public PostService(DataContext context)
    {
        _context = context;
    }

    public IEnumerable<PostDto> GetPosts()
    {
        return _context.Posts.Select(post => post.AsDto());
    }

    public PostDto GetPost(string slug)
    {
        return getPost(slug).AsDto();
    }

    private Post getPost(string slug)
    {
        return _context.Posts.SingleOrDefault(a => a.Slug == slug);
    }

    public PostDto CreatePost(CreatePostDto dto)
{
    var post = new Post
    {
        Id = Guid.NewGuid(),
        Title = dto.Title,
        Body = dto.Description,
        Slug = dto.Title.ToLower().Replace(" ", "-"),
        CreatedDate = DateTime.UtcNow
    };

    _context.Posts.Add(post);
    _context.SaveChanges();

    return post.AsDto();
}
}
