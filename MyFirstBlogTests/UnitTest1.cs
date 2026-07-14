using Microsoft.AspNetCore.Mvc;
using MyFirstBlog.Controllers;
using MyFirstBlog.Dtos;
using MyFirstBlog.Services;
using NUnit.Framework;
using System.Collections.Generic;

namespace MyFirstBlogTests
{
    public class PostsControllerTests
    {
        [Test]
        public void CreatePost_WithValidInformation_Returns201Created()
        {
            var service = new FakePostService();
            var controller = new PostsController(service);

            var request = new CreatePostDto
            {
                Title = "Some title",
                Description = "Some content"
            };

            var result = controller.CreatePost(request);

            Assert.That(result, Is.TypeOf<CreatedResult>());

            var createdResult = (CreatedResult)result;
            Assert.That(createdResult.StatusCode, Is.EqualTo(201));
        }
        [Test]
public void CreatePost_WithBlankTitle_Returns400BadRequest()
{
    var service = new FakePostService();
    var controller = new PostsController(service);

    var request = new CreatePostDto
    {
        Title = "",
        Description = "Some content"
    };

    var result = controller.CreatePost(request);

    Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
}

        private class FakePostService : IPostService
        {
            public IEnumerable<PostDto> GetPosts()
            {
                return new List<PostDto>();
            }

            public PostDto GetPost(string slug)
            {
                return null;
            }
        }
    }
}