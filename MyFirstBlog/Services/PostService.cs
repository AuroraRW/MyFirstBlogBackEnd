namespace MyFirstBlog.Services;

using MyFirstBlog.Helpers;
using MyFirstBlog.Entities;
using System.Text.RegularExpressions;
using MyFirstBlog.Dtos;

public interface IPostService
{
    IEnumerable<PostDto> GetPosts();
    PostDto GetPost(String slug);
    PostDto CreatePost(CreatePostDto _dto);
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
        return _context.Posts.Where(a => a.Slug == slug.ToString()).SingleOrDefault();
    }

    private static string MakeSlug(string title)
    {
        var slug = title?.Trim().ToLowerInvariant() ?? ""; 
        slug = Regex.Replace(slug, @"[^a-z0-9]+", "-"); // Replace non-alphanumerics with '-'
        slug = Regex.Replace(slug, "-+", "-").Trim('-'); // remove multiple '-' and trim '-' off of ends
        if (string.IsNullOrEmpty(slug)) slug = "post";

        return slug;
    }

    public PostDto CreatePost(CreatePostDto _dto)
    {
        var baseSlug = MakeSlug(_dto.Title);
        var slug = baseSlug;

        // This for loop ensures that all slugs are unique and there are no duplicate slugs
        for (int i = 2; _context.Posts.Any(p => p.Slug == slug); i++)
        {
            slug = $"{baseSlug}-{i}";
        }

        var post = new Post
        {
            Id = Guid.NewGuid(),
            Title = _dto.Title,
            Body = _dto.Description,
            Slug = slug,
            CreatedDate = DateTime.UtcNow
        };

        _context.Posts.Add(post);
        _context.SaveChanges();

        return post.AsDto();
    }
}
