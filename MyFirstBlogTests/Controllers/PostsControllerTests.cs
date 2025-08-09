using FluentAssertions;
using Moq;
using NUnit.Framework;
using Microsoft.AspNetCore.Mvc;
using MyFirstBlog.Controllers;
using MyFirstBlog.Dtos;
using MyFirstBlog.Services;

namespace MyFirstBlogTests.Controllers
{
    [TestFixture]
    public class PostsControllerTests
    {
        private Mock<IPostService> _postServiceMock = null!;
        private PostsController _controller = null!;

        [SetUp]
        public void SetUp()
        {
            _postServiceMock = new Mock<IPostService>();
            _controller = new PostsController(_postServiceMock.Object);
        }

        [Test]
        public void Create_Returns400_WhenTitleBlank()
        {
            // Arrange
            var req = new PostsController.CreatePostRequest("", "x");

            // Act
            var result = _controller.Create(req);

            // Assert
            result.Result.Should().BeOfType<BadRequestObjectResult>();
            var badReq = (BadRequestObjectResult)result.Result!;
            badReq.StatusCode.Should().Be(400);

            var errors = badReq.Value as PostsController.ErrorResponse;
            errors.Should().NotBeNull();
            errors!.errors.Should().Contain("Title cannot be blank");
        }

        [Test]
        public void Create_Returns201_AndPostBody_WhenSuccess()
        {
            // Arrange
            var req = new PostsController.CreatePostRequest("some title", "some content");

            // Mock the service to return a DTO (Body maps to description)
            _postServiceMock
                .Setup(s => s.CreatePost("some title", "some content"))
                .Returns(new PostDto
                {
                    Id = System.Guid.NewGuid(),
                    Title = "some title",
                    Slug = "some-title",
                    Body = "some content",
                    CreatedDate = System.DateTime.UtcNow
                });

            // Act
            var result = _controller.Create(req);

            // Assert
            result.Result.Should().BeOfType<CreatedResult>();
            var created = (CreatedResult)result.Result!;
            created.StatusCode.Should().Be(201);

            var body = created.Value as PostsController.PostResponse;
            body.Should().NotBeNull();
            body!.post.title.Should().Be("some title");
            body.post.description.Should().Be("some content");

            _postServiceMock.Verify(s => s.CreatePost("some title", "some content"), Times.Once);
        }
    }
}
