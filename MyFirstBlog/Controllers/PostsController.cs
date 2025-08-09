namespace MyFirstBlog.Controllers;

using Microsoft.AspNetCore.Mvc;
using MyFirstBlog.Dtos;
using MyFirstBlog.Services;

[ApiController]
[Route("posts")]

public class PostsController : ControllerBase {
    private IPostService _postService;

    public PostsController(IPostService postService) {
        _postService = postService;
    }

    // Get /posts
    [HttpGet]
    public IEnumerable<PostDto> GetPosts() {
        return _postService.GetPosts();
    }

     // Get /posts/:slug
    [HttpGet("{slug}")]
    public ActionResult<PostDto> GetPost(string slug)
    {
        var post = _postService.GetPost(slug);
        if (post == null)
        {
            return NotFound();
        }
        return post;
    }

[HttpPost]
public ActionResult<object> Create([FromBody] CreatePostRequest req)
{
    if (req is null || string.IsNullOrWhiteSpace(req.title))
    {
        return BadRequest(new ErrorResponse(new[] { "Title cannot be blank" }));
    }

    var created = _postService.CreatePost(req.title!, req.description ?? string.Empty);
    var body = new PostResponse(new PostBody(created.Title, created.Body));
    return Created(string.Empty, body);
}

    public record CreatePostRequest(string? title, string? description);
    public record PostBody(string title, string description);
    public record PostResponse(PostBody post);
    public record ErrorResponse(string[] errors);

}
