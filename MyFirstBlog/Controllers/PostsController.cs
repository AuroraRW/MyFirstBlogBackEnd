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

    // GET /posts
    [HttpGet]
    public IEnumerable<PostDto> GetPosts() {
        return _postService.GetPosts();
    }

    // GET /posts/:slug
    [HttpGet("{slug}")]
    public ActionResult<PostDto> GetPost(string slug) {
        var post = _postService.GetPost(slug);

        if (post is null) {
            return NotFound();
        }

        return post;
    }

    // POST /posts
    [HttpPost]
    public ActionResult CreatePost(CreatePostDto createPostDto) {
        if (string.IsNullOrWhiteSpace(createPostDto.Title)) {
            return BadRequest(new { errors = new[] { "Title cannot be blank" } });
        }

        var created = _postService.CreatePost(createPostDto);

        return StatusCode(201, new { post = new { created.Title, created.Description, created.Slug } });
    }
}
