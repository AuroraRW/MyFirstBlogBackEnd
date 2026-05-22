using Microsoft.AspNetCore.Mvc;
using Moq;
using MyFirstBlog.Controllers;
using MyFirstBlog.Dtos;
using MyFirstBlog.Services;
using NUnit.Framework;

namespace MyFirstBlogTests
{
    public class PostsControllerTests
    {
        private Mock<IPostService> _mockService;
        private PostsController _controller;

        [SetUp]
        public void Setup()
        {
            _mockService = new Mock<IPostService>();
            _controller = new PostsController(_mockService.Object);
        }

        // ── GET /posts ────────────────────────────────────────────────────────

        [Test]
        public void GetPosts_ReturnsAllPosts()
        {
            var posts = new List<PostDto>
            {
                new PostDto { Id = Guid.NewGuid(), Title = "Post One", Slug = "post-one", Body = "Body one", CreatedDate = DateTime.UtcNow },
                new PostDto { Id = Guid.NewGuid(), Title = "Post Two", Slug = "post-two", Body = "Body two", CreatedDate = DateTime.UtcNow }
            };
            _mockService.Setup(s => s.GetPosts()).Returns(posts);

            var result = _controller.GetPosts();

            Assert.That(result, Is.EqualTo(posts));
        }

        [Test]
        public void GetPosts_WhenNoPosts_ReturnsEmptyList()
        {
            _mockService.Setup(s => s.GetPosts()).Returns(new List<PostDto>());

            var result = _controller.GetPosts();

            Assert.That(result, Is.Empty);
        }

        // ── GET /posts/:slug ──────────────────────────────────────────────────

        [Test]
        public void GetPost_WhenPostExists_ReturnsPost()
        {
            var post = new PostDto { Id = Guid.NewGuid(), Title = "Post One", Slug = "post-one", Body = "Body one", CreatedDate = DateTime.UtcNow };
            _mockService.Setup(s => s.GetPost("post-one")).Returns(post);

            var result = _controller.GetPost("post-one");

            Assert.That(result.Value, Is.EqualTo(post));
        }

        [Test]
        public void GetPost_WhenPostDoesNotExist_ReturnsNotFound()
        {
            _mockService.Setup(s => s.GetPost("missing")).Returns((PostDto)null!);

            var result = _controller.GetPost("missing");

            Assert.That(result.Result, Is.TypeOf<NotFoundResult>());
        }

        [Test]
        public void GetPost_CallsServiceWithCorrectSlug()
        {
            var slug = "my-post";
            _mockService.Setup(s => s.GetPost(slug)).Returns(new PostDto { Slug = slug });

            _controller.GetPost(slug);

            _mockService.Verify(s => s.GetPost(slug), Times.Once);
        }

        // ── POST /posts ───────────────────────────────────────────────────────

        [Test]
        public void CreatePost_WithValidData_Returns201()
        {
            var createDto = new CreatePostDto { Title = "New Post", Description = "Some content" };
            var createdPost = new CreatedPostDto { Title = "New Post", Description = "Some content", Slug = "new-post" };
            _mockService.Setup(s => s.CreatePost(createDto)).Returns(createdPost);

            var result = _controller.CreatePost(createDto);

            var objectResult = result as ObjectResult;
            Assert.That(objectResult, Is.Not.Null);
            Assert.That(objectResult!.StatusCode, Is.EqualTo(201));
        }

        [Test]
        public void CreatePost_WithValidData_ResponseContainsTitleAndDescription()
        {
            var createDto = new CreatePostDto { Title = "Hello World", Description = "My first post" };
            var createdPost = new CreatedPostDto { Title = "Hello World", Description = "My first post", Slug = "hello-world" };
            _mockService.Setup(s => s.CreatePost(createDto)).Returns(createdPost);

            var result = _controller.CreatePost(createDto) as ObjectResult;
            var value = result!.Value;

            var titleProp = value!.GetType().GetProperty("post")!.GetValue(value);
            var title = titleProp!.GetType().GetProperty("Title")!.GetValue(titleProp);
            var description = titleProp!.GetType().GetProperty("Description")!.GetValue(titleProp);

            Assert.That(title, Is.EqualTo("Hello World"));
            Assert.That(description, Is.EqualTo("My first post"));
        }

        [Test]
        public void CreatePost_WithBlankTitle_Returns400()
        {
            var createDto = new CreatePostDto { Title = "", Description = "Some content" };

            var result = _controller.CreatePost(createDto);

            var badRequest = result as BadRequestObjectResult;
            Assert.That(badRequest, Is.Not.Null);
            Assert.That(badRequest!.StatusCode, Is.EqualTo(400));
        }

        [Test]
        public void CreatePost_WithWhitespaceTitle_Returns400()
        {
            var createDto = new CreatePostDto { Title = "   ", Description = "Some content" };

            var result = _controller.CreatePost(createDto);

            var badRequest = result as BadRequestObjectResult;
            Assert.That(badRequest, Is.Not.Null);
            Assert.That(badRequest!.StatusCode, Is.EqualTo(400));
        }

        [Test]
        public void CreatePost_WithBlankTitle_ReturnsErrorMessage()
        {
            var createDto = new CreatePostDto { Title = "", Description = "Some content" };

            var result = _controller.CreatePost(createDto) as BadRequestObjectResult;
            var value = result!.Value;

            var errors = value!.GetType().GetProperty("errors")!.GetValue(value) as string[];
            Assert.That(errors, Is.Not.Null);
            Assert.That(errors![0], Is.EqualTo("Title cannot be blank"));
        }

        [Test]
        public void CreatePost_WithValidData_CallsService()
        {
            var createDto = new CreatePostDto { Title = "Test", Description = "Content" };
            var createdPost = new CreatedPostDto { Title = "Test", Description = "Content", Slug = "test" };
            _mockService.Setup(s => s.CreatePost(createDto)).Returns(createdPost);

            _controller.CreatePost(createDto);

            _mockService.Verify(s => s.CreatePost(createDto), Times.Once);
        }

        [Test]
        public void CreatePost_WithBlankTitle_DoesNotCallService()
        {
            var createDto = new CreatePostDto { Title = "", Description = "Content" };

            _controller.CreatePost(createDto);

            _mockService.Verify(s => s.CreatePost(It.IsAny<CreatePostDto>()), Times.Never);
        }
    }
}
