using Xunit;
using MyFirstBlog.Controllers;
using MyFirstBlog.Services;
using MyFirstBlog.Dtos;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System;

namespace MyFirstBlogTests
{
    public class UnitTest1
    {
        private readonly PostsController _controller;

        public UnitTest1()
        {
            _controller = new PostsController(new PostService());
        }

        [Fact]
        public void CreatePost_WithValidInput_ReturnsCreated()
        {
            var input = new CreatePostDto
            {
                Id = Guid.NewGuid(),
                Title = "Sample Title",
                Slug = "sample-title",
                Description = "Some blog post content",
                CreatedDate = DateTime.UtcNow
            };

            var result = _controller.CreatePost(input) as CreatedResult;
            Assert.NotNull(result);

            var response = result.Value as Dictionary<string, PostDto>;
            Assert.NotNull(response);

            var post = response["post"];
            Assert.Equal("Sample Title", post.Title);
            Assert.Equal("sample-title", post.Slug);
            Assert.Equal("Some blog post content", post.Description); // ✅ Updated
        }

        [Fact]
        public void CreatePost_WithBlankTitle_ReturnsBadRequest()
        {
            var input = new CreatePostDto
            {
                Title = "",
                Slug = "no-title",
                Description = "No title content",
                CreatedDate = DateTime.UtcNow
            };

            var result = _controller.CreatePost(input) as BadRequestObjectResult;
            Assert.NotNull(result);

            var errors = result.Value as Dictionary<string, List<string>>;
            Assert.Contains("Title cannot be blank", errors["errors"]);
        }
    }
}
