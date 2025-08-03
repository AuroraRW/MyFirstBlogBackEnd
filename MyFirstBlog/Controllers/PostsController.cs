using Microsoft.AspNetCore.Mvc;
using MyFirstBlog.Dtos;
using MyFirstBlog.Services;
using System.Collections.Generic;

namespace MyFirstBlog.Controllers
{
    [ApiController]
    [Route("posts")]
    public class PostsController : ControllerBase
    {
        private readonly PostService _postService;

        public PostsController(PostService postService)
        {
            _postService = postService;
        }

        [HttpPost]
        public IActionResult CreatePost([FromBody] CreatePostDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Title))
            {
                return BadRequest(new Dictionary<string, List<string>>
                {
                    { "errors", new List<string> { "Title cannot be blank" } }
                });
            }

            var post = _postService.CreatePost(dto);
            return Created("", new Dictionary<string, PostDto> { { "post", post } });
        }
    }
}
