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
    public IActionResult Create([FromBody] CreatePostDto dto)
    {
        var errors = new List<string>();

        if (dto is null)
        {
            errors.Add("Request body is required");
        }
        else
        {
            if (string.IsNullOrWhiteSpace(dto.Title))
            {
                errors.Add("Title cannot be blank");
            }


            if (string.IsNullOrWhiteSpace(dto.Description))
            {
                errors.Add("Description cannot be blank");
            }
        }

        if (errors.Count > 0)
        {
            return BadRequest(new { errors });
        }


        var newPost = _postService.CreatePost(dto);

        return CreatedAtAction(nameof(GetPost), new { slug = newPost.Slug }, new { post = newPost });
    }
}
