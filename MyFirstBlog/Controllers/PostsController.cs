namespace MyFirstBlog.Controllers;

using Microsoft.AspNetCore.Mvc;
using MyFirstBlog.Dtos;
using MyFirstBlog.Entities;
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

    //Controller checks for valid title then creates a new post from the CreatePostDto in the body
    //of the request. The post is then returned with a confirmation status code.
    [HttpPost]
    public IActionResult Create([FromBody] CreatePostDto dto)
    {
        if(string.IsNullOrWhiteSpace(dto.Title))
        {
            return BadRequest(new { errors = new[] {"Title cannot be blank "}});
        }

        PostDto createdPost = _postService.CreatePost(dto);
        return StatusCode(201, new { post = createdPost });
    }
}
