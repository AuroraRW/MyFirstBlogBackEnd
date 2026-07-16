using NUnit.Framework;
using FluentAssertions;
using MyFirstBlog.Controllers;
using MyFirstBlog.Dtos;
using MyFirstBlog.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Text.Json;

namespace MyFirstBlogTests
{
    [TestFixture]
    public class PostsControllerTests
    {
        private Mock<IPostService> _mockPostService;
        private PostsController _controller;

        [SetUp]
        public void Setup()
        {
            _mockPostService = new Mock<IPostService>();
            _controller = new PostsController(_mockPostService.Object);
        }

        [Test]
        public void CreatePost_WithValidData_ReturnsCreatedWithPost()
        {
            var dto = new CreatePostDto
            {
                Title = "Test Title",
                Description = "Test Description"
            };

            _mockPostService
                .Setup(s => s.CreatePost(It.IsAny<CreatePostDto>()))
                .Returns(new CreatePostResponseDto
                {
                    Title = "Test Title",
                    Description = "Test Description"
                });

            var result = _controller.CreatePost(dto);

            var createdResult = result.Result as CreatedResult;
            createdResult.Should().NotBeNull();
            createdResult!.StatusCode.Should().Be(201);

            var jsonString = JsonSerializer.Serialize(createdResult.Value, new JsonSerializerOptions { PropertyNamingPolicy = null });
            var doc = JsonDocument.Parse(jsonString);
            var root = doc.RootElement;

            root.TryGetProperty("post", out var postElement).Should().BeTrue();
            postElement.GetProperty("Title").GetString().Should().Be("Test Title");
            postElement.GetProperty("Description").GetString().Should().Be("Test Description");
        }

        [Test]
        public void CreatePost_WithBlankTitle_ReturnsBadRequestWithErrors()
        {
            var dto = new CreatePostDto
            {
                Title = "",
                Description = "Test Description"
            };

            var result = _controller.CreatePost(dto);

            var badRequestResult = result.Result as BadRequestObjectResult;
            badRequestResult.Should().NotBeNull();
            badRequestResult!.StatusCode.Should().Be(400);

            var jsonString = JsonSerializer.Serialize(badRequestResult.Value);
            var doc = JsonDocument.Parse(jsonString);
            var root = doc.RootElement;

            root.TryGetProperty("errors", out var errorsElement).Should().BeTrue();
            errorsElement.GetArrayLength().Should().Be(1);
            errorsElement[0].GetString().Should().Be("Title cannot be blank");
        }

        [Test]
        public void CreatePost_WithValidData_CallsService()
        {
            var dto = new CreatePostDto
            {
                Title = "Test Title",
                Description = "Test Description"
            };

            _mockPostService
                .Setup(s => s.CreatePost(It.IsAny<CreatePostDto>()))
                .Returns(new CreatePostResponseDto
                {
                    Title = "Test Title",
                    Description = "Test Description"
                });

            _controller.CreatePost(dto);

            _mockPostService.Verify(s => s.CreatePost(dto), Times.Once);
        }
    }
}
