namespace MyFirstBlog.Services;

using MyFirstBlog.Helpers;
using MyFirstBlog.Entities;
using System.Text.RegularExpressions;
using MyFirstBlog.Dtos;
using System.Text;

public interface IPostService
{
    IEnumerable<PostDto> GetPosts();
    PostDto? GetPost(String slug);
    CreatePostResponseDto CreatePost(CreatePostDto createPostDto);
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
        return post?.AsDto();
    }

    public CreatePostResponseDto CreatePost(CreatePostDto createPostDto)
    {
        var slug = GenerateSlug(createPostDto.Title);
        var post = new Post
        {
            Id = Guid.NewGuid(),
            Title = createPostDto.Title,
            Slug = slug,
            Body = createPostDto.Description,
            CreatedDate = DateTime.UtcNow
        };
        _context.Posts.Add(post);
        _context.SaveChanges();

        return new CreatePostResponseDto
        {
            Post = new CreatePostItemDto
            {
                Title = post.Title,
                Description = post.Body,
                Slug = post.Slug
            }
        };
    }

    private Post getPost(string slug)
    {
        return _context.Posts.Where(a=>a.Slug==slug.ToString()).SingleOrDefault();
    }

    private string GenerateSlug(string title)
    {
        var slug = title.ToLowerInvariant();
        slug = Regex.Replace(slug, @"[^a-z0-9\s-]", "");
        slug = Regex.Replace(slug, @"\s+", "-");
        slug = slug.Trim('-');
        return slug;
    }
}
