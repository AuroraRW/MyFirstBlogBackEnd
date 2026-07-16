using Microsoft.AspNetCore.Mvc;
using MyFirstBlog.Controllers;
using MyFirstBlog.Dtos;
using MyFirstBlog.Services;
using NUnit.Framework;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;

namespace MyFirstBlogTests
{
    public class PostsControllerTests
    {
        [Test]
        public async Task CreatePost_WithValidInformation_Returns201Created()
        {
            var service = new FakePostService();
            var controller = new PostsController(service);

            var request = new CreatePostDto
            {
                Title = "Some title",
                Description = "Some content"
            };

            var result = await controller.CreatePost(request);

            Assert.That(result, Is.TypeOf<CreatedResult>());

            var createdResult = (CreatedResult)result;
            Assert.That(createdResult.StatusCode, Is.EqualTo(201));

            var json = JsonSerializer.Serialize(createdResult.Value);
            Assert.That(json, Does.Contain("\"slug\":\"some-title\""));
        }
        [Test]
        public async Task CreatePost_WithBlankTitle_Returns400BadRequest()
        {
            var service = new FakePostService();
            var controller = new PostsController(service);

            var request = new CreatePostDto
            {
                Title = "",
                Description = "Some content"
            };

            var result = await controller.CreatePost(request);

            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        private class FakePostService : IPostService
        {
            public IEnumerable<PostDto> GetPosts()
            {
                return new List<PostDto>();
            }

            public PostDto? GetPost(string slug)
            {
                return null;
            }

            public Task<PostDto> CreatePost(CreatePostDto request)
            {
                return Task.FromResult(new PostDto
                {
                    Title = request.Title,
                    Slug = request.Title.Trim().ToLower().Replace(" ", "-"),
                    Body = request.Description
                });
            }
        }
    }
}