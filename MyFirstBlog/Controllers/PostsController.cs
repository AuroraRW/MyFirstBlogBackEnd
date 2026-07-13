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
    public ActionResult<PostDto> GetPost(string slug) {
        var post = _postService.GetPost(slug);

        if (post is null) {
            return NotFound();
        }

        return post;
    }

    // Post /posts
    [HttpPost]
    public ActionResult<PostDto> CreatePost(PostDto request) {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(request.Title)) {
            errors.Add("Title cannot be blank");
        }

        if (string.IsNullOrWhiteSpace(request.Body)) {
            errors.Add("Body cannot be blank");
        }

        if (errors.Any()) {
            return BadRequest(new { errors });
        }

        var post = _postService.CreatePost(request);
        return new CreatedResult($"/posts/{post.Slug}", post);
    }
}