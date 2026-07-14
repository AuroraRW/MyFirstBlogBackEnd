namespace MyFirstBlog.Services;

using MyFirstBlog.Helpers;
using MyFirstBlog.Entities;
using System.Text.RegularExpressions;
using MyFirstBlog.Dtos;

public interface IPostService
{
    IEnumerable<PostDto> GetPosts();
    PostDto GetPost(String slug);
    PostDto CreatePost(CreatePostDto postDto);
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

    public PostDto CreatePost(CreatePostDto postDto)
    {
        var post = new Post
        {
            Id = Guid.NewGuid(),
            Title = postDto.Title,
            Slug = postDto.Title.ToLower().Replace(" ", "-"),
            Body = postDto.Description,
            CreatedDate = DateTime.Now
        };

        _context.Posts.Add(post);
        _context.SaveChanges();

        return post.AsDto();
    }

    private Post getPost(string slug)
    {
        return _context.Posts.Where(a=>a.Slug==slug.ToString()).SingleOrDefault();
    }
}
