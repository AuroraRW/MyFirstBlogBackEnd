using MyFirstBlog.Controllers;
using MyFirstBlog.Dtos;
using MyFirstBlog.Services;
using Microsoft.AspNetCore.Mvc;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MyFirstBlogTests;

public class FakePostService : IPostService
{
    public List<PostDto> Posts = new();
    public IEnumerable<PostDto> GetPosts() => Posts;
    public PostDto GetPost(string slug) => Posts.FirstOrDefault(p => p.Slug == slug);
    
    public PostDto CreatePost(CreatePostDto createPostDto) {
        if (string.IsNullOrWhiteSpace(createPostDto.Title)) {
            throw new ArgumentException("Title cannot be blank");
        }
        var post = new PostDto {
            Title = createPostDto.Title,
            Body = createPostDto.Description,
            Slug = createPostDto.Title.ToLower().Replace(" ", "-"),
            CreatedDate = DateTime.Now,
            Id = Guid.NewGuid()
        };
        Posts.Add(post);
        return post;
    }
}

[TestFixture]
public class PostsControllerTests
{
    private PostsController _controller;
    private FakePostService _service;

    [SetUp]
    public void Setup()
    {
        _service = new FakePostService();
        _controller = new PostsController(_service);
    }

    [Test]
    public void CreatePost_ValidPost_Returns201Created()
    {
        // Arrange
        var createDto = new CreatePostDto { Title = "Test Title", Description = "Test Content" };

        // Act
        var result = _controller.CreatePost(createDto);

        // Assert
        Assert.IsInstanceOf<CreatedAtActionResult>(result);
        var createdResult = result as CreatedAtActionResult;
        Assert.AreEqual(201, createdResult.StatusCode);
    }

    [Test]
    public void CreatePost_BlankTitle_Returns400BadRequest()
    {
        // Arrange
        var createDto = new CreatePostDto { Title = "", Description = "Test Content" };

        // Act
        var result = _controller.CreatePost(createDto);

        // Assert
        Assert.IsInstanceOf<BadRequestObjectResult>(result);
        var badRequestResult = result as BadRequestObjectResult;
        Assert.AreEqual(400, badRequestResult.StatusCode);
    }
}