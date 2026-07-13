namespace MyFirstBlog.Services;

using MyFirstBlog.Helpers;
using MyFirstBlog.Entities;
using System.Text.RegularExpressions;
using MyFirstBlog.Dtos;

public interface IPostService
{
    IEnumerable<PostDto> GetPosts();
    PostDto GetPost(String slug);
    PostDto CreatePost(PostDto post);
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


    public PostDto CreatePost(PostDto postDto) {
        var post = new Post {
            Id = Guid.NewGuid(),
            Title = postDto.Title,
            Body = postDto.Body,
            Slug = postDto.Title.ToLower().Replace(" ", "-"),
            CreatedDate = DateTime.UtcNow
        };

        _context.Posts.Add(post);
        _context.SaveChanges();

        return post.AsDto();
    }
}
