namespace MyFirstBlog.Services;

using MyFirstBlog.Helpers;
using MyFirstBlog.Entities;
using System.Text.RegularExpressions;
using MyFirstBlog.Dtos;

public interface IPostService
{
    IEnumerable<PostDto> GetPosts();
    PostDto GetPost(String slug);
    PostDto CreatePost(string title, string body);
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
        return _context.Posts.Where(a=>a.Slug==slug.ToString()).SingleOrDefault();
    }

     public PostDto CreatePost(string title, string body)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title cannot be blank", nameof(title));

            var slug = Slugify(title);

            var entity = new Post
            {
                Id = Guid.NewGuid(),
                Title = title,
                Slug = slug,
                Body = body ?? string.Empty,
                CreatedDate = DateTime.UtcNow
            };

            _context.Posts.Add(entity);
            _context.SaveChanges();

            return new PostDto
            {
                Id = entity.Id,
                Title = entity.Title,
                Slug = entity.Slug,
                Body = entity.Body,
                CreatedDate = entity.CreatedDate
            };
        }

        private static string Slugify(string input)
        {
            var s = input.Trim().ToLowerInvariant();
            s = string.Join('-', s.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries));
            return s;
        }
    
}
