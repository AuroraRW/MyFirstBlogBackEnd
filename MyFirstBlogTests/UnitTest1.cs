using Microsoft.AspNetCore.Mvc;
using MyFirstBlog.Controllers;
using MyFirstBlog.Dtos;
using MyFirstBlog.Services;
using NUnit.Framework;
using System.Collections.Generic;

namespace MyFirstBlogTests {
    public class Tests {
        private PostsController _controller;

        [SetUp]
        public void Setup() {
            var fakeService = new FakePostService();
            _controller = new PostsController(fakeService);
        }

        [Test]
        public void CreatePost_WithValidData_Returns201() {
            var request = new PostDto {
                Title = "some title",
                Body = "some content"
            };

            var result = _controller.CreatePost(request);

            var createdResult = result.Result as CreatedResult;
            Assert.That(createdResult, Is.Not.Null);
            Assert.That(createdResult!.StatusCode, Is.EqualTo(201));
        }
    }

    public class FakePostService : IPostService {
        public IEnumerable<PostDto> GetPosts() => new List<PostDto>();

        public PostDto GetPost(string slug) => default!;

        public PostDto CreatePost(PostDto post) => post;
    }
}