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

    // Post /posts/
    [HttpPost]
    public ActionResult<CreatePostResponseDto> CreatePost(CreatePostDto dto) {
        if (string.IsNullOrWhiteSpace(dto.Title)) {
            return BadRequest(new { errors = new List<string> { "Title cannot be blank" } });
        }

        var result = _postService.CreatePost(dto);
        return Created("", new { post = result });
    }
}
