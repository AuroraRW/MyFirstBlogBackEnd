// MyFirstBlogTests/PostControllerTests.cs

using Xunit;
using MyFirstBlog.Controllers;
using MyFirstBlog.Services;
using MyFirstBlog.Dtos;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace MyFirstBlogTests
{
    public class PostControllerTests
    {
        private readonly PostsController _controller;

        public PostControllerTests()
        {
            _controller = new PostsController(new PostService());
        }

        [Fact]
        public void CreatePost_ValidInput_ReturnsCreated()
        {
            var postDto = new CreatePostDto
            {
                Title = "Test Title",
                Description = "Test Description"
            };

            var result = _controller.CreatePost(postDto) as CreatedResult;
            Assert.NotNull(result);

            var post = result.Value as PostDto;
            Assert.Equal("Test Title", post.Title);
            Assert.Equal("Test Description", post.Description);
        }

        [Fact]
        public void CreatePost_EmptyTitle_ReturnsBadRequest()
        {
            var postDto = new CreatePostDto
            {
                Title = "",
                Description = "Some content"
            };

            var result = _controller.CreatePost(postDto) as BadRequestObjectResult;
            Assert.NotNull(result);

            var errors = result.Value as Dictionary<string, List<string>>;
            Assert.True(errors.ContainsKey("errors"));
            Assert.Contains("Title cannot be blank", errors["errors"]);
        }
    }
}
