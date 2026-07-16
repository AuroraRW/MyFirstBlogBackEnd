namespace MyFirstBlog.Services;

using MyFirstBlog.Helpers;
using MyFirstBlog.Entities;
using System.Text.RegularExpressions;
using MyFirstBlog.Dtos;

public interface IPostService
{
    IEnumerable<PostDto> GetPosts();
    PostDto? GetPost(string slug);
    Task<PostDto> CreatePost(CreatePostDto request);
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

    public PostDto? GetPost(string slug)
    {
        var post = getPost(slug);

        if (post is null)
        {
            return null;
        }

        return post.AsDto();
    }

    public async Task<PostDto> CreatePost(CreatePostDto request)
    {
        var post = new Post
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Slug = CreateSlug(request.Title),
            Body = request.Description,
            CreatedDate = DateTime.UtcNow
        };

        _context.Posts.Add(post);
        await _context.SaveChangesAsync();

        return post.AsDto();
    }

    private Post getPost(string slug)
    {
        return _context.Posts.Where(a=>a.Slug==slug.ToString()).SingleOrDefault();
    }

    private string CreateSlug(string title)
    {
        var slug = title.Trim().ToLower();
        slug = Regex.Replace(slug, @"[^a-z0-9\s-]", "");
        slug = Regex.Replace(slug, @"\s+", "-");
        return slug;
    }
}
