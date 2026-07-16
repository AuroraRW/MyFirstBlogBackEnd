using NUnit.Framework;
using Microsoft.AspNetCore.Mvc;
using MyFirstBlog.Controllers;
using MyFirstBlog.Dtos;

namespace MyFirstBlogTests
{
    public class PostsControllerTests
    {
        private PostsController _controller;

        [SetUp]
        public void Setup()
        {
            _controller = new PostsController();
        }

        [Test]
        public void CreatePost_WithValidData_Returns201Created()
        {
            // Arrange
            var newPost = new CreatePostDto
            {
                Title = "some title",
                Description = "some content"
            };

            // Act
            var result = _controller.CreatePost(newPost);

            // Assert
            Assert.That(result, Is.InstanceOf<CreatedResult>());
            var createdResult = result as CreatedResult;
            Assert.That(createdResult.StatusCode, Is.EqualTo(201));
        }

        [Test]
        public void CreatePost_WithBlankTitle_Returns400BadRequest()
        {
            // Arrange
            var newPost = new CreatePostDto
            {
                Title = "",
                Description = "some content"
            };

            // Act
            var result = _controller.CreatePost(newPost);

            // Assert
            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
            var badRequestResult = result as BadRequestObjectResult;
            Assert.That(badRequestResult.StatusCode, Is.EqualTo(400));
        }
    }
}