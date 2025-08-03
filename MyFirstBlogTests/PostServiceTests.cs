using Xunit;
using MyFirstBlog.Services;
using MyFirstBlog.Dtos;
using System.ComponentModel.DataAnnotations;
using System;

namespace MyFirstBlog.Tests
{
    public class PostServiceTests
    {
        [Fact]
        public void CreatePost_WithValidData_ReturnsPost()
        {
            var service = new PostService();

            var dto = new CreatePostDto
            {
                Title = "Hello",
                Description = "World"
            };

            var result = service.CreatePost(dto);

            Assert.NotNull(result);
            Assert.Equal("Hello", result.Title);
            Assert.Equal("World", result.Description);
        }

        [Fact]
        public void CreatePost_WithBlankTitle_ThrowsValidationException()
        {
            var service = new PostService();

            var dto = new CreatePostDto
            {
                Title = "",
                Description = "World"
            };

            var ex = Assert.Throws<ValidationException>(() => service.CreatePost(dto));
            Assert.Contains("Title cannot be blank", ex.Message);
        }
    }
}
